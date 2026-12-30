
namespace RetroBox.UI;

public class AppSettings
{
    public string Theme { get; set; } = "Dark";
    public string Language { get; set; } = "English";
    public bool SoundEnabled { get; set; } = true;
    public bool Fullscreen { get; set; } = true;

    public void Reset()
    {
        Theme = "Dark";
        Language = "English";
        SoundEnabled = true;
        Fullscreen = true;
    }
}
