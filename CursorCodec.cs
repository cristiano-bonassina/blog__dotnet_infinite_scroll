namespace blog__dotnet_infinite_scroll;

public static class CursorCodec
{
    public static string Encode(Guid value)
    {
        var bytes = value.ToByteArray();
        // Standard Base64: Use '+' and '/' and '=' padding
        // URL-safe Base64: Use '-' and '_' and no padding
        return Convert.ToBase64String(bytes)
            .Replace("+", "-")
            .Replace("/", "_")
            .TrimEnd('=');
    }

    public static Guid Decode(string value)
    {
        // Restore padding (Guid is 16 bytes -> 24 chars Base64, sometimes 22 without padding)
        // 16 bytes * 8 bits = 128 bits. 128 / 6 = 21.333 -> 22 chars + 2 padding chars = 24.

        // Restore standard Base64 characters
        var incoming = value.Replace("-", "+").Replace("_", "/");

        // Add padding if missing
        switch (incoming.Length % 4)
        {
            case 2: incoming += "=="; break;
            case 3: incoming += "="; break;
        }

        var bytes = Convert.FromBase64String(incoming);
        return new Guid(bytes);
    }
}