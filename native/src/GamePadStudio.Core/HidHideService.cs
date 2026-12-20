using Nefarius.Drivers.HidHide;

namespace GamePadStudio.Core;

/// <summary>
/// Optional HidHide integration: hides the physical pad from games so only the
/// virtual Xbox 360 controller is visible (prevents double input). Requires the
/// HidHide driver; degrades gracefully when it is not installed.
/// </summary>
public sealed class HidHideService : IDisposable
{
    private HidHideControlService? _service;
    public bool Available { get; private set; }
    public string Status { get; private set; } = "";

    public bool Check()
    {
        try
        {
            _service = new HidHideControlService();
            Available = true;
            Status = "HidHide driver loaded";
        }
        catch (Exception ex) when (ex is DllNotFoundException or IOException or TimeoutException or InvalidOperationException)
        {
            Available = false;
            Status = $"HidHide not available: {ex.Message}";
        }
        return Available;
    }

    /// <summary>Hides a device path. Fails silently when HidHide is not present.</summary>
    public bool TryHide(string devicePath)
    {
        if (!Available || _service is null) return false;
        try
        {
            // CRITICAL ORDER: our own process must be allowlisted BEFORE the device
            // is hidden, otherwise this app loses the ability to read the pad.
            var appExe = Environment.ProcessPath
                         ?? System.Reflection.Assembly.GetExecutingAssembly().Location;
            var forApp = _service.GetConfigurationForApplication(appExe);
            forApp.IsHidden = false;
            _service.SetConfigurationForApplication(forApp);

            // Re-read to confirm the allowlist entry really took effect.
            var check = _service.GetConfigurationForApplication(appExe);
            if (check.IsHidden)
            {
                Status = "Allowlist for this app failed; device left visible";
                return false;
            }

            var current = _service.GetHiddenDevices();
            if (!current.Contains(devicePath))
            {
                current.Add(devicePath);
                _service.SetHiddenDevices(current);
            }
            Status = "Physical pad hidden from other apps";
            return true;
        }
        catch
        {
            return false;
        }
    }

    public bool TryUnhideAll()
    {
        if (!Available || _service is null) return false;
        try
        {
            _service.SetHiddenDevices(new List<string>());
            return true;
        }
        catch
        {
            return false;
        }
    }

    public void Dispose()
    {
        _service = null;
    }
}
