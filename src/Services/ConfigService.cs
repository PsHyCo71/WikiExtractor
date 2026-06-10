namespace WikiExtractor;

using System.Text.Json;

public class ConfigService
{
    public static string GetAPIKey(string provider)
    {
        ApiKeys apiKeys;

        if (File.Exists("appsettings.json"))
        {
            string json = File.ReadAllText("appsettings.json");
            apiKeys = JsonSerializer.Deserialize<ApiKeys>(json);
        }
        else
        {
            apiKeys = new ApiKeys();
            string json = JsonSerializer.Serialize(apiKeys);
            File.WriteAllText("appsettings.json", json);
        }

        if (apiKeys.Keys == null)
            apiKeys.Keys = new Dictionary<string, string>();
        
        bool found = apiKeys.Keys.TryGetValue(provider, out string? key);
        if (key == null)
        {
            string userKey = ConsoleUI.GetUserKey();
            apiKeys.Keys.Add(provider, userKey);
            string json = JsonSerializer.Serialize(apiKeys);
            File.WriteAllText("appsettings.json", json);
            return GetAPIKey(provider);
        }
        else
        {
            return key;
        }
    }
}