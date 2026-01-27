using ContactManager.ConsoleApp.Menus;
using ContactManager.Data.Repositories;
//using ContactManager.Db;
using ContactManager.Domain.Model;
using ContactManager.UserInterface;

namespace ContactManager.ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //using (DataContext db = new DataContext())
            //{
            //    db.Database.EnsureCreated();
            //}

            //string repoDirectory = @"C:\VCS_Training\temp";
            //string contactsFilePath = Path.Combine(repoDirectory, "contacts.json");
            //if (Directory.Exists(repoDirectory) == false)
            //{
            //    Directory.CreateDirectory(repoDirectory);
            //}
            //IRepository repository = new FileRepository(contactsFilePath);

            //IRepository repository = new MemoryRepository();
            IRepository repository = new DataRepository();

            IUserInterface userInterface = new ConsoleUserInterface();

            // Debug: Initialize repository with sample data
            //repository.CreateContact(new Contact(1, "John", "Doe", "john.Doe@landscape.com", "555-1234"));
            //repository.CreateContact(new Contact(2, "Jane", "Smith", "Jane.Smith@balay.com", "555-5678"));
            // End Debug

            var contacts = repository.ReadContactAll();
            if (!contacts.Any())
            {
                // create sample contacts
                repository.CreateContact(new Contact(null, "John", "Doe", "john.Doe@landscape.com", "555-1234"));
                repository.CreateContact(new Contact(null, "Jane", "Smith", "Jane.Smith@balay.com", "555-5678"));
                repository.CreateContact(new Contact(null, "Alice", "Johnson", "Alice.Johnson@Jonson&Jonson.com", "555-8765"));
            }


            // Define menus
            Menu? menu = MenuCreator.DefineMenus(repository, userInterface);

            // Main loop
            char option;
            do
            {
                menu.Display();

                option = menu.GetUserInput();
                if (option != Menu.InvalidInput)
                {
                    menu = menu.SelectMenu(option);
                }
            } while (menu is not null);
        }        
    }
}
