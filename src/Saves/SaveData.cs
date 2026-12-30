
namespace RetroBox.Saves;

public class SaveData
{
    public string GameId { get; set; } = "";

    public string GameTitle { get; set; } = "";

    public string Platform { get; set; } = "";

    public DateTime SavedAt { get; set; } = DateTime.UtcNow;

    public int Slot { get; set; }

    public string StateFilePath { get; set; } = "";

    public string Notes { get; set; } = "";
}
