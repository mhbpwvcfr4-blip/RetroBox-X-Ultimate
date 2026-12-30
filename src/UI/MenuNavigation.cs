
namespace RetroBox.UI;

public class MenuNavigation
{
    private readonly MainMenu menu;
    private int selectedIndex;

    public MenuNavigation(MainMenu menu)
    {
        this.menu = menu;
        selectedIndex = 0;
    }

    public string CurrentItem =>
        menu.MenuItems[selectedIndex];

    public void MoveDown()
    {
        selectedIndex =
            (selectedIndex + 1) % menu.MenuItems.Length;

        menu.SelectMenu(CurrentItem);
    }

    public void MoveUp()
    {
        selectedIndex =
            (selectedIndex - 1 + menu.MenuItems.Length)
            % menu.MenuItems.Length;

        menu.SelectMenu(CurrentItem);
    }

    public void Confirm()
    {
        menu.SelectMenu(CurrentItem);
    }
}
