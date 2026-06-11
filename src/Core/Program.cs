namespace WikiExtractor;

public class Program
{
    public static async Task Main()
    {
        string keyword = ConsoleUI.GetUserKeyword();
        string provider = ConsoleUI.GetUserProvider();
        string apiKey = ConfigService.GetAPIKey(provider);

        string? wikiData = await WikipediaService.GetWikiData(keyword);
        string AIResponse = await AIService.AICall(wikiData!, apiKey);
        Directory.CreateDirectory("Results");
        var content = $"Keyword: {keyword}\nDate: {DateTime.Now}\n\n{AIResponse}";
        await File.WriteAllTextAsync($"Results/{keyword}.txt", content);
    }
}