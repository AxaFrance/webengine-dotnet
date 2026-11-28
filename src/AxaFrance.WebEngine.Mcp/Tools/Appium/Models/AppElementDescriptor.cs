using System.ComponentModel;

namespace AxaFrance.WebEngine.Mcp.Tools.Appium.Models;

/// <summary>
/// Identifies a mobile UI element using one or more locator properties.
/// All supplied standard properties are combined with AND — they are NOT tried in order.
/// Native selectors (IosClassChain, IosPredicate, UIAutomatorSelector,
/// AndroidDataMatcher, ImageLocator) are EXCLUSIVE: set only one, and it ignores every
/// other property.
/// Preference order: AccessibilityId > Id > ContentDescription/Name > native selector >
/// Text + ClassName > ClassName > XPath (last resort).
/// </summary>
public sealed class AppElementDescriptor
{
    [Description("Element resource-id on Android or the main ID attribute on iOS")]
    public string? Id { get; set; }

    [Description("Accessibility ID: content-desc on Android, accessibilityLabel on iOS. Preferred cross-platform locator.")]
    public string? AccessibilityId { get; set; }

    [Description("Element name attribute. Ignored when ContentDescription is also set.")]
    public string? Name { get; set; }

    [Description("Class name, e.g. android.widget.Button or XCUIElementTypeButton")]
    public string? ClassName { get; set; }

    [Description("Exact visible text content of the element")]
    public string? Text { get; set; }

    [Description("XPath expression - use only when no other locator is available")]
    public string? XPath { get; set; }

    [Description("Content-desc attribute - Android only. Prefer AccessibilityId for cross-platform use. Takes precedence over Name.")]
    public string? ContentDescription { get; set; }

    [Description("iOS Class Chain selector - iOS only, faster than XPath. Exclusive: ignores all other properties. Example: **/XCUIElementTypeButton[`label == 'Login'`]")]
    public string? IosClassChain { get; set; }

    [Description("UIAutomator2 selector string - Android only. Exclusive: ignores all other properties. Example: new UiSelector().text(\"Login\")")]
    public string? UIAutomatorSelector { get; set; }

    [Description("iOS NSPredicate string - iOS only, more expressive than IosClassChain. Exclusive: ignores all other properties. Example: label == 'Login' AND type == 'XCUIElementTypeButton'")]
    public string? IosPredicate { get; set; }

    [Description("Android DataMatcher (Espresso) selector string - Android only. Exclusive: ignores all other properties.")]
    public string? AndroidDataMatcher { get; set; }

    [Description("Base64 image locator for the Appium image plugin. Exclusive: ignores all other properties.")]
    public string? ImageLocator { get; set; }

    [Description("0-based index when multiple elements match all other criteria (default: 0)")]
    public int Index { get; set; }
}
