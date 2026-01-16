using ContactManager.Domain.Model;
using ContactManager.Data.Repositories;
using ContactManager.UserInterface;

namespace ContactManager.ConsoleApp.Menus;

public class AddContactMenu : Menu
{
    public AddContactMenu(string title, IRepository repository, IUserInterface userInterface) : base(title, repository, userInterface)
    {
    }
    protected override void DisplayMenu()
    {
        base.DisplayMenu();

        UserInterface.WriteLine("Enter contact details:");
        UserInterface.Write("First Name: ");
        string? firstName = UserInterface.ReadLine();
        UserInterface.Write("Last Name: ");
        string? lastName = UserInterface.ReadLine();
        UserInterface.Write("Email: ");
        string? email = UserInterface.ReadLine();
        UserInterface.Write("Phone: ");
        string? phone = UserInterface.ReadLine();
        if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName) ||
            string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(phone))
        {
            ShowError("All fields are required.");
            return;
        }

        int newId = Repository.GetNextContactId();

        var newContact = new Contact(newId, firstName.Trim(), lastName.Trim(), email.Trim(), phone.Trim());
        Repository.CreateContact(newContact);

        UserInterface.WriteLine("Contact added successfully!");
    }
}
