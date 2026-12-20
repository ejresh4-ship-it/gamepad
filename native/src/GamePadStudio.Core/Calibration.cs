using System.Text.Json;
using System.Text.Json.Serialization;

namespace GamePadStudio.Core;

/// <summary>
/// Per-device calibration: where each button bit, hat nibble, and axis byte
/// actually lives inside the physical pad's HID input report. Learned by the
/// calibration wizard, stored per VID/PID, and used by the input parser
/// instead of heuristics once present.
/// </summary>
public class ButtonCal
{
    [JsonPropertyName("slot")] public int Slot { get; set; }     // InputFrame.Buttons index
    [JsonPropertyName("byte")] public int ByteIndex { get; set; }
    [JsonPropertyName("bit")] public int Bit { get; set; }
}

public class HatCal
{
    [JsonPropertyName("present")] public bool Present { get; set; }
    [JsonPropertyName("byte")] public int ByteIndex { get; set; }
}

public class AxisCal
{
    [JsonPropertyName("name")] public string Name { get; set; } = ""; // lx ly rx ry lt rt
    [JsonPropertyName("byte")] public int ByteIndex { get; set; }
    [JsonPropertyName("type")] public string Type { get; set; } = "u8"; // u8 (128 center) | s16
}

/// <summary>Rumble output report template for the physical pad.</summary>
public class RumbleCal
{
    [JsonPropertyName("reportId")] public byte ReportId { get; set; }
    [JsonPropertyName("size")] public int Size { get; set; }
    [JsonPropertyName("largeByte")] public int LargeByte { get; set; }
    [JsonPropertyName("smallByte")] public int SmallByte { get; set; }
}

public class DeviceCalibration
{
    [JsonPropertyName("vid")] public ushort Vid { get; set; }
    [JsonPropertyName("pid")] public ushort Pid { get; set; }
    [JsonPropertyName("buttons")] public List<ButtonCal> Buttons { get; set; } = new();
    [JsonPropertyName("hat")] public HatCal Hat { get; set; } = new();
    [JsonPropertyName("axes")] public List<AxisCal> Axes { get; set; } = new();
    [JsonPropertyName("rumble")] public RumbleCal? Rumble { get; set; }
}

public static class CalibrationStore
{
    private static readonly JsonSerializerOptions Opts = new() { WriteIndented = true };

    private static string Dir =>
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "GamePadStudio", "Calibration");

    private static string PathFor(ushort vid, ushort pid) =>
        Path.Combine(Dir, $"vid_{vid:X4}_pid_{pid:X4}.json");

    public static DeviceCalibration? Load(ushort vid, ushort pid)
    {
        try
        {
            var p = PathFor(vid, pid);
            if (!File.Exists(p)) return null;
            return JsonSerializer.Deserialize<DeviceCalibration>(File.ReadAllText(p), Opts);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    public static void Save(DeviceCalibration cal)
    {
        Directory.CreateDirectory(Dir);
        File.WriteAllText(PathFor(cal.Vid, cal.Pid), JsonSerializer.Serialize(cal, Opts));
    }

    public static void Delete(ushort vid, ushort pid)
    {
        var p = PathFor(vid, pid);
        if (File.Exists(p)) File.Delete(p);
    }

    public static bool Exists(ushort vid, ushort pid) => File.Exists(PathFor(vid, pid));
}
