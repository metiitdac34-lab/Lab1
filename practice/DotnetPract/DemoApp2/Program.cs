
public delegate void MessageText(string msg);
public class Program
{

    public static void Messages(string msg)
    {
        Console.WriteLine($"Hello {msg}");
    }

    static void Main(string[] args)
    {
        MessageText addName = Messages;
        addName.Invoke("Mayur");
        addName("Pratik");

    }
}