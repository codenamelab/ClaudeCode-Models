using System.Text.Json;
using System.Text.Json.Serialization;

namespace ClaudeCode.Models;

public class ContentBlock
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("text")]
    public string? Text { get; set; }

    [JsonPropertyName("id")]
    public string? ToolUseId { get; set; }

    [JsonPropertyName("name")]
    public string? ToolName { get; set; }

    [JsonPropertyName("input")]
    public Dictionary<string, object>? ToolInput { get; set; }

    [JsonPropertyName("tool_use_id")]
    public string? TargetToolUseId { get; set; }

    [JsonPropertyName("content")]
    public JsonElement? ToolResultContent { get; set; }
}
