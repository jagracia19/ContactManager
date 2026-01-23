using ContactManager.Data.Repositories;
using ContactManager.Domain.Model;
using ContactManager.UserInterface;

namespace ContactManager.ConsoleApp.Menus;

public class UpdateContactMenu : Menu
{
    public UpdateContactMenu(string title, IRepository repository, IUserInterface userInterface) : base(title, repository, userInterface)
    {
    }

    protected override void DisplayMenu()
    {
        base.DisplayMenu();

        UserInterface.WriteLine("Enter the ID of the contact you wish to view:");

        int contactId;
        string? input = UserInterface.ReadLine();
        if ((input == null) || (int.TryParse(input, out contactId) == false))
        {
            ShowError("Invalid contact ID format.");
            return;
        }

        var contact = Repository.ReadContactAll().FirstOrDefault(c => c.Id == contactId);
        if (contact == null)
        {
            ShowError("Contact not found.");
            return;
        }

        UserInterface.WriteLine("Enter contact details:");

        UserInterface.Write($"First Name ({contact.FirstName}): ");
        string? firstName = UserInterface.ReadLine();
        if ((firstName == null) || (firstName.Length == 0))
        {
            firstName = contact.FirstName;
        }

        UserInterface.Write($"Last Name ({contact.LastName}): ");
        string? lastName = UserInterface.ReadLine();
        if ((lastName == null) || (lastName.Length == 0))
        {
            lastName = contact.LastName;
        }

        UserInterface.Write($"Phone ({contact.Phone}): ");
        string? phone = UserInterface.ReadLine();
        if ((phone == null) || (phone.Length == 0))
        {
            phone = contact.Phone;
        }

        UserInterface.Write($"Email ({contact.Email}): ");
        string? email = UserInterface.ReadLine();
        if ((email == null) || (email.Length == 0))
        {
            email = contact.Email;
        }
        
        if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName) ||
            string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(phone))
        {
            ShowError("All fields are required.");
            return;
        }

        var updateContact = new Contact(contactId, firstName.Trim(), lastName.Trim(), phone.Trim(), email.Trim());
        Repository.UpdateContact(updateContact);

        UserInterface.WriteLine("Contact update successfully!");
    }
}
