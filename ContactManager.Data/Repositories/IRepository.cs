
using ContactManager.Domain.Model;

namespace ContactManager.Data.Repositories;

public interface IRepository
{
    public void CreateContact(Contact contact);
    public void UpdateContact(Contact contact);
    public IEnumerable<Contact> ReadContactAll();
    public void DeleteContact(int contactId);
}
