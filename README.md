# MyContactManager

A console-based contact management application built with C# and .NET 8. This project demonstrates clean architecture principles with layered design, featuring a separation of concerns across domain, user interface, and data access layers.

## Project Overview

MyContactManager is a contact management system that allows users to:
- **Add** new contacts with name, email, and phone information
- **View** contact details
- **List** all contacts
- **Update** existing contacts
- **Delete** contacts
- Navigate through an interactive menu system

## Project Structure

The solution is organized into multiple projects following a layered architecture:

### Core Projects

- **ContactManager.Domain** - Contains business entities and domain logic
  - `Model/Contact.cs` - Contact data model with Id, FirstName, LastName, Email, and Phone properties

- **ContactManager.ConsoleApp** - Main console application entry point
  - `Program.cs` - Application bootstrap and main loop
  - `Menus/` - Menu system implementation
    - `Menu.cs` - Base menu class
    - `MenuCreator.cs` - Menu factory
    - `MenuOption.cs` - Menu option definitions
    - `AddContactMenu.cs` - Add contact functionality
    - `ViewContactMenu.cs` - View contact details
    - `ListContactsMenu.cs` - List all contacts
    - `UpdateContactMenu.cs` - Update contact functionality
    - `DeleteContactMenu.cs` - Delete contact functionality

- **ContactManager.UserInterface** - User interface abstraction layer
  - `IUserInterface.cs` - Interface for UI implementations
  - `ConsoleUserInterface.cs` - Console-based UI implementation

- **ContactManager.IOInterface** - Input/Output interface layer (extensible for future implementations)

- **ContactManager.Tests** - Unit tests for the application
  - `ConsoleAppTests.cs` - Test suite for console application functionality
    - Integration tests for menu operations (Add Contact, List Contacts)
    - Uses xUnit testing framework
    - Implements fake/mock objects (`FakeRepository`, `FakeUserInterface`) for isolated testing
    - Tests validate menu navigation, user input handling, and data persistence

  - Note: The tests implemented are end-to-end integration tests focusing on the console application layer.

## Technology Stack

- **.NET Framework**: .NET 8.0
- **Language**: C# 12
- **Architecture**: Layered/N-tier architecture
- **Testing**: xUnit (or appropriate testing framework)

## Getting Started

### Prerequisites

- .NET 8.0 SDK or later
- Visual Studio, Visual Studio Code, or any C# compatible IDE

### Building the Project

```bash
dotnet build
```

### Running the Application

```bash
cd ContactManager.ConsoleApp
dotnet run
```

Or build and run the executable:

```bash
dotnet build --configuration Release
.\ContactManager.ConsoleApp\bin\Release\net8.0\ContactManager.ConsoleApp.exe
```

### Running Tests

```bash
dotnet test
```

## Testing

### Test Project: ContactManager.Tests

The **ContactManager.Tests** project contains integration tests for the console application using the xUnit testing framework.

#### Test Components

- **ConsoleAppTests** - Main test class with the following test cases:
  - `AddContact()` - Validates adding a new contact through the menu system
  - `ListContacts()` - Validates listing all contacts with correct formatting

#### Testing Approach

The test suite uses test doubles (fake objects) to isolate the application logic from external dependencies:

- **FakeRepository** - Mock implementation of `IRepository` that stores contacts in memory for testing
- **FakeUserInterface** - Mock implementation of `IUserInterface` that simulates user input and captures output

This design allows tests to:
- Simulate user interactions without actual console input
- Verify menu behavior and data operations
- Assert on both output messages and data state changes

## Features

### Contact Management
- Create new contacts with full details (first name, last name, email, phone)
- View individual contact information
- Display a list of all contacts
- Update existing contact information (first name, last name, email, phone)
- Remove contacts from the system

### User Interface
- Interactive menu-driven navigation
- Input validation
- Clear menu options and prompts

### Data Storage
- In-memory repository for contact storage
- Repository pattern for data access abstraction

## Architecture

This project demonstrates several software design patterns:

- **Repository Pattern** - Abstraction for data access (MemoryRepository)
- **Factory Pattern** - MenuCreator for creating menu instances
- **Menu Pattern** - Hierarchical menu system for navigation
- **Dependency Injection** - Loose coupling between layers

## Example Usage

The application initializes with sample contacts:
- John Doe - john.Doe@landscape.com - 555-1234
- Jane Smith - Jane.Smith@balay.com - 555-5678

Users can then navigate through the menu system to manage contacts.

## Future Enhancements

Potential improvements and extensions:
- Persistent storage (database, file-based)
- Search and filtering capabilities
- Data validation and error handling improvements
- GUI implementation using Windows Forms or WPF
- API layer for web access

## Project Dependencies

- `ContactManager.Domain` - Required by ConsoleApp
- `ContactManager.UserInterface` - Required by ConsoleApp
- `ContactManager.Data` - Referenced for repository implementation

## Contributing

This project is part of VCS training materials. Follow these guidelines:
- Maintain the layered architecture structure
- Write clean, readable code
- Include XML documentation for public members
- Keep separation of concerns between layers

## License

Educational project - VCS Training

## Contact

For questions or suggestions regarding this project, please refer to your training materials or instructor.
