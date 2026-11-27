namespace AxaFrance.WebEngine.Mcp.Extensions;

/// <summary>
/// Prevents typed values from reaching logs, action logs and error messages.
/// Keeps only the length so agents can still reason about what was entered.
/// </summary>
public static class SecretRedactor
{
    public static string Redact(string? value)
        => string.IsNullOrEmpty(value) ? string.Empty : $"<redacted:{value.Length} chars>";

    public static string Redact(string? value, string? fieldName)
    {
        if (string.IsNullOrEmpty(value))
            return string.Empty;

        return IsSensitive(fieldName) ? "<redacted>" : Redact(value);
    }

    private static bool IsSensitive(string? fieldName)
    {
        if (string.IsNullOrWhiteSpace(fieldName))
            return false;

        return fieldName.Contains("password", StringComparison.OrdinalIgnoreCase)
            || fieldName.Contains("secret", StringComparison.OrdinalIgnoreCase)
            || fieldName.Contains("token", StringComparison.OrdinalIgnoreCase)
            || fieldName.Contains("credential", StringComparison.OrdinalIgnoreCase);
    }
}
