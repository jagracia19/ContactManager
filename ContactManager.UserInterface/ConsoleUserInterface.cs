namespace ContactManager.UserInterface;

public class ConsoleUserInterface : IUserInterface
{
    public void Clear()
    {
        Console.Clear();
    }

    public void Write(string message)
    {
        Console.Write(message);
    }

    public void WriteLine(string? message = null)
    {
        if (message != null)
        {
            Console.WriteLine(message);
        }
        else 
        {
            Console.WriteLine();
        }
    }

    public string? ReadLine()
    {
        return Console.ReadLine();
    }

    public char ReadKey()
    {
        var keyInfo = Console.ReadKey(intercept: true);
        Console.WriteLine();
        return keyInfo.KeyChar;
    }
}
