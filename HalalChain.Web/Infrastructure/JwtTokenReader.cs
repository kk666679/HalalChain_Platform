using System.Text;
using System.Text.Json;

namespace HalalChain.Web.Infrastructure;

public static class JwtTokenReader
{
    public static Guid? ReadUserId(string? token) => ReadClaim(token, "sub") is string sub && Guid.TryParse(sub, out var guid) ? guid : null;

    public static string? ReadEmail(string? token) => ReadClaim(token, "email") as string;

    public static string? ReadDisplayName(string? token)
    {
        var name = ReadClaim(token, "display_name") as string;
        return !string.IsNullOrEmpty(name) ? name : ReadClaim(token, "unique_name") as string;
    }

    public static string[] ReadRoles(string? token)
    {
        var element = ReadElement(token, "role");
        if (element is null) return Array.Empty<string>();
        var value = element.Value;
        if (value.ValueKind == JsonValueKind.Array)
            return value.EnumerateArray().Select(r => r.GetString()).Where(r => !string.IsNullOrEmpty(r)).Cast<string>().ToArray();
        if (value.ValueKind == JsonValueKind.String)
        {
            var single = value.GetString();
            return string.IsNullOrEmpty(single) ? Array.Empty<string>() : new[] { single };
        }
        return Array.Empty<string>();
    }

    private static object? ReadClaim(string? token, string name)
    {
        var element = ReadElement(token, name);
        if (element is null) return null;
        return element.Value.ValueKind == JsonValueKind.String ? element.Value.GetString() : element.Value.ToString();
    }

    private static JsonElement? ReadElement(string? token, string name)
    {
        if (string.IsNullOrWhiteSpace(token)) return null;
        try
        {
            var parts = token.Split('.');
            if (parts.Length < 2) return null;
            var bytes = Base64UrlDecode(parts[1]);
            using var doc = JsonDocument.Parse(bytes);
            if (doc.RootElement.TryGetProperty(name, out var value))
                return value.Clone();
        }
        catch
        {
            return null;
        }
        return null;
    }

    private static byte[] Base64UrlDecode(string input)
    {
        var padded = input.Replace('-', '+').Replace('_', '/');
        switch (padded.Length % 4)
        {
            case 2: padded += "=="; break;
            case 3: padded += "="; break;
        }
        return Convert.FromBase64String(padded);
    }
}
