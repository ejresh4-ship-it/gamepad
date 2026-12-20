using System.Text.Json.Serialization;

namespace GamePadStudio.Core;

public enum StickSide
{
    Left = 0,
    Right = 1,
}

/// <summary>
/// Full mapping model. JSON shape is identical to the web app's Mapping object,
/// so profiles exported from the web UI load without conversion.
/// </summary>
public class Mapping
{
    [JsonPropertyName("buttons")]
    public Dictionary<string, string> Buttons { get; set; } = new();

    [JsonPropertyName("sticks")]
    public Dictionary<string, StickConfig> Sticks { get; set; } = new()
    {
        ["left"] = new StickConfig(),
        ["right"] = new StickConfig(),
    };

    [JsonPropertyName("triggerThreshold")]
    public float TriggerThreshold { get; set; } = 0.05f;

    public StickConfig GetStick(StickSide side) =>
        Sticks.TryGetValue(side == StickSide.Left ? "left" : "right", out var s)
            ? s
            : new StickConfig();

    /// <summary>Physical index -> virtual button, after dead-zone / sensitivity processing.</summary>
    public bool TryGetVirtualButton(int physicalIndex, out string virtualButton) =>
        Buttons.TryGetValue(physicalIndex.ToString(), out virtualButton!);
}

public class StickConfig
{
    [JsonPropertyName("deadZone")]
    public float DeadZone { get; set; } = 0.08f;

    [JsonPropertyName("sensitivity")]
    public float Sensitivity { get; set; } = 1.0f;

    [JsonPropertyName("invertX")]
    public bool InvertX { get; set; }

    [JsonPropertyName("invertY")]
    public bool InvertY { get; set; }
}

/// <summary>One saved profile row (matches the web app's game_profiles table).</summary>
public class GameProfile
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = "";

    [JsonPropertyName("game_name")]
    public string? GameName { get; set; }

    [JsonPropertyName("virtual_console")]
    public string VirtualConsole { get; set; } = "xbox360";

    [JsonPropertyName("mapping")]
    public Mapping Mapping { get; set; } = new();
}

public static class MappingSanitizer
{
    public static Mapping Sanitize(Mapping? raw)
    {
        var m = raw ?? new Mapping();
        if (m.Buttons is null) m.Buttons = new();
        if (m.Sticks is null) m.Sticks = new Dictionary<string, StickConfig>
        {
            ["left"] = new StickConfig(),
            ["right"] = new StickConfig(),
        };
        if (!m.Sticks.ContainsKey("left")) m.Sticks["left"] = new StickConfig();
        if (!m.Sticks.ContainsKey("right")) m.Sticks["right"] = new StickConfig();
        m.TriggerThreshold = Math.Clamp(m.TriggerThreshold, 0f, 1f);
        foreach (var s in m.Sticks.Values)
        {
            s.DeadZone = Math.Clamp(s.DeadZone, 0f, 1f);
            s.Sensitivity = Math.Clamp(s.Sensitivity, 0.1f, 3f);
        }
        return m;
    }
}
