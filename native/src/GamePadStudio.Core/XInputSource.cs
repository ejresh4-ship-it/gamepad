using System.Runtime.InteropServices;

namespace GamePadStudio.Core;

/// <summary>
/// Fallback source for pads that already enumerate as XInput (many modern pads do).
/// XP MX312S usually arrives as HID, but keeping XInput here covers the other case.
/// </summary>
public sealed class XInputSource : IPhysicalSource
{
    private readonly CancellationTokenSource _cts = new();
    private Task? _loop;
    private bool _wasConnected;

    public string DeviceName { get; private set; } = "XInput device";
    public ushort VendorId { get; private set; }
    public ushort ProductId { get; private set; }
    public bool IsConnected { get; private set; }
    public event Action<InputFrame>? FrameArrived;
    public event Action? Disconnected;

    public void Start()
    {
        _loop = Task.Run(() => PollLoop(_cts.Token));
    }

    public void Stop()
    {
        _cts.Cancel();
        try { _loop?.Wait(300); } catch (AggregateException) { }
        IsConnected = false;
    }

    public void Dispose() => Stop();

    /// <summary>Sends real rumble to an XInput pad via XInputSetState; false if the pad is absent.</summary>
    public bool TryRumble(byte large, byte small, int durationMs)
    {
        if (!IsConnected) return false;
        var vib = new XINPUT_VIBRATION
        {
            wLeftMotorSpeed = (ushort)(large << 8 | large),   // 0-255 -> 0-65535
            wRightMotorSpeed = (ushort)(small << 8 | small),
        };
        if (XInputSetState(0, ref vib) != 0) return false;
        if (durationMs > 0)
        {
            Task.Run(async () =>
            {
                try
                {
                    await Task.Delay(durationMs);
                    var off = new XINPUT_VIBRATION();
                    XInputSetState(0, ref off);
                }
                catch { }
            });
        }
        return true;
    }

    private async void PollLoop(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            var ok = XInputGetState(0, out var state) == 0;
            if (ok != _wasConnected)
            {
                _wasConnected = ok;
                IsConnected = ok;
                if (!ok) Disconnected?.Invoke();
            }
            if (ok)
            {
                var s = state.Gamepad;
                var buttons = new bool[17];
                buttons[0] = (s.wButtons & 0x1000) != 0; // A
                buttons[1] = (s.wButtons & 0x2000) != 0; // B
                buttons[2] = (s.wButtons & 0x4000) != 0; // X
                buttons[3] = (s.wButtons & 0x8000) != 0; // Y
                buttons[4] = (s.wButtons & 0x0100) != 0; // LB
                buttons[5] = (s.wButtons & 0x0200) != 0; // RB
                buttons[6] = s.bLeftTrigger > 0;
                buttons[7] = s.bRightTrigger > 0;
                buttons[8] = (s.wButtons & 0x0020) != 0; // Back
                buttons[9] = (s.wButtons & 0x0010) != 0; // Start
                buttons[10] = (s.wButtons & 0x0080) != 0; // LS
                buttons[11] = (s.wButtons & 0x0040) != 0; // RS
                buttons[12] = (s.wButtons & 0x0001) != 0; // Up
                buttons[13] = (s.wButtons & 0x0002) != 0; // Down
                buttons[14] = (s.wButtons & 0x0004) != 0; // Left
                buttons[15] = (s.wButtons & 0x0008) != 0; // Right
                buttons[16] = (s.wButtons & 0x0400) != 0; // Guide

                var frame = new InputFrame(
                    buttons,
                    s.sThumbLX, s.sThumbLY,
                    s.sThumbRX, s.sThumbRY,
                    s.bLeftTrigger, s.bRightTrigger);
                FrameArrived?.Invoke(frame);
            }
            try { await Task.Delay(8, ct); } catch (TaskCanceledException) { break; }
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct XINPUT_STATE
    {
        public uint dwPacketNumber;
        public XINPUT_GAMEPAD Gamepad;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct XINPUT_GAMEPAD
    {
        public ushort wButtons;
        public byte bLeftTrigger;
        public byte bRightTrigger;
        public short sThumbLX;
        public short sThumbLY;
        public short sThumbRX;
        public short sThumbRY;
    }

    [DllImport("xinput1_4.dll", SetLastError = true)]
    private static extern uint XInputGetState(uint userIndex, out XINPUT_STATE state);

    [StructLayout(LayoutKind.Sequential)]
    private struct XINPUT_VIBRATION
    {
        public ushort wLeftMotorSpeed;
        public ushort wRightMotorSpeed;
    }

    [DllImport("xinput1_4.dll", SetLastError = true)]
    private static extern uint XInputSetState(uint userIndex, ref XINPUT_VIBRATION vibration);
}
