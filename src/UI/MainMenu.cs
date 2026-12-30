
namespace RetroBox.UI;

public class MainMenu
{
    public string AppName => "RETROBOX X";
    public string Version => "ULTIMATE EDITION";

    public string[] MenuItems =>
    [
        "MY GAMES",
        "FAVORITES",
        "RECENTLY PLAYED",
        "SETTINGS"
    ];

    public string SelectedMenu { get; private set; } = "MY GAMES";

    public void SelectMenu(string menu)
    {
        if (MenuItems.Contains(menu))
        {
            SelectedMenu = menu;
        }
    }
}
