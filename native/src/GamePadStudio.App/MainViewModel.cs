using System.Collections.ObjectModel;
using System.Windows.Threading;
using GamePadStudio.Core;

namespace GamePadStudio.App;

/// <summary>
/// Single source of truth for the whole UI. Owns the input source, the
/// emulation engine, and the profile store.
/// </summary>
public class MainViewModel : IDisposable
{
    private readonly DispatcherTimer _uiTimer;
    private IPhysicalSource? _source;
    private readonly EmulationEngine _engine = new();
    private readonly HidHideService _hidHide = new();

    public Mapping Mapping { get; set; } = new();
    public ProfileStore Store { get; } = new();
    public AppSettings Settings { get; private set; } = new();
    public EmulationEngine Engine => _engine;

    /// <summary>Console id currently selected in the picker (xbox360, ps4, ...).</summary>
    public string SelectedConsole { get; private set; } = "xbox360";

    /// <summary>Calibration for the connected pad, if one has been learned.</summary>
    public DeviceCalibration? Calibration { get; private set; }
    public bool HasCalibration => Calibration is not null;

    public ObservableCollection<GameProfile> Profiles { get; } = new();
    public string PhysicalDeviceName { get; private set; } = "";
    public string PhysicalVidPid { get; private set; } = "";
    public bool PhysicalConnected { get; private set; }
    public IPhysicalSource? PhysicalSource => _source;
    public string DriverStatus { get; private set; } = "";
    public bool EmulationRunning => _engine.Running;
    public string VirtualDeviceName => _engine.VirtualDeviceName;

    public InputFrame LastFrame { get; private set; } =
        new(new bool[17], 0, 0, 0, 0, 0, 0);

    public event Action? FrameUpdated;

    public MainViewModel()
    {
        Settings = SettingsStore.Load();
        Mapping = MappingSanitizer.Sanitize(new Mapping());

        _uiTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(33) };
        _uiTimer.Tick += (_, _) => FrameUpdated?.Invoke();
        _uiTimer.Start();

        ReloadProfiles();
        ConnectPhysicalPad();
        _engine.PhysicalRumbleSink = PhysicalRumble;
        _engine.RumbleIntensity = Settings.RumbleIntensity;
        DriverStatus = CheckDriver();
    }

    private bool PhysicalRumble(byte large, byte small)
    {
        return _source is { IsConnected: true } src && src.TryRumble(large, small, 120);
    }

    /// <summary>Direct rumble test from the UI, bypassing emulation.</summary>
    public bool TestRumble(byte large, byte small, int durationMs)
    {
        return _source is { IsConnected: true } src && src.TryRumble(large, small, durationMs);
    }

    public void SetRumbleIntensity(int percent)
    {
        Settings.RumbleIntensity = Math.Clamp(percent, 0, 100);
        _engine.RumbleIntensity = Settings.RumbleIntensity;
        SettingsStore.Save(Settings);
    }

    public void ReloadProfiles()
    {
        Profiles.Clear();
        foreach (var (_, prof) in Store.LoadAll()) Profiles.Add(prof);
    }

    public string CheckDriver() { DriverStatus = _engine.CheckDriver() ? "ok" : "missing"; return DriverStatus; }

    /// <summary>
    /// Detects the physical pad. Prefers the XP MX312S (VID 0079 / PID 0006);
    /// falls back to any HID pad, then to XInput.
    /// </summary>
    public void ConnectPhysicalPad()
    {
        _source?.Dispose();
        _source = null;
        PhysicalConnected = false;

        var found = HidInputSource.FindPad(0x0079, 0x0006)
                    ?? HidInputSource.FindPad();
        if (found is not null)
        {
            Calibration = CalibrationStore.Load(found.Value.vid, found.Value.pid);
            var hid = new HidInputSource(Calibration);
            hid.FrameArrived += OnFrame;
            hid.Start();
            if (hid.IsConnected)
            {
                _source = hid;
                PhysicalDeviceName = hid.DeviceName;
                PhysicalVidPid = $"VID_{hid.VendorId:X4} PID_{hid.ProductId:X4}";
                PhysicalConnected = true;
                if (Settings.HidePhysicalPad && _hidHide.Check())
                    _hidHide.TryHide(found.Value.path);
                return;
            }
            hid.Dispose();
        }

        var xi = new XInputSource();
        xi.FrameArrived += OnFrame;
        xi.Start();
        _source = xi;
        PhysicalDeviceName = xi.DeviceName;
        PhysicalVidPid = "XInput";
    }

    private void OnFrame(InputFrame frame)
    {
        LastFrame = frame;
        if (_engine.Running)
        {
            var processed = InputNormalizer.Apply(frame, Mapping);
            _engine.PushFrame(processed, Mapping);
        }
    }

    public bool StartEmulation() => _engine.StartXbox360();

    /// <summary>Starts the DS4 virtual device; used by the console picker.</summary>
    public bool StartDualShock4() => _engine.StartDualShock4();

    public void StopEmulation() => _engine.Stop();

    /// <summary>Starts emulation for the given console id; false when it is not emulatable.</summary>
    public bool StartConsole(string consoleId)
    {
        SelectedConsole = consoleId;
        return consoleId switch
        {
            "xbox360" => _engine.StartXbox360(),
            "ps4" => _engine.StartDualShock4(),
            _ => false,
        };
    }

    /// <summary>True when the given console id can actually emulate on this build.</summary>
    public static bool IsEmulatable(string consoleId) =>
        consoleId is "xbox360" or "ps4"; // ps4 = DualShock 4 virtual device

    /// <summary>Replaces the active calibration (called by the wizard after save).</summary>
    public void ApplyCalibration(DeviceCalibration cal)
    {
        Calibration = cal;
        if (_source is HidInputSource hid)
        {
            hid.Calibration = cal;
        }
    }

    public string SaveProfile(string name, string game)
    {
        var prof = new GameProfile
        {
            Name = name,
            GameName = string.IsNullOrWhiteSpace(game) ? null : game,
            VirtualConsole = SelectedConsole,
            Mapping = Mapping,
        };
        Store.Save(prof);
        ReloadProfiles();
        return name;
    }

    public void LoadProfile(GameProfile p)
    {
        Mapping = MappingSanitizer.Sanitize(p.Mapping);
        if (!string.IsNullOrEmpty(p.VirtualConsole))
        {
            SelectedConsole = p.VirtualConsole;
        }
    }

    public void DeleteProfile(GameProfile p)
    {
        var all = Store.LoadAll();
        foreach (var (file, prof) in all)
        {
            if (prof.Name == p.Name) Store.Delete(file);
        }
        ReloadProfiles();
    }

    public void Dispose()
    {
        _uiTimer.Stop();
        _source?.Dispose();
        _engine.Dispose();
        _hidHide.Dispose();
    }
}
