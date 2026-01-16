using ContactManager.Domain.Model;

namespace ContactManager.Data.Repositories;

public class MemoryRepository : IRepository
{
    private readonly List<Contact> contacts = new List<Contact>();

    public int GetNextContactId()
    {
        var maxId = contacts.Count == 0 ? 0 : contacts.Max(c => c.Id);
        return maxId + 1;
    }

    public void CreateContact(Contact contact)
    {
        // TODO: check for duplicate Id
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
