using System.ComponentModel;

namespace AxaFrance.WebEngine.Mcp.Tools.Selenium.Models;

/// <summary>
/// An HTML attribute that must match, for example data-testid or aria-label.
/// Multiple attributes are combined with AND.
/// </summary>
public sealed class ElementAttribute
{
    [Description("HTML attribute name (for example data-testid)")]
    public string Name { get; set; } = string.Empty;

    [Description("Expected attribute value")]
    public string Value { get; set; } = string.Empty;
}
