namespace WikiExtractor;

using System.Text.Json.Serialization;

public struct Wikipedia
{
    [JsonPropertyName("title")]
    public string Title { get; set; }
    [JsonPropertyName("extract")]
    public string Extract { get; set; }
}