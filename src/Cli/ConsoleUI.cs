namespace WikiExtractor;

public class ConsoleUI
{
    public static string GetUserKey()
    {
        string? key;
        while (true)
        {
            Console.Write($"Insert your Api Key: ");
            key = Console.ReadLine();
            if (key == null)
            {
                continue;
            }
            break;
        }
        return key;
    }
}