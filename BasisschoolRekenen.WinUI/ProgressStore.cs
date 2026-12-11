using System.Text.Json;
using System.Text.Json.Serialization;

namespace BasisschoolRekenen_WinUI;

public sealed class Progress
{
    public int CompletedRounds { get; set; }
    public int CorrectFirstTime { get; set; }
    public int Stars { get; set; }

    [JsonIgnore] public bool CanSave { get; set; } = true;
}

public static class ProgressStore
{
    /// <summary>
    /// Loads saved progress, or starts with empty progress when the file does not exist.
    /// </summary>
    /// <param name="path">The path to the saved progress file.</param>
    /// <returns>The saved progress, or empty progress when no file exists.</returns>
    public static Progress Load(string path)
    {
        string json;
        try
        {
            json = File.ReadAllText(path);
        }
        catch (FileNotFoundException)
        {
            return new Progress();
        }
        catch (DirectoryNotFoundException)
        {
            return new Progress();
        }

        var progress = JsonSerializer.Deserialize<Progress>(json) ?? throw new JsonException("De voortgang is leeg.");
        if (progress.CompletedRounds < 0 || progress.CorrectFirstTime < 0 || progress.Stars < 0)
        {
            throw new JsonException("De voortgang bevat ongeldige aantallen.");
        }

        return progress;
    }

    /// <summary>
    /// Saves progress to a temporary file before replacing the previous save.
    /// </summary>
    /// <param name="path">The path where progress should be saved.</param>
    /// <param name="progress">The progress to save.</param>
    public static void Save(string path, Progress progress)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path) ??
                                  throw new ArgumentException("Een map is vereist.", nameof(path)));
        var temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            File.WriteAllText(temporary, JsonSerializer.Serialize(progress));
            File.Move(temporary, path, true);
        }
        finally
        {
            if (File.Exists(temporary))
            {
                File.Delete(temporary);
            }
        }
    }
}
