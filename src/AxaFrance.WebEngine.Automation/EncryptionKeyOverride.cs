using AxaFrance.WebEngine;

namespace AxaFrance.WebEngine.Automation;

/// <summary>
/// Applies a runtime encryption key so CLI/MCP tools can decrypt values produced
/// with the same key by the framework, without baking a key into the tool package.
/// </summary>
public static class EncryptionKeyOverride
{
    public const string EnvironmentVariable = "WEBENGINE_ENCRYPTION_KEY";

    public static void Apply()
    {
        var key = Environment.GetEnvironmentVariable(EnvironmentVariable);
        if (!string.IsNullOrWhiteSpace(key))
            Settings.Instance.SetEncryptionKey(key);
    }
}
