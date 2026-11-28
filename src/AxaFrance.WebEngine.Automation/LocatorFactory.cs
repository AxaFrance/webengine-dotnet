using AxaFrance.WebEngine.MobileApp;
using AxaFrance.WebEngine.Web;
using OpenQA.Selenium;

namespace AxaFrance.WebEngine.Automation;

/// <summary>
/// Maps transport-neutral specs onto the existing public core descriptors.
/// Core public APIs are not modified; CLI and MCP share this mapping.
/// </summary>
public static class LocatorFactory
{
    public static WebElementDescription CreateWeb(WebDriver driver, WebLocatorSpec spec)
    {
        var description = new WebElementDescription(driver);
        if (spec.Id is not null) description.Id = spec.Id;
        if (spec.Name is not null) description.Name = spec.Name;
        if (spec.TagName is not null) description.TagName = spec.TagName;
        if (spec.InnerText is not null) description.InnerText = spec.InnerText;
        if (spec.LinkText is not null) description.LinkText = spec.LinkText;
        if (spec.ClassName is not null) description.ClassName = spec.ClassName;
        if (spec.CssSelector is not null) description.CssSelector = spec.CssSelector;
        if (spec.XPath is not null) description.XPath = spec.XPath;
        if (spec.Attributes is not null)
        {
            description.Attributes = spec.Attributes
                .Where(pair => !string.IsNullOrWhiteSpace(pair.Key))
                .Select(pair => new HtmlAttribute(pair.Key, pair.Value))
                .ToList();
        }

        return description;
    }

    public static AppElementDescription CreateMobile(WebDriver driver, MobileLocatorSpec spec)
    {
        var description = new AppElementDescription(driver);
        if (spec.Id is not null) description.Id = spec.Id;
        if (spec.AccessibilityId is not null) description.AccessbilityId = spec.AccessibilityId;
        if (spec.Name is not null) description.Name = spec.Name;
        if (spec.ContentDescription is not null) description.ContentDescription = spec.ContentDescription;
        if (spec.Text is not null) description.Text = spec.Text;
        if (spec.ClassName is not null) description.ClassName = spec.ClassName;
        if (spec.XPath is not null) description.XPath = spec.XPath;
        if (spec.UiAutomator is not null) description.UIAutomatorSelector = spec.UiAutomator;
        if (spec.IosClassChain is not null) description.IosClassChain = spec.IosClassChain;
        if (spec.IosPredicate is not null) description.IosPredicate = spec.IosPredicate;
        if (spec.AndroidDataMatcher is not null) description.AndroidDataMatcher = spec.AndroidDataMatcher;
        if (spec.ImageLocator is not null) description.ImageLocator = spec.ImageLocator;
        return description;
    }
}
