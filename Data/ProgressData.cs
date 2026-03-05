using System.Text.Json.Serialization;

namespace ClaudeCode.Models;

public class ProgressData
{
    [JsonPropertyName("type")]
    public string? Type { get; set; }

    [JsonPropertyName("hookEvent")]
    public string? HookEvent { get; set; }

    [JsonPropertyName("hookName")]
    public string? HookName { get; set; }

    [JsonPropertyName("command")]
    public string? Command { get; set; }
}
