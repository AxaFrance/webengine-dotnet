using System.Collections.Concurrent;
using AxaFrance.WebEngine.Automation;
using AxaFrance.WebEngine.MobileApp;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;
using OpenQA.Selenium.Appium.iOS;
using OpenQA.Selenium.Support.UI;

namespace AxaFrance.WebEngine.Cli;

/// <summary>
/// Owns Appium driver sessions for the CLI daemon. Uses the same
/// AppElementDescription locator model as the generated C# page objects.
/// </summary>
internal sealed class MobileAutomationService : IDisposable
{
    private const string DefaultAppiumUrl = "http://localhost:4723";

    private sealed class SessionEntry(AppiumDriver driver, string platform, string deviceName, string? app)
    {
        public AppiumDriver Driver { get; } = driver;
        public string Platform { get; } = platform;
        public string DeviceName { get; } = deviceName;
        public string? App { get; } = app;
        public DateTimeOffset CreatedAtUtc { get; } = DateTimeOffset.UtcNow;
    }

    private readonly ConcurrentDictionary<string, SessionEntry> _sessions = new();

    public object OpenSession(MobileSessionOpenArguments arguments)
    {
        var platform = arguments.Platform.Trim();
        if (!platform.Equals("Android", StringComparison.OrdinalIgnoreCase)
            && !platform.Equals("iOS", StringComparison.OrdinalIgnoreCase))
        {
            throw new WebAutomationException(
                "capability_invalid",
                "Platform must be Android or iOS.");
        }

        var serverUrl = string.IsNullOrWhiteSpace(arguments.ServerUrl)
            ? DefaultAppiumUrl
            : arguments.ServerUrl;

        var options = new AppiumOptions
        {
            PlatformName = platform,
            DeviceName = arguments.DeviceName,
            AutomationName = platform.Equals("Android", StringComparison.OrdinalIgnoreCase)
                ? "UiAutomator2"
                : "XCUITest"
        };
        options.AddAdditionalAppiumOption("newCommandTimeout", 600);

        if (!string.IsNullOrWhiteSpace(arguments.App))
            options.App = arguments.App;
        if (!string.IsNullOrWhiteSpace(arguments.OsVersion))
            options.PlatformVersion = arguments.OsVersion;
        if (!string.IsNullOrWhiteSpace(arguments.Udid))
            options.AddAdditionalAppiumOption("udid", arguments.Udid);
        if (!string.IsNullOrWhiteSpace(arguments.AppPackage))
            options.AddAdditionalAppiumOption("appPackage", arguments.AppPackage);
        if (!string.IsNullOrWhiteSpace(arguments.AppActivity))
            options.AddAdditionalAppiumOption("appActivity", arguments.AppActivity);
        if (!string.IsNullOrWhiteSpace(arguments.BundleId))
            options.AddAdditionalAppiumOption("bundleId", arguments.BundleId);
        if (!string.IsNullOrWhiteSpace(arguments.Locale))
            options.AddAdditionalAppiumOption("locale", arguments.Locale);
        if (!string.IsNullOrWhiteSpace(arguments.Language))
            options.AddAdditionalAppiumOption("language", arguments.Language);

        options.AddAdditionalAppiumOption("noReset", arguments.NoReset);
        options.AddAdditionalAppiumOption("fullReset", arguments.FullReset);
        if (arguments.AutoGrantPermissions)
            options.AddAdditionalAppiumOption("autoGrantPermissions", true);

        CloudCapabilities.Apply(
            options,
            arguments.ServerUrl,
            arguments.CloudProvider,
            arguments.CapabilitiesJson);

        var timeout = TimeSpan.FromSeconds(180);
        AppiumDriver driver;
        try
        {
            driver = platform.Equals("Android", StringComparison.OrdinalIgnoreCase)
                ? new AndroidDriver(new Uri(serverUrl), options, timeout)
                : new IOSDriver(new Uri(serverUrl), options, timeout);
        }
        catch (Exception ex)
        {
            throw new WebAutomationException("session_start_failed", DescribeDriverFailure(ex));
        }

        var sessionId = Guid.NewGuid().ToString("N")[..12];
        _sessions[sessionId] = new SessionEntry(driver, platform, arguments.DeviceName, arguments.App);
        return new
        {
            sessionId,
            platform,
            deviceName = arguments.DeviceName,
            appiumSessionId = driver.SessionId?.ToString(),
            createdAtUtc = DateTimeOffset.UtcNow
        };
    }

    public IReadOnlyList<object> ListSessions()
        => _sessions.Select(pair => (object)new
        {
            sessionId = pair.Key,
            platform = pair.Value.Platform,
            deviceName = pair.Value.DeviceName,
            app = pair.Value.App,
            createdAtUtc = pair.Value.CreatedAtUtc
        }).ToList();

    public bool CloseSession(string sessionId)
    {
        if (!_sessions.TryRemove(sessionId, out var entry))
            return false;

        try
        {
            entry.Driver.Quit();
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"WebEngine failed to quit mobile session {sessionId}: {ex.Message}");
        }
        finally
        {
            entry.Driver.Dispose();
        }

        return true;
    }

    public object Inspect(string sessionId)
    {
        var driver = GetDriver(sessionId);
        var source = driver.PageSource;
        const int maxChars = 50000;
        return new
        {
            sessionId,
            platform = _sessions[sessionId].Platform,
            deviceName = _sessions[sessionId].DeviceName,
            pageSource = source.Length > maxChars ? source[..maxChars] : source,
            truncated = source.Length > maxChars,
            characters = source.Length
        };
    }

    public string GetPageSource(string sessionId)
        => GetDriver(sessionId).PageSource;

    private static MobileLocatorSpec ToSpec(MobileLocatorArguments? locator)
        => new(
            Id: locator?.Id,
            AccessibilityId: locator?.AccessibilityId,
            Name: locator?.Name,
            ContentDescription: locator?.ContentDescription,
            Text: locator?.Text,
            ClassName: locator?.ClassName,
            XPath: locator?.XPath,
            UiAutomator: locator?.UiAutomator,
            IosClassChain: locator?.IosClassChain,
            IosPredicate: locator?.IosPredicate,
            AndroidDataMatcher: locator?.AndroidDataMatcher,
            ImageLocator: locator?.ImageLocator,
            Index: locator?.Index ?? 0);

    private AutomationElement CreateAutomationElement(string sessionId, MobileLocatorArguments? locator)
    {
        var driver = GetDriver(sessionId);
        return new AutomationElement(
            LocatorFactory.CreateMobile(driver, ToSpec(locator)),
            locator?.Index ?? 0);
    }

    private AutomationElement CreateScreenAutomation(string sessionId)
        => new(LocatorFactory.CreateMobile(GetDriver(sessionId), new MobileLocatorSpec()), 0);

    public object Tap(MobileElementActionArguments arguments)
    {
        var element = CreateAutomationElement(arguments.SessionId, arguments.Locator);
        var tag = element.SafeTag();
        element.Click();
        return new { tapped = true, elementTag = tag };
    }

    public object Type(MobileTypeArguments arguments)
    {
        var element = CreateAutomationElement(arguments.SessionId, arguments.Locator);
        var text = arguments.Text ?? string.Empty;
        if (arguments.ClearFirst)
            element.Clear();
        element.SendKeys(text);
        return new { typed = true, length = text.Length, elementTag = element.SafeTag() };
    }

    public object Clear(MobileElementActionArguments arguments)
    {
        var element = CreateAutomationElement(arguments.SessionId, arguments.Locator);
        element.Clear();
        return new { cleared = true, elementTag = element.SafeTag() };
    }

    public object LongPress(MobileLongPressArguments arguments)
    {
        var automation = CreateAutomationElement(arguments.SessionId, arguments.Locator);
        var element = automation.Resolve();
        var point = element.Location;
        var seconds = Math.Max(1, (int)Math.Round(arguments.DurationMs / 1000.0));
        automation.LongPress(seconds);
        return new { longPressed = true, durationMs = arguments.DurationMs, x = point.X, y = point.Y, elementTag = Describe(element) };
    }

    public object Back(string sessionId)
    {
        var driver = GetDriver(sessionId);
        driver.Navigate().Back();
        return new { back = true };
    }

    public object HideKeyboard(string sessionId)
    {
        var driver = GetDriver(sessionId);
        if (driver is AndroidDriver androidDriver)
        {
            try
            {
                androidDriver.HideKeyboard();
            }
            catch (WebDriverException)
            {
                // The keyboard was already hidden or the device does not support it.
            }
        }

        return new { hidden = true };
    }

    public object Swipe(MobileSwipeArguments arguments)
    {
        var direction = arguments.Direction.Trim();
        if (!new[] { "Up", "Down", "Left", "Right" }.Contains(direction, StringComparer.OrdinalIgnoreCase))
            throw new WebAutomationException("capability_invalid", "Direction must be Up, Down, Left, or Right.");

        CreateScreenAutomation(arguments.SessionId).SwipeScreen(direction);
        return new { swiped = direction };
    }

    public object Wait(MobileWaitArguments arguments)
    {
        var driver = GetDriver(arguments.SessionId);
        var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(arguments.TimeoutSeconds));
        try
        {
            wait.Until(_ => Resolve(driver, arguments.Locator) is not null);
            return new { found = true };
        }
        catch (WebDriverTimeoutException)
        {
            return new { found = false };
        }
    }

    public object GetText(MobileElementActionArguments arguments)
    {
        var element = CreateAutomationElement(arguments.SessionId, arguments.Locator);
        return new { text = element.SafeText(), elementTag = element.SafeTag() };
    }

    public object Screenshot(MobileScreenshotArguments arguments)
    {
        var driver = GetDriver(arguments.SessionId);
        var base64 = driver.GetScreenshot().AsBase64EncodedString;
        var bytes = Convert.FromBase64String(base64);
        var (width, height) = ReadPngSize(bytes);
        var outputPath = Path.GetFullPath(arguments.Output);
        var directory = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);
        File.WriteAllBytes(outputPath, bytes);
        return new
        {
            output = outputPath,
            format = "png",
            bytes = bytes.Length,
            original = new { width, height },
            delivered = new { width, height },
            scale = 1.0,
            resized = false
        };
    }

    private AppiumDriver GetDriver(string sessionId)
        => _sessions.TryGetValue(sessionId, out var entry)
            ? entry.Driver
            : throw new WebAutomationException("session_not_found", $"Mobile session '{sessionId}' was not found.");

    private IWebElement Resolve(string sessionId, MobileLocatorArguments? locator)
        => Resolve(GetDriver(sessionId), locator);

    private static IWebElement Resolve(AppiumDriver driver, MobileLocatorArguments? locator)
    {
        if (locator is null)
            throw new WebAutomationException("invalid_arguments", "Mobile locator is required.");

        var description = new AppElementDescription(driver);
        if (!string.IsNullOrWhiteSpace(locator.AccessibilityId))
            description.AccessbilityId = locator.AccessibilityId;
        if (!string.IsNullOrWhiteSpace(locator.Id))
            description.Id = locator.Id;
        if (!string.IsNullOrWhiteSpace(locator.Text))
            description.Text = locator.Text;
        if (!string.IsNullOrWhiteSpace(locator.ClassName))
            description.ClassName = locator.ClassName;
        if (!string.IsNullOrWhiteSpace(locator.ContentDescription))
            description.ContentDescription = locator.ContentDescription;
        if (!string.IsNullOrWhiteSpace(locator.UiAutomator))
            description.UIAutomatorSelector = locator.UiAutomator;
        if (!string.IsNullOrWhiteSpace(locator.IosClassChain))
            description.IosClassChain = locator.IosClassChain;
        if (!string.IsNullOrWhiteSpace(locator.IosPredicate))
            description.IosPredicate = locator.IosPredicate;
        if (!string.IsNullOrWhiteSpace(locator.AndroidDataMatcher))
            description.AndroidDataMatcher = locator.AndroidDataMatcher;
        if (!string.IsNullOrWhiteSpace(locator.ImageLocator))
            description.ImageLocator = locator.ImageLocator;

        IReadOnlyCollection<IWebElement> elements;
        try
        {
            elements = description.FindElements();
        }
        catch (Exception ex)
        {
            throw new WebAutomationException("locator_invalid", ex.Message);
        }

        if (locator.Index >= elements.Count)
            throw new WebAutomationException(
                "element_not_found",
                $"No element matched the locator at index {locator.Index} ({elements.Count} match(es)).");

        return elements.ElementAt(locator.Index);
    }

    public object Lock(string sessionId)
    {
        CreateScreenAutomation(sessionId).Lock();
        return new { locked = true };
    }

    public object Unlock(MobileUnlockArguments arguments)
    {
        try
        {
            var automation = CreateScreenAutomation(arguments.SessionId);
            if (!string.IsNullOrWhiteSpace(arguments.EncryptedPin))
                automation.UnlockSecure(arguments.EncryptedPin);
            else
                automation.Unlock();
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("WEBENGINE_DEVICE_PIN", StringComparison.Ordinal))
        {
            throw new WebAutomationException("device_unlock_requires_pin", ex.Message);
        }

        return new { unlocked = true };
    }

    public object IsLocked(string sessionId)
    {
        return new { locked = CreateScreenAutomation(sessionId).IsLocked() };
    }

    public object GetOrientation(string sessionId)
        => new { orientation = CreateScreenAutomation(sessionId).GetOrientation() };

    public object Rotate(MobileRotateArguments arguments)
    {
        var target = arguments.Orientation.Trim();
        try
        {
            CreateScreenAutomation(arguments.SessionId).SetOrientation(target);
        }
        catch (ArgumentException ex)
        {
            throw new WebAutomationException("capability_invalid", ex.Message);
        }

        return new { orientation = target };
    }

    private static (int Width, int Height) ReadPngSize(byte[] bytes)
    {
        if (bytes.Length < 24
            || bytes[0] != 0x89 || bytes[1] != (byte)'P' || bytes[2] != (byte)'N' || bytes[3] != (byte)'G')
        {
            return (0, 0);
        }

        var width = (int)((uint)bytes[16] << 24 | (uint)bytes[17] << 16 | (uint)bytes[18] << 8 | bytes[19]);
        var height = (int)((uint)bytes[20] << 24 | (uint)bytes[21] << 16 | (uint)bytes[22] << 8 | bytes[23]);
        return (width, height);
    }

    private static string Describe(IWebElement element)
    {
        string tag;
        string text;
        try { tag = element.TagName; }
        catch { tag = "element"; }
        try { text = element.Text; }
        catch { text = string.Empty; }

        return $"<{tag} text=\"{text}\">";
    }

    private static string DescribeDriverFailure(Exception ex)
    {
        var message = ex.Message;
        if (message.Contains("ECONNREFUSED", StringComparison.OrdinalIgnoreCase)
            || message.Contains("refused", StringComparison.OrdinalIgnoreCase))
        {
            return $"Cannot reach the Appium server at the configured URL. Start Appium first. {message}";
        }

        return message;
    }

    public void Dispose()
    {
        foreach (var id in _sessions.Keys.ToList())
            CloseSession(id);
    }
}
