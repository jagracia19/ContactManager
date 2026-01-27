using ContactManager.ConsoleApp.Menus;
using ContactManager.Data.Repositories;
using ContactManager.Domain.Model;
using ContactManager.UserInterface;

namespace ContactManager.Tests;

public class ConsoleAppTests : IDisposable
{
    private readonly FakeRepository repository;
    private readonly FakeUserInterface userInterface;

    public ConsoleAppTests()
    {
        repository = new FakeRepository();
        userInterface = new FakeUserInterface();
    }

    public void Dispose()
    {
    }

    [Fact]
    public void AddContact()
    {
        Menu? menu;
        char option;

        // Arrange
        menu = MenuCreator.DefineMenus(repository, userInterface);  // main menu
        userInterface.inputs.Add('1'.ToString());           // Go to add contact
        userInterface.inputs.Add("Joe");                    // First Name
        userInterface.inputs.Add("Smith");                  // Last Name
        userInterface.inputs.Add("976354791");              // Phone Number
        userInterface.inputs.Add("joe.smith@gmail.com");    // Email

        // Act
        menu.Display();                 // Display main menu
        option = menu.GetUserInput();   // Input option add contact
        menu = menu.SelectMenu(option); // Select add contact menu
        menu?.Display();                // Display add contacts

        // Assert
        Assert.True(true == userInterface.outputs.Any(line => line == "Contact added successfully!"));
        Assert.Single(repository.contacts);
        Assert.Equal(1, repository.contacts[0].Id);
        Assert.Equal("Joe", repository.contacts[0].FirstName);
        Assert.Equal("Smith", repository.contacts[0].LastName);
        Assert.Equal("976354791", repository.contacts[0].Phone);
        Assert.Equal("joe.smith@gmail.com", repository.contacts[0].Email);
    }

    [Fact]
    public void ListContacts()
    {
        Menu? menu;
        char option;

        // Arrange
        repository.contacts.Add(new Contact(123, "Joe", "Smith", "976354791", "joesmith@gmail.com"));
        repository.contacts.Add(new Contact(456, "Mary", "Selly", "456-48327", "maryselly@francostine.com"));
        menu = MenuCreator.DefineMenus(repository, userInterface);  // MainMenu
        userInterface.inputs.Add('2'.ToString());   // Go to List Contacts

        // Act
        menu.Display();                 // Display main menu
        option = menu.GetUserInput();   // Input option list contacts
        menu = menu.SelectMenu(option); // Select list contacts menu
        menu?.Display();                // Display list contacts

        // Assert
        int ixLine = 0;
        Assert.Equal(5, userInterface.outputs.Count);
        Assert.Equal("=== List Contacts ===", userInterface.outputs[ixLine++]);
        Assert.Equal("[123] Joe Smith (joesmith@gmail.com, 976354791)", userInterface.outputs[ixLine++]);
        Assert.Equal("[456] Mary Selly (maryselly@francostine.com, 456-48327)", userInterface.outputs[ixLine++]);
        Assert.Equal("", userInterface.outputs[ixLine++]);
        Assert.Equal("r: Return to Main Menu", userInterface.outputs[ixLine++]);
    }
}

public class FakeRepository : IRepository
{
    public readonly List<Contact> contacts = new List<Contact>();

    private int GetNextContactId()
    {
        var maxId = contacts.Max(c => c.Id);
        return maxId.HasValue ? maxId.Value + 1 : 1;
    }

    public void CreateContact(Contact contact)
    {
        contacts.Add(contact);
    }

    public void UpdateContact(Contact contact)
    {
        var existingContact = contacts.FirstOrDefault(c => c.Id == contact.Id);
        if (existingContact != null)
        {
            contacts.Remove(existingContact);
        }
        contacts.Add(contact);
    }

    public IEnumerable<Contact> ReadContactAll()
    {
        return contacts.ToArray();
    }

    public void DeleteContact(int contactId)
    {
        var contact = contacts.FirstOrDefault(c => c.Id == contactId);
        if (contact != null)
        {
            contacts.Remove(contact);
        }
    }
}

public class FakeUserInterface : IUserInterface
{
    public List<string?> outputs = new List<string?>();
    public List<string?> inputs = new List<string?>();

    public void Clear()
    {
        outputs.Clear();
    }

    public void Write(string message)
    {
        outputs.Add(message);
    }

    public void WriteLine(string? message = null)
    {
        if (message != null)
        {
            outputs.Add(message);
        }
        else
        {
            outputs.Add("");
        }
    }

    public string? ReadLine()
    {
        string? s = inputs.FirstOrDefault();
        if (s != null)
        {
            inputs.RemoveAt(0);
        }
        return s;
    }

    public char ReadKey()
    {
        string? s = inputs.FirstOrDefault();
        if (s != null)
        {
            inputs.RemoveAt(0);
            if (s.Length > 0)
            {
                return s[0];
            }
        }
        return '\0';
    }
}