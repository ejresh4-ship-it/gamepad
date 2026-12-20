using System.Diagnostics;
using System.Security.Principal;

namespace GamePadStudio.Core;

public enum DriverState
{
    Unknown,
    Installed,
    Missing,
    InstallPending,
}

/// <summary>
/// Detects whether the ViGEmBus and HidHide kernel drivers are installed and can
/// launch their MSI installers with admin approval when missing. Never claims a
/// driver exists when it does not.
/// </summary>
public sealed class DriverInstaller
{
    /// <summary>Pinned to the final 1.22.0 release; the project was retired Nov 2023 and will not see newer builds.</summary>
    public const string VigemUrl = "https://github.com/nefarius/ViGEmBus/releases/download/ViGEmBus-v1.22.0/ViGEmBus_Setup.exe";
    public const string HidHideUrl = "https://github.com/nefarius/HidHide/releases/latest/download/HidHideSetup.exe";

    /// <summary>ViGEmBus ships as a signed driver; its service marks it installed.</summary>
    public DriverState CheckViGEmBus()
    {
        var svc = Registry.ServiceExists("ViGEmBus");
        if (svc is null) return DriverState.Unknown;
        return svc.Value ? DriverState.Installed : DriverState.Missing;
    }

    public DriverState CheckHidHide()
    {
        var svc = Registry.ServiceExists("HidHide");
        if (svc is null) return DriverState.Unknown;
        return svc.Value ? DriverState.Installed : DriverState.Missing;
    }

    public static bool IsAdmin() =>
        new WindowsPrincipal(WindowsIdentity.GetCurrent())
            .IsInRole(WindowsBuiltInRole.Administrator);

    /// <summary>
    /// Launches the official signed installer from the given local file and waits
    /// for it to finish. The user sees the real driver vendor's UAC + wizard.
    /// </summary>
    public bool RunInstaller(string setupExePath)
    {
        if (!File.Exists(setupExePath)) return false;
        var psi = new ProcessStartInfo
        {
            FileName = setupExePath,
            UseShellExecute = true,
            Verb = "runas", // triggers the real UAC prompt
        };
        using var p = Process.Start(psi);
        if (p is null) return false;
        p.WaitForExit(10 * 60 * 1000);
        return p.HasExited && p.ExitCode == 0;
    }

    private static class Registry
    {
        public static bool? ServiceExists(string serviceName)
        {
            using var key = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(
                $@"SYSTEM\CurrentControlSet\Services\{serviceName}");
            if (key is null) return false;
            return true;
        }
    }
}
