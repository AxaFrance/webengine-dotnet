# AxaFrance.WebEngine.Mcp

<!-- mcp-name: io.github.AxaFrance/webengine-mcp -->
<!-- mcp-name: io.github.AxaFrance/webengine-mcp-mobile -->

WebEngine MCP server: the interactive gate between AI coding agents and your applications. Observe live web pages (Selenium) and mobile apps (Appium), interact with them, then let the agent generate UI code in any stack (Playwright+TS, Selenium, WebEngine C#).

The standard distribution requires the **.NET 10 SDK 10.0.100 or later**. Modern .NET is not included with Windows by default.

Run without installing the tool:

```powershell
dnx AxaFrance.WebEngine.Mcp --profile web --transport stdio
dnx AxaFrance.WebEngine.Mcp --profile mobile --transport stdio
```

Or install as a .NET tool:

```powershell
dotnet tool install -g AxaFrance.WebEngine.Mcp
webengine-mcp --profile web --transport stdio
```

Two plugins, one binary: `plugins/webengine-web` (29 tools, Selenium) and `plugins/webengine-mobile` (28 tools, Appium), each bundling Agent Skills + MCP server config for GitHub Copilot (Agent Plugins 1.0) and Codex. Install details in `plugins/README.md`.

This package has two MCP Registry descriptors: `server.json` (web / Selenium, profile `web`) and `server.mobile.json` (mobile / Appium, profile `mobile`). The separate entries avoid tool-name collisions between Selenium and Appium sessions. The Copilot marketplace also provides separate web and mobile plugin profiles.

---
Company: AXA France
Author: Huaxing YUAN
Repository: https://github.com/AxaFrance/webengine-dotnet
Documentation: https://axafrance.github.io/webengine-dotnet/
