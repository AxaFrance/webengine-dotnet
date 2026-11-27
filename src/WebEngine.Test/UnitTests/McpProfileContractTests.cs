using AxaFrance.WebEngine.Mcp.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace WebEngine.Test.UnitTests;

[TestClass]
[TestCategory("MCP")]
public class McpProfileContractTests
{
    private static IConfiguration EmptyConfiguration()
        => new ConfigurationBuilder().Build();

    [TestMethod]
    public void WebProfileEnablesOnlySelenium()
    {
        var enabled = McpServiceExtensions.ResolveEnabled(EmptyConfiguration(), McpProfile.Web);

        Assert.IsTrue(enabled.Selenium);
        Assert.IsFalse(enabled.Appium);
    }

    [TestMethod]
    public void MobileProfileEnablesOnlyAppium()
    {
        var enabled = McpServiceExtensions.ResolveEnabled(EmptyConfiguration(), McpProfile.Mobile);

        Assert.IsFalse(enabled.Selenium);
        Assert.IsTrue(enabled.Appium);
    }

    [TestMethod]
    public void WebInstructionsDoNotAdvertiseMobileTools()
    {
        var instructions = McpServiceExtensions.BuildInstructions(McpProfile.Web);

        StringAssert.Contains(instructions, "Selenium");
        Assert.IsFalse(instructions.Contains("Appium"));
    }

    [TestMethod]
    public void MobileInstructionsDoNotAdvertiseWebTools()
    {
        var instructions = McpServiceExtensions.BuildInstructions(McpProfile.Mobile);

        StringAssert.Contains(instructions, "Appium");
        Assert.IsFalse(instructions.Contains("Selenium"));
    }

    [TestMethod]
    public void BothProfileInstructionsAreExplicitlyCombined()
    {
        var instructions = McpServiceExtensions.BuildInstructions(McpProfile.Both);

        StringAssert.Contains(instructions, "Selenium");
        StringAssert.Contains(instructions, "Appium");
    }
}
