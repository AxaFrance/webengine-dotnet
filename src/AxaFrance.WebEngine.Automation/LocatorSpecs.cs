namespace AxaFrance.WebEngine.Automation;

/// <summary>Transport-neutral web locator description.</summary>
public sealed record WebLocatorSpec(
    string? Id = null,
    string? Name = null,
    string? TagName = null,
    string? InnerText = null,
    string? LinkText = null,
    string? ClassName = null,
    IReadOnlyList<KeyValuePair<string, string>>? Attributes = null,
    string? CssSelector = null,
    string? XPath = null,
    int Index = 0);

/// <summary>Transport-neutral mobile locator description.</summary>
public sealed record MobileLocatorSpec(
    string? Id = null,
    string? AccessibilityId = null,
    string? Name = null,
    string? ContentDescription = null,
    string? Text = null,
    string? ClassName = null,
    string? XPath = null,
    string? UiAutomator = null,
    string? IosClassChain = null,
    string? IosPredicate = null,
    string? AndroidDataMatcher = null,
    string? ImageLocator = null,
    int Index = 0);
