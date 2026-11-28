using System.Text.Json;
using OpenQA.Selenium.Appium;

namespace AxaFrance.WebEngine.Cli;

/// <summary>
/// Applies optional cloud-provider capabilities. Secrets are read only from
/// environment variables — never from CLI arguments or logs.
/// </summary>
internal static class CloudCapabilities
{
    public static string? ResolveProvider(string? serverUrl, string? explicitProvider)
    {
        if (!string.IsNullOrWhiteSpace(explicitProvider))
            return explicitProvider.Trim().ToLowerInvariant();

        if (string.IsNullOrWhiteSpace(serverUrl))
            return null;

        var host = serverUrl.ToLowerInvariant();
        if (host.Contains("browserstack")) return "browserstack";
        if (host.Contains("perfecto")) return "perfecto";
        return null;
    }

    public static void Apply(
        AppiumOptions options,
        string? serverUrl,
        string? provider,
        string? capabilitiesJson)
    {
        var capabilities = Parse(capabilitiesJson);
        var resolved = ResolveProvider(serverUrl, provider);

        if (resolved == "browserstack")
        {
            var user = ReadEnvironment("BROWSERSTACK_USERNAME", "WEBENGINE_CLOUD_USERNAME");
            var key = ReadEnvironment("BROWSERSTACK_ACCESS_KEY", "WEBENGINE_CLOUD_ACCESS_KEY");
            if (string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(key))
                throw new WebAutomationException(
                    "cloud_credentials_missing",
                    "Set BROWSERSTACK_USERNAME and BROWSERSTACK_ACCESS_KEY environment variables " +
                    "(or WEBENGINE_CLOUD_USERNAME / WEBENGINE_CLOUD_ACCESS_KEY).");

            var vendor = GetOrAddObject(capabilities, "bstack:options");
            vendor["userName"] = user;
            vendor["accessKey"] = key;
        }
        else if (resolved == "perfecto")
        {
            var token = ReadEnvironment("PERFECTO_TOKEN", "WEBENGINE_CLOUD_TOKEN");
            if (string.IsNullOrWhiteSpace(token))
                throw new WebAutomationException(
                    "cloud_credentials_missing",
                    "Set PERFECTO_TOKEN environment variable (or WEBENGINE_CLOUD_TOKEN).");

            var vendor = GetOrAddObject(capabilities, "perfecto:options");
            vendor["securityToken"] = token;
        }

        foreach (var capability in capabilities)
        {
            if (capability.Key.StartsWith("appium:", StringComparison.OrdinalIgnoreCase))
                options.AddAdditionalAppiumOption(capability.Key["appium:".Length..], capability.Value);
            else
                options.AddAdditionalOption(capability.Key, capability.Value);
        }
    }

    private static Dictionary<string, object?> GetOrAddObject(
        Dictionary<string, object?> capabilities,
        string name)
    {
        if (capabilities.TryGetValue(name, out var existing) && existing is Dictionary<string, object?> dictionary)
            return dictionary;

        var created = new Dictionary<string, object?>();
        capabilities[name] = created;
        return created;
    }

    private static string? ReadEnvironment(params string[] names)
    {
        foreach (var name in names)
        {
            var value = Environment.GetEnvironmentVariable(name);
            if (!string.IsNullOrWhiteSpace(value))
                return value;
        }

        return null;
    }

    private static Dictionary<string, object?> Parse(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return new Dictionary<string, object?>();

        using var document = JsonDocument.Parse(json);
        if (document.RootElement.ValueKind != JsonValueKind.Object)
            throw new WebAutomationException("capability_invalid", "Capabilities JSON must be an object.");

        return ConvertObject(document.RootElement);
    }

    private static Dictionary<string, object?> ConvertObject(JsonElement element)
    {
        var result = new Dictionary<string, object?>();
        foreach (var property in element.EnumerateObject())
            result[property.Name] = ConvertValue(property.Value);
        return result;
    }

    private static object? ConvertValue(JsonElement element) => element.ValueKind switch
    {
        JsonValueKind.String => element.GetString(),
        JsonValueKind.True => true,
        JsonValueKind.False => false,
        JsonValueKind.Null => null,
        JsonValueKind.Number => element.TryGetInt64(out var integer) ? integer : element.GetDouble(),
        JsonValueKind.Object => ConvertObject(element),
        JsonValueKind.Array => element.EnumerateArray().Select(ConvertValue).ToList(),
        _ => element.GetRawText()
    };
}
