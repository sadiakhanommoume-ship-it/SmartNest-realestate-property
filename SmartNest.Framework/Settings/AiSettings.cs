namespace SmartNest.Framework.Settings;

// Used later when we build the AI features (Groq / Gemini / OpenRouter / Ollama)
public class AiSettings
{
    public const string SectionName = "Ai";
    public string Provider { get; set; } = "Groq";
    public string BaseUrl { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;   // keep in User Secrets, never in code
}
