using ContactManager.Domain.Model;

namespace ContactManager.Data.Repositories;

public class FileRepository : IRepository
{
    private readonly List<Contact> contacts = new List<Contact>();
    private readonly string filePath;
        private int GetNextContactId()
    {
        int? maxId = contacts.Max(c => c.Id);
        return maxId.HasValue ? maxId.Value + 1 : 1;
    }

    private void SaveToFile()
    {
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }

        string json = System.Text.Json.JsonSerializer.Serialize(contacts);
        File.WriteAllText(filePath, json);
    }

    private void LoadFromFile()
    {
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            var loadedContacts = System.Text.Json.JsonSerializer.Deserialize<List<Contact>>(json);
            if (loadedContacts != null)
            {
                contacts.AddRange(loadedContacts);
            }
        }
    }

    public FileRepository(string filePath)
    {
        this.filePath = filePath;
    }

    public void CreateContact(Contact contact)
    {
        if (!contact.Id.HasValue)
        {
            contact.Id = GetNextContactId();
        }
        else
        {
            // TODO: check for duplicate Id
        }

        contacts.Add(contact);
        SaveToFile();
    }

    public void DeleteContact(int contactId)
    {
        var contact = contacts.FirstOrDefault(c => c.Id == contactId);
        if (contact != null)
        {
            contacts.Remove(contact);
        }

        SaveToFile();
    }  

    public IEnumerable<Contact> ReadContactAll()
    {
        contacts.Clear();

        LoadFromFile();

        return contacts;
    }

    public void UpdateContact(Contact contact)
    {
        var existingContact = contacts.FirstOrDefault(c => c.Id == contact.Id);
        if (existingContact != null)
        {
            contacts.Remove(existingContact);
        }
        contacts.Add(contact);

        SaveToFile();
    }
}
