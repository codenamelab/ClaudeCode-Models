using System.Text.Json;
using System.Text.Json.Serialization;
using ClaudeCode.Models;

namespace ClaudeCode.Data;

public class MessageContentConverter : JsonConverter<List<ContentBlock>>
{
    public override List<ContentBlock> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        // If the content is just a plain string, wrap it in a normalized ContentBlock
        if (reader.TokenType == JsonTokenType.String)
        {
            return new List<ContentBlock>
            {
                new ContentBlock { Type = "text", Text = reader.GetString() }
            };
        }

        // If it's an array, deserialize it as a list of ContentBlocks normally
        if (reader.TokenType == JsonTokenType.StartArray)
        {
            // Create a copy of options without this converter to avoid infinite recursion
            var newOptions = new JsonSerializerOptions(options);
            newOptions.Converters.Remove(this);
            
            return JsonSerializer.Deserialize<List<ContentBlock>>(ref reader, newOptions) ?? new();
        }

        return new List<ContentBlock>();
    }

    public override void Write(Utf8JsonWriter writer, List<ContentBlock> value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(writer, value, options);
    }
}