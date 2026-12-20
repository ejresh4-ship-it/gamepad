using System.ComponentModel;
using System.Runtime.InteropServices;

namespace GamePadStudio.Core;

/// <summary>
/// Windows HID P/Invoke declarations used by HidInputSource.
/// </summary>
internal static class HidNative
{
    [DllImport("hid.dll", SetLastError = true)]
    public static extern void HidD_GetHidGuid(out Guid guid);

    [DllImport("hid.dll", SetLastError = true)]
    public static extern bool HidD_GetPreparsedData(SafeFileHandle handle, out IntPtr preparsed);

    [DllImport("hid.dll", SetLastError = true)]
    public static extern bool HidD_FreePreparsedData(IntPtr preparsed);

    [DllImport("hid.dll", SetLastError = true)]
    public static extern bool HidP_GetCaps(IntPtr preparsed, out HidCaps caps);

    [StructLayout(LayoutKind.Sequential)]
    public struct HidCaps
    {
        public ushort UsagePage;
        public ushort Usage;
        public ushort InputReportByteLength;
        public ushort OutputReportByteLength;
        public ushort FeatureReportByteLength;
        public ushort Reserved_0017; // pad
        public ushort Reserved_0018;
        public ushort NumberLinkCollectionNodes;
        public ushort NumberInputButtonCaps;
        public ushort NumberInputValueCaps;
        public ushort NumberInputDataIndices;
        public ushort NumberOutputButtonCaps;
        public ushort NumberOutputValueCaps;
        public ushort NumberOutputDataIndices;
        public ushort NumberFeatureButtonCaps;
        public ushort NumberFeatureValueCaps;
        public ushort NumberFeatureDataIndices;
    }
}

/// <summary>
/// Reads HID input reports directly from the physical pad. Catches generic USB
/// pads such as the XP MX312S (VID 0079 / PID 0006) that never show up as
/// XInput devices. Parsing is calibration-driven when a calibration exists for
/// the device, and heuristic otherwise.
/// </summary>
public sealed class HidInputSource : IPhysicalSource
{
    private readonly CancellationTokenSource _cts = new();
    private Task? _loop;
    private DeviceCalibration? _cal;

    /// <summary>Active calibration; the wizard assigns a learned one here without reconnecting.</summary>
    public DeviceCalibration? Calibration { get => _cal; set => _cal = value; }
    private SafeFileHandle? _outHandle;

    public string DeviceName { get; private set; } = "";
    public ushort VendorId { get; private set; }
    public ushort ProductId { get; private set; }
    public bool IsConnected { get; private set; }
    public event Action<InputFrame>? FrameArrived;
    public event Action? Disconnected;
    /// <summary>Raw input-report bytes, for the calibration wizard.</summary>
    public event Action<byte[]>? RawReport;

    public HidInputSource() : this(null) { }

    public HidInputSource(DeviceCalibration? calibration) => _cal = calibration;

    public static (string path, string name, ushort vid, ushort pid)? FindPad(
        ushort? wantVid = null, ushort? wantPid = null)
    {
        HidNative.HidD_GetHidGuid(out var hidGuid);
        var info = SetupDiGetClassDevs(ref hidGuid, IntPtr.Zero, IntPtr.Zero, DIGCF_PRESENT | DIGCF_DEVICEINTERFACE);
        try
        {
            var index = 0u;
            while (true)
            {
                var data = new SP_DEVICE_INTERFACE_DATA { cbSize = (uint)Marshal.SizeOf<SP_DEVICE_INTERFACE_DATA>() };
                if (!SetupDiEnumDeviceInterfaces(info, IntPtr.Zero, ref hidGuid, index++, ref data))
                    break;

                var needed = 0u;
                SetupDiGetDeviceInterfaceDetail(info, ref data, IntPtr.Zero, 0, ref needed, IntPtr.Zero);
                if (needed == 0) continue;

                var buf = Marshal.AllocHGlobal((int)needed);
                try
                {
                    Marshal.WriteInt32(buf, 0, (int)Marshal.SizeOf<SP_DEVICE_INTERFACE_DETAIL_DATA>());
                    if (!SetupDiGetDeviceInterfaceDetail(info, ref data, buf, needed, IntPtr.Zero, IntPtr.Zero))
                        continue;

                    var pathPtr = buf + 4;
                    var path = Marshal.PtrToStringUni(pathPtr);
                    if (string.IsNullOrEmpty(path)) continue;

                    using var h = CreateFile(path, 0, FileShare.ReadWrite, IntPtr.Zero, FileMode.Open, 0, IntPtr.Zero);
                    if (h.IsInvalid) continue;

                    var vid = (ushort)(ExtractDevProp(path, "vid_") & 0xFFFF);
                    var pid = (ushort)(ExtractDevProp(path, "pid_") & 0xFFFF);

                    if (wantVid.HasValue && vid != wantVid.Value) continue;
                    if (wantPid.HasValue && pid != wantPid.Value) continue;

                    var name = ExtractProductString(h) ?? path;
                    return (path, name, vid, pid);
                }
                finally
                {
                    Marshal.FreeHGlobal(buf);
                }
            }
            return null;
        }
        finally
        {
            SetupDiDestroyDeviceInfoList(info);
        }
    }

    private static uint ExtractDevProp(string path, string prefix)
    {
        var i = path.IndexOf(prefix, StringComparison.OrdinalIgnoreCase);
        if (i < 0 || i + prefix.Length + 4 > path.Length) return 0;
        return Convert.ToUInt32(path.Substring(i + prefix.Length, 4), 16);
    }

    private static string? ExtractProductString(SafeFileHandle h)
    {
        var buf = new byte[256];
        if (!HidD_GetProductString(h, buf, buf.Length)) return null;
        var chars = new char[128];
        for (var i = 0; i < 128; i++) chars[i] = (char)((buf[i * 2] << 8) | buf[i * 2 + 1]);
        var s = new string(chars).TrimEnd('\0');
        return s.Length > 0 ? s : null;
    }

    public void Start()
    {
        var found = FindPad();
        if (found is null)
        {
            IsConnected = false;
            return;
        }
        var (path, name, vid, pid) = found.Value;
        DeviceName = name;
        VendorId = vid;
        ProductId = pid;

        if (_cal is null) _cal = CalibrationStore.Load(vid, pid);
        _loop = Task.Run(() => ReadLoop(path, _cts.Token));
        IsConnected = true;
    }

    public void Stop()
    {
        _cts.Cancel();
        try { _loop?.Wait(300); } catch (AggregateException) { }
        _outHandle?.Dispose();
        _outHandle = null;
        IsConnected = false;
    }

    public void Dispose() => Stop();

    private void ReadLoop(string path, CancellationToken ct)
    {
        using var h = CreateFile(path, FileAccess.Read, FileShare.ReadWrite, IntPtr.Zero, FileMode.Open, 0, IntPtr.Zero);
        if (h.IsInvalid) return;

        // Separate handle for output reports (rumble). Opened for write only.
        _outHandle = CreateFile(path, FileAccess.Write, FileShare.ReadWrite, IntPtr.Zero, FileMode.Open, 0, IntPtr.Zero);

        HidNative.HidD_GetPreparsedData(h, out var pp);
        HidNative.HidD_GetCaps(pp, out var caps);
        HidNative.HidD_FreePreparsedData(pp);

        IsConnected = true;
        var buf = new byte[caps.InputReportByteLength > 0 ? caps.InputReportByteLength : 64];
        while (!ct.IsCancellationRequested)
        {
            int read;
            try
            {
                if (!ReadFile(h, buf, buf.Length, out read, IntPtr.Zero))
                {
                    IsConnected = false;
                    Disconnected?.Invoke();
                    break;
                }
            }
            catch (OperationCanceledException) { break; }

            if (read <= 0) continue;
            RawReport?.Invoke(buf[..read]);
            var frame = ParseReport(buf, read, caps);
            if (frame.HasValue) FrameArrived?.Invoke(frame.Value);
        }
        IsConnected = false;
    }

    /// <summary>Sends a rumble output report using the calibrated template.</summary>
    public bool TryRumble(byte large, byte small, int durationMs)
    {
        var rumble = _cal?.Rumble;
        if (rumble is null || _outHandle is null || _outHandle.IsInvalid) return false;

        var size = Math.Max(rumble.Size, 2);
        var buf = new byte[size];
        buf[0] = rumble.ReportId;
        if (rumble.LargeByte < size) buf[rumble.LargeByte] = large;
        if (rumble.SmallByte < size) buf[rumble.SmallByte] = small;

        if (!HidD_SetOutputReport(_outHandle, buf, buf.Length)) return false;

        // Auto-release after durationMs.
        if (durationMs > 0)
        {
            Task.Run(async () =>
            {
                await Task.Delay(durationMs);
                try
                {
                    if (_outHandle is { IsInvalid: false })
                    {
                        buf[rumble.LargeByte] = 0;
                        buf[rumble.SmallByte] = 0;
                        HidD_SetOutputReport(_outHandle, buf, buf.Length);
                    }
                }
                catch { /* device gone; nothing to release */ }
            });
        }
        return true;
    }

    /// <summary>
    /// Parses a raw HID input report. Uses the learned calibration when available;
    /// falls back to the two most common generic layouts otherwise. A definitive
    /// parse for the MX312S needs one calibration run on real hardware.
    /// </summary>
    private InputFrame? ParseReport(byte[] buf, int len, HidNative.HidCaps caps)
    {
        if (len < 3) return null;
        var buttons = new bool[17];

        if (_cal is not null)
        {
            // Calibration-driven: exact byte/bit positions.
            foreach (var b in _cal.Buttons)
            {
                if (b.ByteIndex < len)
                    buttons[b.Slot] = (buf[b.ByteIndex] & (1 << b.Bit)) != 0;
            }
            if (_cal.Hat.Present && _cal.Hat.ByteIndex < len)
                DecodeHat(buf[_cal.Hat.ByteIndex], buttons);

            short lx = 0, ly = 0, rx = 0, ry = 0;
            byte lt = 0, rt = 0;
            foreach (var a in _cal.Axes)
            {
                if (a.ByteIndex + 1 >= len) continue;
                switch (a.Name)
                {
                    case "lx": lx = ReadAxis(buf, a); break;
                    case "ly": ly = ReadAxis(buf, a); break;
                    case "rx": rx = ReadAxis(buf, a); break;
                    case "ry": ry = ReadAxis(buf, a); break;
                    case "lt": lt = a.Type == "s16" ? (byte)(BitConverter.ToInt16(buf, a.ByteIndex) >> 8) : buf[a.ByteIndex]; break;
                    case "rt": rt = a.Type == "s16" ? (byte)(BitConverter.ToInt16(buf, a.ByteIndex) >> 8) : buf[a.ByteIndex]; break;
                }
            }
            return new InputFrame(buttons, lx, ly, rx, ry, lt, rt);
        }

        // Heuristic fallback (no calibration yet).
        var bits = len > 1 ? buf[1] : (byte)0;
        var bits2 = len > 2 ? buf[2] : (byte)0;
        for (var i = 0; i < 8; i++) buttons[i] = (bits & (1 << i)) != 0;
        for (var i = 0; i < 8; i++) buttons[8 + i] = (bits2 & (1 << i)) != 0;
        if (len > 3) buttons[16] = (buf[3] & 1) != 0;

        var axisOffset = ReportAxisOffset(caps.UsagePage, caps.Usage, len);

        short Lx = 0, Ly = 0, Rx = 0, Ry = 0;
        byte lt = 0, rt = 0;
        if (len >= axisOffset + 8)
        {
            Lx = BitConverter.ToInt16(buf, axisOffset + 0);
            Ly = BitConverter.ToInt16(buf, axisOffset + 2);
            Rx = BitConverter.ToInt16(buf, axisOffset + 4);
            Ry = BitConverter.ToInt16(buf, axisOffset + 6);
            if (len >= axisOffset + 9) lt = buf[axisOffset + 8];
            if (len >= axisOffset + 10) rt = buf[axisOffset + 9];
        }
        else if (len >= axisOffset + 4)
        {
            Lx = (short)((buf[axisOffset + 0] - 128) << 8);
            Ly = (short)((buf[axisOffset + 1] - 128) << 8);
            Rx = (short)((buf[axisOffset + 2] - 128) << 8);
            Ry = (short)((buf[axisOffset + 3] - 128) << 8);
            if (len >= axisOffset + 5) lt = buf[axisOffset + 4];
            if (len >= axisOffset + 6) rt = buf[axisOffset + 5];
        }
        return new InputFrame(buttons, Lx, Ly, Rx, Ry, lt, rt);
    }

    private static short ReadAxis(byte[] buf, AxisCal a) =>
        a.Type == "s16"
            ? BitConverter.ToInt16(buf, a.ByteIndex)
            : (short)((buf[a.ByteIndex] - 128) << 8);

    /// <summary>
    /// Heuristic for where analog axes begin in the input report when no
    /// calibration exists.
    /// </summary>
    private static int ReportAxisOffset(ushort usagePage, ushort usage, int len)
    {
        if (usagePage == 0x01 && usage == 0x05) return 2;
        return 1;
    }

    /// <summary>Decodes a hat-switch nibble into UP/DOWN/LEFT/RIGHT slots.</summary>
    private static void DecodeHat(byte hat, bool[] buttons)
    {
        switch (hat & 0x0F)
        {
            case 0: buttons[12] = true; break;
            case 1: buttons[12] = true; buttons[15] = true; break;
            case 2: buttons[15] = true; break;
            case 3: buttons[13] = true; buttons[15] = true; break;
            case 4: buttons[13] = true; break;
            case 5: buttons[13] = true; buttons[14] = true; break;
            case 6: buttons[14] = true; break;
            case 7: buttons[12] = true; buttons[14] = true; break;
        }
    }

    private const uint DIGCF_PRESENT = 0x2;
    private const uint DIGCF_DEVICEINTERFACE = 0x10;

    [StructLayout(LayoutKind.Sequential)]
    private struct SP_DEVICE_INTERFACE_DATA
    {
        public uint cbSize;
        public Guid InterfaceClassGuid;
        public uint Flags;
        public nint Reserved;
    }

    [DllImport("setupapi.dll", SetLastError = true)]
    private static extern IntPtr SetupDiGetClassDevs(
        ref Guid classGuid, IntPtr enumerator, IntPtr hwndParent, uint flags);

    [DllImport("setupapi.dll", SetLastError = true)]
    private static extern bool SetupDiEnumDeviceInterfaces(
        IntPtr devInfo, IntPtr devInfoData, ref Guid interfaceClassGuid, uint memberIndex,
        ref SP_DEVICE_INTERFACE_DATA deviceInterfaceData);

    [DllImport("setupapi.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    private static extern bool SetupDiGetDeviceInterfaceDetail(
        IntPtr devInfo, ref SP_DEVICE_INTERFACE_DATA deviceInterfaceData,
        IntPtr detailData, uint detailSize, ref uint requiredSize, IntPtr deviceInfoData);

    [DllImport("setupapi.dll", SetLastError = true)]
    private static extern bool SetupDiDestroyDeviceInfoList(IntPtr devInfo);

    [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    private static extern SafeFileHandle CreateFile(
        string path, FileAccess access, FileShare share, IntPtr security,
        FileMode mode, uint flags, IntPtr template);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool ReadFile(
        SafeFileHandle h, byte[] buffer, int toRead, out int read, IntPtr overlapped);

    [DllImport("hid.dll", SetLastError = true)]
    private static extern bool HidD_GetProductString(SafeFileHandle h, byte[] buffer, int maxLen);

    [DllImport("hid.dll", SetLastError = true)]
    private static extern bool HidD_SetOutputReport(SafeFileHandle h, byte[] buffer, int size);
}
