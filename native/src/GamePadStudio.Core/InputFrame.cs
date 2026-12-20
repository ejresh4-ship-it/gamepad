namespace GamePadStudio.Core;

/// <summary>One unified input frame from the physical pad, before mapping.</summary>
public readonly record struct InputFrame(
    bool[] Buttons,
    short Lx, short Ly, short Rx, short Ry,
    byte LTrigger, byte RTrigger);

public interface IPhysicalSource : IDisposable
{
    string DeviceName { get; }
    ushort VendorId { get; }
    ushort ProductId { get; }
    bool IsConnected { get; }
    event Action<InputFrame>? FrameArrived;
    event Action? Disconnected;
    void Start();
    void Stop();
    /// <summary>Sends a real rumble command to the physical pad. False when unsupported.</summary>
    bool TryRumble(byte large, byte small, int durationMs);
}

public static class InputNormalizer
{
    /// <summary>Apply dead zone, sensitivity, and inversion from the mapping.</summary>
    public static InputFrame Apply(InputFrame raw, Mapping map)
    {
        var left = ApplyStick(raw.Lx, raw.Ly, map.GetStick(StickSide.Left));
        var right = ApplyStick(raw.Rx, raw.Ry, map.GetStick(StickSide.Right));
        return raw with { Lx = left.x, Ly = left.y, Rx = right.x, Ry = right.y };
    }

    private static (short x, short y) ApplyStick(short x, short y, StickConfig cfg)
    {
        float fx = x / 32768f;
        float fy = y / 32768f;
        if (cfg.InvertX) fx = -fx;
        if (cfg.InvertY) fy = -fy;

        var mag = MathF.Sqrt(fx * fx + fy * fy);
        if (mag < cfg.DeadZone)
        {
            return (0, 0);
        }

        // Rescale so output starts at 0 right outside the dead zone.
        var scaled = (mag - cfg.DeadZone) / (1f - cfg.DeadZone);
        scaled = MathF.Pow(scaled * cfg.Sensitivity, 1f);
        if (scaled > 1f) scaled = 1f;

        var ratio = mag > 0f ? scaled / mag : 0f;
        fx *= ratio;
        fy *= ratio;

        return ((short)MathF.Round(fx * 32767f), (short)MathF.Round(fy * 32767f));
    }
}
