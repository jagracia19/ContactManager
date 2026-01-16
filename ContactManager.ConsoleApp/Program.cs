using ContactManager.ConsoleApp.Menus;
using ContactManager.Data.Repositories;
using ContactManager.Domain.Model;
using ContactManager.UserInterface;

namespace ContactManager.ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IRepository repository = new MemoryRepository();
            IUserInterface userInterface = new ConsoleUserInterface();

            // Debug: Initialize repository with sample data
            repository.CreateContact(new Contact(1, "John", "Doe", "john.Doe@landscape.com", "555-1234"));
            repository.CreateContact(new Contact(2, "Jane", "Smith", "Jane.Smith@balay.com", "555-5678"));
            // End Debug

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
