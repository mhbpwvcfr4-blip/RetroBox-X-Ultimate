
namespace RetroBox.Library;

public class Game
{
    public string Id { get; set; } = Guid.NewGuid().ToString();

    public string Title { get; set; } = "";

    public string Platform { get; set; } = "";

    public int ReleaseYear { get; set; }

    public string CoverPath { get; set; } = "";

    public bool IsFavorite { get; set; }

    public string RomPath { get; set; } = "";
}
