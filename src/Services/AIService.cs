namespace WikiExtractor;

using System.Text;
using System.Text.Json;

public class AIService
{
    public static async Task<string> AICall(string wikiData, string key)
    {
        using HttpClient client = new HttpClient();

        string prompt = wikiData + "Summarize the text and find the key points.";
        var body = new
        {
            contents = new[]
            {
                new { parts = new[] { new { text = prompt } } }
            }
        };
        string json = JsonSerializer.Serialize(body);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await client.PostAsync($"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.0-flash:generateContent?key={key}", content);

        try
        {
            string responseStr = await response.Content.ReadAsStringAsync();
            var aiResponse = JsonSerializer.Deserialize<AI>(responseStr);
            return aiResponse.Candidates[0].Content.Parts[0].Text;

        }
        catch (HttpRequestException)
        {
            throw new Exception("Network error.");
        }
        catch (JsonException)
        {
            throw new Exception("Failed to parse response.");
        }
    }
}