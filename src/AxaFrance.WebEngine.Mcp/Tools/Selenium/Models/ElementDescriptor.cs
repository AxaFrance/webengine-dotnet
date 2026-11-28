using System.ComponentModel;

namespace AxaFrance.WebEngine.Mcp.Tools.Selenium.Models;

/// <summary>
/// Describes a web element using one or more identifying attributes.
/// All supplied properties are combined with AND — they are NOT tried in order.
/// Prefer semantic attributes (Id, Name, stable test attributes, AriaLabel,
/// TagName + InnerText) over CssSelector and XPath.
/// </summary>
public sealed class ElementDescriptor
{
    [Description("HTML id attribute (without the # prefix)")]
    public string? Id { get; set; }

    [Description("HTML name attribute value")]
    public string? Name { get; set; }

    [Description("HTML tag name, e.g. button, input, a, div")]
    public string? TagName { get; set; }

    [Description("Exact visible text content of the element")]
    public string? InnerText { get; set; }

    [Description("Text of a hyperlink (<a> element)")]
    public string? LinkText { get; set; }

    [Description("composite CSS class name, like in html")]
    public string? ClassName { get; set; }

    [Description("HTML attributes that must all match (AND). Use for data-testid, data-test, aria-label, etc.")]
    public List<ElementAttribute>? Attributes { get; set; }

    [Description("ARIA label (aria-label attribute) for accessibility-based identification")]
    public string? AriaLabel { get; set; }

    [Description("CSS selector - use only when semantic attributes above are insufficient")]
    public string? CssSelector { get; set; }

    [Description("XPath expression - use only when semantic attributes above are insufficient")]
    public string? XPath { get; set; }

    [Description("""
        Snapshot ref number emitted by GetAccessibilitySnapshot. Pass the NUMBER ONLY:
        snapshot ref=3 -> Ref: "3" (the tool builds [data-mcp-ref='3']).
        Refs are ephemeral and valid only for the DOM state at snapshot time. After any
        action that mutates the page, call GetAccessibilitySnapshot again. Never put a ref
        in generated code or PageModels; use a stable descriptor there.
        """)]
    public string? Ref { get; set; }

    [Description("0-based index when multiple elements match all other criteria (default: 0)")]
    public int Index { get; set; }
}
