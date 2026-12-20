using System.Text.Json;

namespace GamePadStudio.Core;

/// <summary>
/// Stores profiles as JSON files under %LOCALAPPDATA%\GamePadStudio\Profiles.
/// Import from the web app works because the JSON shape is identical.
/// </summary>
public class ProfileStore
{
    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
    };

    private readonly string _dir;

    public ProfileStore()
    {
        var root = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "GamePadStudio");
        _dir = Path.Combine(root, "Profiles");
        Directory.CreateDirectory(_dir);
    }

    public string DirectoryPath => _dir;

    public IReadOnlyList<(string File, GameProfile Profile)> LoadAll()
    {
        var list = new List<(string, GameProfile)>();
        foreach (var file in Directory.EnumerateFiles(_dir, "*.json"))
        {
            try
            {
                var prof = JsonSerializer.Deserialize<GameProfile>(File.ReadAllText(file), JsonOpts);
                if (prof is null || string.IsNullOrWhiteSpace(prof.Name)) continue;
                MappingSanitizer.Sanitize(prof.Mapping);
                list.Add((file, prof));
            }
            catch (JsonException)
            {
                // A corrupt file must not take the app down; skip it.
            }
        }
        return list;
    }

    public string Save(GameProfile profile)
    {
        var safe = string.Join('_', profile.Name.Split(Path.GetInvalidFileNameChars()));
        var path = Path.Combine(_dir, safe + ".json");
        File.WriteAllText(path, JsonSerializer.Serialize(profile, JsonOpts));
        return path;
    }

    public void Delete(string fileName)
    {
        var full = Path.Combine(_dir, Path.GetFileName(fileName));
        if (File.Exists(full)) File.Delete(full);
    }

    /// <summary>Read a profile (or an array of them, as exported by the web app's
    /// "export all") and store every entry.</summary>
    public IReadOnlyList<GameProfile> ImportFile(string sourcePath)
    {
        var text = File.ReadAllText(sourcePath);
        var imported = new List<GameProfile>();

        try
        {
            using var doc = JsonDocument.Parse(text);
            if (doc.RootElement.ValueKind == JsonValueKind.Array)
            {
                foreach (var el in doc.RootElement.EnumerateArray())
                {
                    var prof = el.Deserialize<GameProfile>(JsonOpts);
                    if (prof is null || string.IsNullOrWhiteSpace(prof.Name)) continue;
                    MappingSanitizer.Sanitize(prof.Mapping);
                    Save(prof);
                    imported.Add(prof);
                }
            }
            else
            {
                var one = doc.RootElement.Deserialize<GameProfile>(JsonOpts)
                    ?? throw new InvalidDataException("Not a GamePad Studio profile.");
                MappingSanitizer.Sanitize(one.Mapping);
                if (string.IsNullOrWhiteSpace(one.Name)) one.Name = Path.GetFileNameWithoutExtension(sourcePath);
                Save(one);
                imported.Add(one);
            }
        }
        catch (JsonException)
        {
            throw new InvalidDataException("Not a GamePad Studio profile.");
        }

        if (imported.Count == 0) throw new InvalidDataException("No profiles found in file.");
        return imported;
    }

    public string Export(GameProfile profile, string destPath)
    {
        File.WriteAllText(destPath, JsonSerializer.Serialize(profile, JsonOpts));
        return destPath;
    }
}
