namespace WikiExtractor;

using System.Text.Json;

public class WikipediaService
{
    public async static Task<string?> GetWikiData(string keyword)
    {
        try
        {
            using HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Add("User-Agent", "WikiExtractor/1.0");
            string responseStr = await client.GetStringAsync($"https://en.wikipedia.org/api/rest_v1/page/summary/{Uri.EscapeDataString(keyword)}");
            var wikiData = JsonSerializer.Deserialize<Wikipedia>(responseStr);
            return wikiData.Extract;
        }
        catch (HttpRequestException)
        {
            throw new Exception($"Page not found: {keyword}");
        }
    }
}