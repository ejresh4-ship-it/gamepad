using System.IO;
using System.Text.Json;

namespace GamePadStudio.Core;

/// <summary>App-level settings persisted next to profiles.</summary>
public class AppSettings
{
    public string Language { get; set; } = "fa";
    public string? LastVirtualConsole { get; set; }
    public string? LastProfile { get; set; }
    public bool HidePhysicalPad { get; set; }
    public int RumbleIntensity { get; set; } = 100;
}

public static class SettingsStore
{
    private static readonly string Path_ = System.IO.Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "GamePadStudio",
        "settings.json");

    private static readonly JsonSerializerOptions Opts = new() { WriteIndented = true };

    public static AppSettings Load()
    {
        try
        {
            if (!File.Exists(Path_)) return new AppSettings();
            return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(Path_), Opts) ?? new AppSettings();
        }
        catch (JsonException)
        {
            return new AppSettings();
        }
    }

    public static void Save(AppSettings s)
    {
        Directory.CreateDirectory(System.IO.Path.GetDirectoryName(Path_)!);
        File.WriteAllText(Path_, JsonSerializer.Serialize(s, Opts));
    }
}
