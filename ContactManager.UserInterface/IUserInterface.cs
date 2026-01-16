namespace ContactManager.UserInterface;

public interface IUserInterface
{
    void Clear();
    void Write(string message);
    void WriteLine(string? message = null);
    string? ReadLine();
    char ReadKey();
}
