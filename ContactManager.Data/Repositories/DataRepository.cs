using ContactManager.Db;
using ContactManager.Domain.Model;

namespace ContactManager.Data.Repositories;

public class DataRepository : IRepository
{
    public void CreateContact(Contact contact)
    {
        using DataContext context = new DataContext();

        EntityContact entityContact = new EntityContact
        {
            Id = contact.Id,
            FirstName = contact.FirstName,
            LastName = contact.LastName,
            Phone = contact.Phone,
            Email = contact.Email
        };

        context.Contacts.Add(entityContact);
        context.SaveChanges();

        if (!contact.Id.HasValue)
        {
            contact.Id = entityContact.Id;
        }
    }

    public void DeleteContact(int contactId)
    {
        using DataContext context = new DataContext();
        EntityContact? entityContact = context.Contacts.FirstOrDefault(c => c.Id == contactId);
        if (entityContact != null)
        {
            context.Contacts.Remove(entityContact);
            context.SaveChanges();
        }
    }

    public int GetNextContactId()
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Contact> ReadContactAll()
    {        
        using DataContext context = new DataContext();
                
        List<EntityContact> entityContacts = context.Contacts.ToList();

        List<Contact> contacts = new List<Contact>();
        foreach (var entityContact in entityContacts)
        {
            Contact contact = new Contact(entityContact.Id, entityContact.FirstName, entityContact.LastName, entityContact.Phone, entityContact.Email);
            contacts.Add(contact);
        }
            
        return contacts;
    }

    public void UpdateContact(Contact contact)
    {
        using DataContext context = new DataContext();

        EntityContact? entityContact = context.Contacts.FirstOrDefault(c => c.Id == contact.Id);
        if (entityContact != null)
        {
            entityContact.FirstName = contact.FirstName;
            entityContact.LastName = contact.LastName;
            entityContact.Phone = contact.Phone;
            entityContact.Email = contact.Email;
            context.SaveChanges();
        }
    }
}
