using AxaFrance.WebEngine.MobileApp;
using AxaFrance.WebEngine.Web;
using OpenQA.Selenium;

namespace AxaFrance.WebEngine.Automation;

/// <summary>
/// Wraps a core ElementDescription so MCP/CLI adapters use the same locator
/// resolution and secured actions as generated WebEngine page objects.
/// </summary>
public sealed class AutomationElement
{
    private readonly ElementDescription _description;
    private readonly int _index;

    public AutomationElement(ElementDescription description, int index = 0)
    {
        _description = description;
        _index = index;
    }

    public IWebElement Resolve()
    {
        var matches = _description.FindElements();
        if (_index >= matches.Count)
            throw new NoSuchElementException(
                $"No element matched the locator at index {_index} ({matches.Count} match(es)).");
        return matches.ElementAt(_index);
    }

    public void Click() => _description.Click();

    public void SendKeys(string text) => _description.SendKeys(text);

    public void Clear() => _description.Clear();

    public string GetAttribute(string name)
    {
        try { return _description.GetAttribute(name) ?? string.Empty; }
        catch { return string.Empty; }
    }

    public string SafeTag()
    {
        var fromCore = GetAttribute("class");
        if (!string.IsNullOrWhiteSpace(fromCore))
            return fromCore;

        try { return Resolve().TagName ?? "element"; }
        catch { return "element"; }
    }

    public string SafeText()
    {
        var fromCore = GetAttribute("text");
        if (!string.IsNullOrEmpty(fromCore))
            return fromCore;

        try { return Resolve().Text ?? string.Empty; }
        catch { return string.Empty; }
    }

    public void Check()
    {
        if (_description is not WebElementDescription web)
            throw new InvalidOperationException("Check requires a web element description.");
        web.Check();
    }

    public void Uncheck()
    {
        if (_description is not WebElementDescription web)
            throw new InvalidOperationException("Uncheck requires a web element description.");
        web.Uncheck();
    }

    public void SwipeScreen(string direction)
    {
        if (_description is not AppElementDescription mobile)
            throw new InvalidOperationException("Swipe requires a mobile element description.");
        mobile.SwipeScreen(direction);
    }

    public void LongPress(int durationMs)
    {
        if (_description is not AppElementDescription mobile)
            throw new InvalidOperationException("LongPress requires a mobile element description.");
        mobile.LongPress(durationMs);
    }

    public void DragAndDropTo(AutomationElement target)
    {
        if (_description is not AppElementDescription source
            || target._description is not AppElementDescription destination)
            throw new InvalidOperationException("DragAndDrop requires mobile element descriptions.");
        source.DragAndDropTo(destination);
    }

    public void ScrollIntoView(string direction)
    {
        if (_description is not AppElementDescription mobile)
            throw new InvalidOperationException("ScrollIntoView requires a mobile element description.");
        mobile.ScrollIntoView(
            direction.Trim().Equals("Up", StringComparison.OrdinalIgnoreCase)
                ? ScrollDirection.Up
                : ScrollDirection.Down);
    }

    public bool IsLocked()
        => _description is AppElementDescription mobile && mobile.IsLocked();

    public void Lock()
    {
        if (_description is not AppElementDescription mobile)
            throw new InvalidOperationException("Lock requires a mobile element description.");
        mobile.Lock();
    }

    public void Unlock()
    {
        if (_description is not AppElementDescription mobile)
            throw new InvalidOperationException("Unlock requires a mobile element description.");
        mobile.Unlock();
    }

    public void UnlockSecure(string encryptedPin)
    {
        if (_description is not AppElementDescription mobile)
            throw new InvalidOperationException("UnlockSecure requires a mobile element description.");
        EncryptionKeyOverride.Apply();
        mobile.UnlockSecure(encryptedPin);
    }

    public string GetOrientation()
        => _description is AppElementDescription mobile
            ? mobile.GetOrientation()
            : string.Empty;

    public void SetOrientation(string orientation)
    {
        if (_description is not AppElementDescription mobile)
            throw new InvalidOperationException("SetOrientation requires a mobile element description.");
        mobile.SetOrientation(orientation);
    }
}
