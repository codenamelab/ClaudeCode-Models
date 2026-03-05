using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ClaudeCode.Models;

public class AgentEvent
{
    [Key]
    [JsonPropertyName("uuid")]
    public Guid Uuid { get; set; }

    [JsonPropertyName("parentUuid")]
    public Guid? ParentUuid { get; set; }

    public AgentEvent? ParentEvent { get; set; }

    [JsonPropertyName("isSidechain")]
    public bool IsSidechain { get; set; }

    [JsonPropertyName("userType")]
    public string? UserType { get; set; }

    [JsonPropertyName("cwd")]
    public string? Cwd { get; set; }

    [JsonPropertyName("sessionId")]
    public Guid SessionId { get; set; }

    [JsonPropertyName("version")]
    public string? Version { get; set; }

    [JsonPropertyName("gitBranch")]
    public string? GitBranch { get; set; }

    [JsonPropertyName("agentId")]
    public string? AgentId { get; set; }

    [JsonPropertyName("slug")]
    public string? Slug { get; set; }

    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("timestamp")]
    public DateTime Timestamp { get; set; }

    [JsonPropertyName("requestId")]
    public string? RequestId { get; set; }

    [JsonPropertyName("sourceToolAssistantUUID")]
    public Guid? SourceToolAssistantUUID { get; set; }

    [JsonPropertyName("message")]
    public AgentMessage? Message { get; set; }

    [JsonPropertyName("data")]
    public ProgressData? Data { get; set; }
}
