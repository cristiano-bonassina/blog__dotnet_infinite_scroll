using System.Text.Json.Serialization;

namespace blog__dotnet_infinite_scroll;

[JsonConverter(typeof(CursorJsonConverter))]
public readonly record struct Cursor(Guid Value)
{
    public static implicit operator Guid(Cursor cursor) => cursor.Value;

    public static bool TryParse(string? s, out Cursor result)
    {
        result = default;
        if (string.IsNullOrWhiteSpace(s))
        {
            return false;
        }

        try
        {
            var guid = CursorCodec.Decode(s);
            result = new Cursor(guid);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public override string ToString() => CursorCodec.Encode(Value);
}