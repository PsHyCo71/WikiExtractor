namespace WikiExtractor;

using System.Net.Http.Json;

public class WikipediaService
{
    public async static Task<Wikipedia> GetWikiData(string keyword)
    {
        try
        {
            using HttpClient client = new HttpClient();
            return await client.GetFromJsonAsync<Wikipedia>($"https://it.wikipedia.org/api/rest_v1/page/summary/{Uri.EscapeDataString(keyword)}");
        }
        catch (HttpRequestException)
        {
            throw new Exception($"Page not found: {keyword}");
        }
    }
}