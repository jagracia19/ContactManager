namespace ContactManager.ConsoleApp.Menus;

public class MenuOption
{
    public char Key { get; set; }
    public string Description { get; set; } = String.Empty;
    public Menu? Menu { get; set; }

    public MenuOption(char key, string description, Menu? menu)
    {
        Key = key;
        Description = description;
        Menu = menu;
    }
}
