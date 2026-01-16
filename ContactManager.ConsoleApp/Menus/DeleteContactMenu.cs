using ContactManager.Data.Repositories;
using ContactManager.UserInterface;

namespace ContactManager.ConsoleApp.Menus;

public class DeleteContactMenu : Menu
{
    public DeleteContactMenu(string title, IRepository repository, IUserInterface userInterface) : base(title, repository, userInterface)
    {
    }

    protected override void DisplayMenu()
    {
        UserInterface.WriteLine("Enter the ID of the contact you wish to delete:");

        int contactId;
        string? input = UserInterface.ReadLine();
        if ((input == null) || (int.TryParse(input, out contactId) == false))
        {
            ShowError("Invalid contact ID format.");
            return;
        }

        var contact = Repository.ReadContactAll().FirstOrDefault(c => c.Id == contactId);
        if (contact == null) {
            ShowError("Contact not found.");
            return;
        }

        Repository.DeleteContact(contactId);
        UserInterface.WriteLine($"Contact ID {contactId} has been deleted.");
    }
}
