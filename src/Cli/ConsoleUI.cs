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

    public static string GetUserKeyword()
    {
        string keyword;
        while (true)
        {
            Console.Write($"Enter the keyword for your research: ");
            string? keyword_nullable = Console.ReadLine();
            if(keyword_nullable == null)
            {
                continue;
            }
            keyword = keyword_nullable;
            break;
        }
        return keyword;
    }

    public static string GetUserProvider()
    {
        string provider;
        while (true)
        {
            Console.Write($"Enter the provider of your API key: ");
            string? provider_nullable = Console.ReadLine();
            if(provider_nullable == null)
            {
                continue;
            }
            provider = provider_nullable;
            break;
        }
        return provider;
    }
}