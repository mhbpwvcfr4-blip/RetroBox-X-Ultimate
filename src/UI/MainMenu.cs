namespace RetroBox.UI;

public class MainMenu
{
    public string AppName => "RETROBOX X";

    public string Version => "Ultimate Edition";

    public string[] MenuItems =>
    [
        "My Games",
        "Favorites",
        "Recently Played",
        "Settings"
    ];

    public string SelectedMenu { get; set; } = "My Games";
}