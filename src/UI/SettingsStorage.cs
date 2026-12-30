
using System.IO;
using System.Text.Json;

namespace RetroBox.UI;

public class SettingsStorage
{
    private readonly string filePath;

    public SettingsStorage(string filePath)
    {
        this.filePath = filePath;
    }

    public void Save(AppSettings settings)
    {
        string json = JsonSerializer.Serialize(
            settings,
            new JsonSerializerOptions
            {
                WriteIndented = true
            });

        File.WriteAllText(filePath, json);
    }

    public AppSettings Load()
    {
        if (!File.Exists(filePath))
        {
            return new AppSettings();
        }

        string json = File.ReadAllText(filePath);

        return JsonSerializer.Deserialize<AppSettings>(json)
               ?? new AppSettings();
    }
}
