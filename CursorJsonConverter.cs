using System.Text.Json;
using System.Text.Json.Serialization;

namespace blog__dotnet_infinite_scroll;

public class CursorJsonConverter : JsonConverter<Cursor>
{
    public override Cursor Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var s = reader.GetString();
        return Cursor.TryParse(s, out var cursor) ? cursor : default;
    }

    public override void Write(Utf8JsonWriter writer, Cursor value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString());
    }
}