using ContactManager.Data.Repositories;
using ContactManager.UserInterface;

namespace ContactManager.ConsoleApp.Menus;

public class MenuCreator
{
    public static Menu DefineMenus(IRepository repository, IUserInterface userInterface)
    {
        // Menus
        Menu mainMenu = new Menu("Main Menu", repository, userInterface);
        AddContactMenu addContactMenu = new AddContactMenu("Add Contact", repository, userInterface);
        ListContactsMenu listContactsMenu = new ListContactsMenu("List Contacts", repository, userInterface);
        ViewContactMenu viewContactMenu = new ViewContactMenu("View Contact", repository, userInterface);
        UpdateContactMenu updateContactMenu = new UpdateContactMenu("Update Contact", repository, userInterface);
        DeleteContactMenu deleteContactMenu = new DeleteContactMenu("Delete Contact", repository, userInterface);

        // Main menu options
        mainMenu.Options.Add(new MenuOption('1', "Add contact", addContactMenu));
        mainMenu.Options.Add(new MenuOption('2', "List contacts", listContactsMenu));
        mainMenu.Options.Add(new MenuOption('3', "View contact", viewContactMenu));
        mainMenu.Options.Add(new MenuOption('4', "Update contact", updateContactMenu));
        mainMenu.Options.Add(new MenuOption('5', "Delete contact", deleteContactMenu));
        mainMenu.Options.Add(new MenuOption('x', "Exit", null));

        // Add contact menu options
        addContactMenu.Options.Add(new MenuOption('1', "Add another contact", addContactMenu));
        addContactMenu.Options.Add(new MenuOption('r', "Return to Main Menu", mainMenu));

        // List contact menu options
        listContactsMenu.Options.Add(new MenuOption('r', "Return to Main Menu", mainMenu));

        // View contact menu options
        viewContactMenu.Options.Add(new MenuOption('1', "View another contact", viewContactMenu));
        viewContactMenu.Options.Add(new MenuOption('r', "Return to Main Menu", mainMenu));

        // Update contact menu options
        updateContactMenu.Options.Add(new MenuOption('1', "Update another contact", updateContactMenu));
        updateContactMenu.Options.Add(new MenuOption('r', "Return to Main Menu", mainMenu));

        // Delete contact menu options
        deleteContactMenu.Options.Add(new MenuOption('1', "Delete another contact", deleteContactMenu));
        deleteContactMenu.Options.Add(new MenuOption('r', "Return to Main Menu", mainMenu));

        return mainMenu;
    }
}
