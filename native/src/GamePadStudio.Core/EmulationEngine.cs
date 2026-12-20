using Nefarius.ViGEm.Client;
using Nefarius.ViGEm.Client.Targets;
using Nefarius.ViGEm.Client.Targets.DualShock4;
using Nefarius.ViGEm.Client.Targets.Xbox360;

namespace GamePadStudio.Core;

public enum VirtualTarget
{
    None,
    Xbox360,
    DualShock4,
}

/// <summary>
/// Real virtual controller engine. Backed by the ViGEmBus kernel driver (retired
/// upstream, frozen at 1.22.0), which must be installed on the machine. There is
/// no simulation path: if the driver is missing, this class reports it and
/// refuses to start.
/// </summary>
public sealed class EmulationEngine : IDisposable
{
    private ViGEmClient? _client;
    private IXbox360Controller? _x360;
    private IDualShock4Controller? _ds4;
    private VirtualTarget _target = VirtualTarget.None;

    private volatile bool _rumbleActive;
    private byte _lastLarge, _lastSmall;

    public bool DriverAvailable { get; private set; }
    public string DriverStatus { get; private set; } = "";
    public bool Running { get; private set; }
    public string VirtualDeviceName { get; private set; } = "";
    public VirtualTarget Target => _target;
    public int UserIndex { get; private set; } = -1;

    /// <summary>Physical-pad rumble sink, set by the app when a pad is connected.</summary>
    public Func<byte, byte, bool>? PhysicalRumbleSink { get; set; }

    /// <summary>How strongly game rumble is mirrored to the physical pad (0..100).</summary>
    public int RumbleIntensity { get; set; } = 100;

    public bool CheckDriver()
    {
        try
        {
            using var probe = new ViGEmClient();
            DriverAvailable = true;
            DriverStatus = "ViGEmBus loaded (retired upstream, frozen at 1.22.0)";
        }
        catch (Exception ex) when (
            ex is DllNotFoundException or EntryPointNotFoundException or
            IOException or TimeoutException or UnauthorizedAccessException)
        {
            DriverAvailable = false;
            DriverStatus = $"ViGEmBus not available: {ex.Message}";
        }
        return DriverAvailable;
    }

    /// <summary>Creates a real Xbox 360 virtual device. Returns false if the driver is missing.</summary>
    public bool StartXbox360() => Start(VirtualTarget.Xbox360);

    /// <summary>Creates a real DualShock 4 virtual device (second ViGEmBus target).</summary>
    public bool StartDualShock4() => Start(VirtualTarget.DualShock4);

    private bool Start(VirtualTarget target)
    {
        if (Running && _target == target) return true;
        if (Running) Stop();
        if (!CheckDriver()) return false;

        try
        {
            _client = new ViGEmClient();
            switch (target)
            {
                case VirtualTarget.Xbox360:
                    _x360 = _client.CreateXbox360Controller();
                    _x360.FeedbackReceived += OnX360Feedback;
                    _x360.Connect();
                    VirtualDeviceName = "Virtual Xbox 360 Controller (ViGEmBus)";
                    UserIndex = _x360.UserIndex;
                    break;
                case VirtualTarget.DualShock4:
                    _ds4 = _client.CreateDualShock4Controller();
                    _ds4.Connect();
                    VirtualDeviceName = "Virtual DualShock 4 Controller (ViGEmBus)";
                    UserIndex = 0;
                    break;
            }
            _target = target;
            Running = true;
            return true;
        }
        catch (Exception)
        {
            try { _x360?.Disconnect(); } catch { }
            _x360 = null;
            _ds4 = null;
            _client?.Dispose();
            _client = null;
            Running = false;
            DriverAvailable = false;
            DriverStatus = "Failed to attach virtual controller";
            return false;
        }
    }

    private void OnX360Feedback(object? sender, Xbox360FeedbackReceivedEventArgs e)
    {
        _lastLarge = e.LargeMotor;
        _lastSmall = e.SmallMotor;
        _rumbleActive = _lastLarge > 0 || _lastSmall > 0;
        RumbleReceived?.Invoke(_lastLarge, _lastSmall);

        // Real passthrough: forward the game's rumble request to the physical pad.
        if (PhysicalRumbleSink is null) return;
        var scale = RumbleIntensity / 100f;
        PhysicalRumbleSink(
            (byte)Math.Clamp(_lastLarge * scale, 0, 255),
            (byte)Math.Clamp(_lastSmall * scale, 0, 255));
    }

    /// <summary>Fires when a game sends a rumble command to the virtual pad.</summary>
    public event Action<byte, byte>? RumbleReceived;

    public void Stop()
    {
        if (!Running) return;
        try { if (_x360 is not null) _x360.Disconnect(); } catch { }
        try { if (_ds4 is not null) _ds4.Disconnect(); } catch { }
        _x360 = null;
        _ds4 = null;
        _client?.Dispose();
        _client = null;
        Running = false;
        _target = VirtualTarget.None;
        VirtualDeviceName = "";
        UserIndex = -1;
    }

    /// <summary>Push one processed physical frame into the virtual controller.</summary>
    public void PushFrame(InputFrame frame, Mapping map)
    {
        if (!Running) return;
        switch (_target)
        {
            case VirtualTarget.Xbox360 when _x360 is not null:
                PushXbox360(frame, map);
                break;
            case VirtualTarget.DualShock4 when _ds4 is not null:
                PushDualShock4(frame, map);
                break;
        }
    }

    private void PushXbox360(InputFrame frame, Mapping map)
    {
        var p = _x360!;
        p.AutoSubmitReport = false;

        for (var i = 0; i < frame.Buttons.Length; i++)
        {
            if (!map.TryGetVirtualButton(i, out var virtualName)) continue;
            var pressed = frame.Buttons[i];
            switch (virtualName)
            {
                case "A": p.SetButtonState(Xbox360Button.A, pressed); break;
                case "B": p.SetButtonState(Xbox360Button.B, pressed); break;
                case "X": p.SetButtonState(Xbox360Button.X, pressed); break;
                case "Y": p.SetButtonState(Xbox360Button.Y, pressed); break;
                case "LB": p.SetButtonState(Xbox360Button.LeftShoulder, pressed); break;
                case "RB": p.SetButtonState(Xbox360Button.RightShoulder, pressed); break;
                case "BACK":
                case "VIEW": p.SetButtonState(Xbox360Button.Back, pressed); break;
                case "START":
                case "MENU": p.SetButtonState(Xbox360Button.Start, pressed); break;
                case "LS": p.SetButtonState(Xbox360Button.LeftThumb, pressed); break;
                case "RS": p.SetButtonState(Xbox360Button.RightThumb, pressed); break;
                case "UP": p.SetButtonState(Xbox360Button.Up, pressed); break;
                case "DOWN": p.SetButtonState(Xbox360Button.Down, pressed); break;
                case "LEFT": p.SetButtonState(Xbox360Button.Left, pressed); break;
                case "RIGHT": p.SetButtonState(Xbox360Button.Right, pressed); break;
                case "XBOX":
                case "GUIDE": p.SetButtonState(Xbox360Button.Guide, pressed); break;
                case "LT":
                    // Treat a mapped button press as full pull; real analog value passes through.
                    p.SetSliderValue(Xbox360Slider.LeftTrigger,
                        pressed ? (byte)255 : frame.LTrigger);
                    break;
                case "RT":
                    p.SetSliderValue(Xbox360Slider.RightTrigger,
                        pressed ? (byte)255 : frame.RTrigger);
                    break;
            }
        }

        p.SetAxisValue(Xbox360Axis.LeftThumbX, frame.Lx);
        p.SetAxisValue(Xbox360Axis.LeftThumbY, frame.Ly);
        p.SetAxisValue(Xbox360Axis.RightThumbX, frame.Rx);
        p.SetAxisValue(Xbox360Axis.RightThumbY, frame.Ry);

        p.SubmitReport();
    }

    private void PushDualShock4(InputFrame frame, Mapping map)
    {
        var p = _ds4!;
        p.AutoSubmitReport = false;

        // DS4 sticks are unsigned bytes (128 = center), Y axis NOT inverted
        // relative to X360 API in the ViGEm client (client handles conversion).
        sbyte ToByte(short v) => (sbyte)Math.Clamp(v / 256, -128, 127);
        byte ToUByte(short v) => (byte)Math.Clamp(128 + v / 256, 0, 255);

        var dpad = DualShock4DPadDirection.None;
        var up = false, down = false, left = false, right = false;

        for (var i = 0; i < frame.Buttons.Length; i++)
        {
            if (!map.TryGetVirtualButton(i, out var virtualName)) continue;
            var pressed = frame.Buttons[i];
            switch (virtualName)
            {
                case "A":
                case "CROSS": p.SetButtonState(DualShock4Button.Cross, pressed); break;
                case "B":
                case "CIRCLE": p.SetButtonState(DualShock4Button.Circle, pressed); break;
                case "X":
                case "SQUARE": p.SetButtonState(DualShock4Button.Square, pressed); break;
                case "Y":
                case "TRIANGLE": p.SetButtonState(DualShock4Button.Triangle, pressed); break;
                case "LB": p.SetButtonState(DualShock4Button.LeftShoulder, pressed); break;
                case "RB": p.SetButtonState(DualShock4Button.RightShoulder, pressed); break;
                case "BACK":
                case "SHARE": p.SetButtonState(DualShock4Button.Share, pressed); break;
                case "START":
                case "OPTIONS": p.SetButtonState(DualShock4Button.Options, pressed); break;
                case "LS": p.SetButtonState(DualShock4Button.ThumbLeft, pressed); break;
                case "RS": p.SetButtonState(DualShock4Button.ThumbRight, pressed); break;
                case "UP": up = pressed; break;
                case "DOWN": down = pressed; break;
                case "LEFT": left = pressed; break;
                case "RIGHT": right = pressed; break;
                case "XBOX":
                case "GUIDE":
                case "PS": p.SetSpecialButtonsFull((byte)(pressed ? 0b01 : 0)); break;
                case "TOUCH":
                case "TOUCHPAD": p.SetSpecialButtonsFull((byte)(pressed ? 0b10 : 0)); break;
                case "LT":
                    p.SetSliderValue(DualShock4Slider.LeftTrigger,
                        pressed ? (byte)255 : frame.LTrigger);
                    break;
                case "RT":
                    p.SetSliderValue(DualShock4Slider.RightTrigger,
                        pressed ? (byte)255 : frame.RTrigger);
                    break;
            }
        }

        dpad = (up, down, left, right) switch
        {
            (true, false, false, false) => DualShock4DPadDirection.North,
            (true, false, false, true) => DualShock4DPadDirection.Northeast,
            (false, false, false, true) => DualShock4DPadDirection.East,
            (false, true, false, true) => DualShock4DPadDirection.Southeast,
            (false, true, false, false) => DualShock4DPadDirection.South,
            (false, true, true, false) => DualShock4DPadDirection.Southwest,
            (false, false, true, false) => DualShock4DPadDirection.West,
            (true, false, true, false) => DualShock4DPadDirection.Northwest,
            _ => DualShock4DPadDirection.None,
        };
        p.SetDPadDirection(dpad);

        p.SetAxisValue(DualShock4Axis.LeftThumbX, ToUByte(frame.Lx));
        p.SetAxisValue(DualShock4Axis.LeftThumbY, ToUByte(frame.Ly));
        p.SetAxisValue(DualShock4Axis.RightThumbX, ToUByte(frame.Rx));
        p.SetAxisValue(DualShock4Axis.RightThumbY, ToUByte(frame.Ry));

        p.SubmitReport();
    }

    /// <summary>Latest rumble state a game pushed to the virtual pad.</summary>
    public (byte large, byte small, bool active) GetRumble() =>
        (_lastLarge, _lastSmall, _rumbleActive);

    public void Dispose() => Stop();
}
