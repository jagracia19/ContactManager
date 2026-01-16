using ContactManager.Data.Repositories;
using ContactManager.UserInterface;

namespace ContactManager.ConsoleApp.Menus;

public class ViewContactMenu : Menu
{
    public ViewContactMenu(string title, IRepository repository, IUserInterface userInterface) : base(title, repository, userInterface)
    {
    }

    protected override void DisplayMenu()
    {
        base.DisplayMenu();

        UserInterface.WriteLine("Enter the ID of the contact you wish to update:");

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

        UserInterface.WriteLine($"Contact ID: {contact.Id}");
        UserInterface.WriteLine($"First Name: {contact.FirstName}");
        UserInterface.WriteLine($"Last Name: {contact.LastName}");
        UserInterface.WriteLine($"Email: {contact.Email}");
        UserInterface.WriteLine($"Phone Number: {contact.Phone}");
    }
}
