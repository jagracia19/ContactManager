using ContactManager.Data.Repositories;
using ContactManager.UserInterface;

namespace ContactManager.ConsoleApp.Menus;

public class Menu
{
    static public readonly char InvalidInput = '\0';
    
    public string Title { get; }
    protected IRepository Repository { get; }
    protected IUserInterface UserInterface { get; }
    public List<MenuOption> Options { get; } = new List<MenuOption>();
    //public Menu? PreviousMenu { get; set; } = null;


    public Menu(string title, IRepository repository, IUserInterface userInterface)
    {
        Title = title;
        Repository = repository;
        UserInterface = userInterface;
    }

    protected void DisplayTitle()
    {
        UserInterface.WriteLine($"=== {Title} ===");
    }

    protected void DisplayOptions()
    {
        foreach (var option in Options)
        {
            UserInterface.WriteLine($"{option.Key}: {option.Description}");
        }
    }

    protected virtual void DisplayMenu()
    {
        // can be overridden in derived classes
    }

    public virtual void Display()
    {
        UserInterface.Clear();
        DisplayTitle();
        DisplayMenu();
        UserInterface.WriteLine();
        DisplayOptions();
    }

    public char GetUserInput()
    {
        UserInterface.Write("Select option?");
        //string? input = UserInterface.ReadLine();
        //if ( string.IsNullOrWhiteSpace(input) || input.Trim().Length == 0)
        //{
        //    ShowError("Invalid input");
        //    return InvalidInput;
        //}
        //char key = input.Trim()[0];
        char key = UserInterface.ReadKey();
        return key;
    }

    public virtual Menu? SelectMenu(char key)
    {
        var option = Options.FirstOrDefault(o => o.Key == key);
        if (option == null)
        {
            ShowError("Invalid option");
            return this;
        }
        else if (option.Menu == null)
        {
            if (string.Equals(option.Description, "exit", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }
            else
            {
                ShowError("Option not implemented");
                return this;
            }
        }
        else
        {
             return option.Menu;
        }
    }    

    protected void ShowError(string message)
    {
        //UserInterface.ForegroundColor = ConsoleColor.Red;
        UserInterface.WriteLine(message);
        //UserInterface.ResetColor();

        System.Threading.Thread.Sleep(1000);
    }

}
