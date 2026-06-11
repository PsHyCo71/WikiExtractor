namespace WikiExtractor;

using System.Text.Json.Serialization;

public struct AI
{
    [JsonPropertyName("candidates")]
    public List<Candidate> Candidates { get; set; }

    public static implicit operator string(AI v)
    {
        throw new NotImplementedException();
    }
}

public struct Candidate
{
    [JsonPropertyName("content")]
    public Content Content { get; set; }
}

public struct Content
{
    [JsonPropertyName("parts")]
    public List<Part> Parts { get; set; }
}

public struct Part
{
    [JsonPropertyName("text")]
    public string Text { get; set; }
}