using ContactManager.Data.Repositories;
using ContactManager.UserInterface;

namespace ContactManager.ConsoleApp.Menus;

public class ListContactsMenu : Menu
{
    public ListContactsMenu(string title, IRepository repository, IUserInterface userInterface) : base(title, repository, userInterface)
    {
    }

    protected override void DisplayMenu()
    {
        base.DisplayMenu();

        if (Repository != null)
        {
            var contacts = Repository.ReadContactAll();
            foreach (var contact in contacts)
            {
                UserInterface.WriteLine($"[{contact.Id}] {contact.FirstName} {contact.LastName} ({contact.Email}, {contact.Phone})");
            }
        }
    }

}
