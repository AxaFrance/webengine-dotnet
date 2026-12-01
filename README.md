# AXA WebEngine Framework

A Test Automation Framework (TAF) is a set of guidelines, libraries for creating and designing test cases.
It is conceptual part of the automated testing, provides common functionalities and best practices that helps Test Automation Engineers to create reliable, maintainable, and well-structured Test Automation Solutions (TAS).

AXA WebEngine Framework makes it easier to build highly effective test automation solutions for **Web**, **Mobile Web** and **Mobile App** testing.

Built by Test Guild of AXA France, available in **.NET** and **JAVA** and used in dozens of test automation projects within AXA France. We decided to open source this framework to share our knowledge on Test Automation to the community and hopes we can improve the framework (and the quality of IT Systems, or course 😉) together.

## Why WebEngine Framework?
WebEngine Framework resolves some common problems every test automation project can face, and it simplifies the writing of test scripts.
* **Web, Mobile Web and native mobile apps** - Selenium for desktop/mobile browsers and Appium for Android/iOS, with one shared locator and action model.
* Using **Browser Factory**, there is no need to download various selenium WebDriver when browser and its version changes.
* Description oriented **Web Element** identification and synchronization with browser out-of-box.
* Organizing Web Element in **Page Model** makes test scripts easy to read and to maintain.
* Fully object-oriented and compatible with **Keyword-Driven** and **Data-driven** approach.
* Compatible with other another Unit test frameworks such as NUnit, Cucumber
* Easy configuration and Set-up for Execution: run tests from the command line or CI/CD pipelines
* Graphical test report.
* **Agentic MCP server and CLI** - Expose live web and mobile apps to coding agents. The MCP server has separate web/mobile profiles; the CLI needs no MCP server and drives **both** web and mobile.
* **Stack-neutral observations** - WebEngine CLI/MCP return neutral HTML tags, stable attributes, accessible names and values (and native accessibility snapshots on mobile), not framework-specific objects, so agents can generate code in any stack: Playwright+TS, Selenium, WebEngine C#, or your own.
* **Open Source**, free usage and let’s improve it together!

## Getting started.
* Introduction: Explains common concepts of the framework.
* API Reference: Explains every class, method and property.
* Tutorials: Follow some step by step turotial to build first test automation solution using different approach.

https://axafrance.github.io/webengine-dotnet/

## Use the latest version
The Framework is distributed via Package Management:
When using .NET, please find AxaFrance.WebEngine packages on nuget.org
When using JAVA, these pacakges will be available on Maven

## Excel Add-in

The Excel-DNA add-in lets teams maintain data-driven test data in Excel and launch selected test cases directly with WebRunner.
It requires 64-bit Excel and the .NET 8 Desktop Runtime.

Project: `src/AxaFrance.WebEngine.ExcelAddin` — installation and usage are documented in the [Excel Add-in article](https://axafrance.github.io/webengine-dotnet/articles/excel-addin.html).

## MCP (Model Context Protocol) Integration

WebEngine includes an **MCP server** that enables AI-powered coding agents (like GitHub Copilot) to observe your application, execute tests, and generate UI test scripts automatically.

**Key Features:**
- **Observe**: Capture page state, inspect elements, and analyze accessibility
- **Execute**: Interact with UI elements and perform bulk actions on live applications
- **Generate**: Automatically create code in your stack (Playwright+TS, Selenium, WebEngine C#) from observed behavior

**Plugins (stdio, recommended):** one `webengine-mcp` binary, two plugins — `plugins/webengine-web` (Selenium, 29 tools) and `plugins/webengine-mobile` (Appium, 28 tools) — each bundling Agent Skills + MCP server for Copilot (Agent Plugins 1.0) and Codex. Details in `plugins/README.md`.

### How to install the plugins (mode d'emploi)

All three plugins are distributed from this repository's default branch `main`; there is no separate plugin package upload. `webengine-web` is the Selenium MCP profile, `webengine-mobile` is the Appium MCP profile, and `webengine-cli` is the MCP-free CLI plugin.

**GitHub Copilot CLI**

```bash
copilot plugin marketplace add AxaFrance/webengine-dotnet
copilot plugin marketplace browse webengine-plugins
copilot plugin install webengine-web@webengine-plugins      # Selenium MCP
copilot plugin install webengine-mobile@webengine-plugins   # Appium MCP
copilot plugin install webengine-cli@webengine-plugins       # local CLI, no MCP
copilot plugin list
```

**GitHub Copilot in VS Code**

Run `Chat: Install Plugin From Source` and paste `AxaFrance/webengine-dotnet`, or a direct source such as `AxaFrance/webengine-dotnet:plugins/webengine-web` (also `plugins/webengine-mobile` or `plugins/webengine-cli`). Enable the plugin; the MCP server starts automatically for the web/mobile profiles. Verify with `MCP: List Servers` and `Chat: Configure Skills`.

**Codex (CLI, IDE extension, desktop)**

```bash
codex plugin marketplace add AxaFrance/webengine-dotnet --sparse .agents/plugins
# then install webengine-web, webengine-mobile or webengine-cli from the Plugins Directory
# (marketplace: WebEngine Plugins)
```

Manual alternative: `codex mcp add webengine-web -- dnx AxaFrance.WebEngine.Mcp --profile web --transport stdio` and copy `plugins/<name>/skills/*` to `~/.codex/skills/`. The CLI plugin needs only the skills; it registers no MCP server.

**OpenCode, Claude Code and Cursor**

Copy `plugins/<name>/skills/*` to `.agents/skills/` (OpenCode), `.claude/skills/` (Claude Code) or `.cursor/skills/` (Cursor). For the MCP profiles, register a local stdio server in `opencode.json`, `claude_desktop_config.json` or `.cursor/mcp.json`:

```json
{ "mcpServers": { "webengine-web": {
  "command": "dnx",
  "args": ["AxaFrance.WebEngine.Mcp", "--profile", "web", "--transport", "stdio"]
} } }
```

Use `--profile mobile` for Appium. The CLI plugin requires only the skill; its `webengine` tool is installed or updated on first use.

The MCP profiles require the **.NET 10 SDK 10.0.100 or later** (`dnx` ships with it); modern .NET is not included with Windows by default. Full per-agent guide: documentation article *MCP Plugins for Coding Agents*.

**For detailed information on running the MCP server locally, available tools, and how to use it with coding agents, see [WebEngineMCP.md](src/WebEngineMCP.md).**

### CLI vs MCP profiles

| | `webengine-cli` | `webengine-mcp --profile web` | `webengine-mcp --profile mobile` |
|---|---|---|---|
| Web automation | Yes (`web ...`) | Yes (29 Selenium tools) | No |
| Mobile automation | Yes (`mobile ...`) | No | Yes (28 Appium tools) |
| MCP server required | No | Yes | Yes |
| Best for | MCP-forbidden environments; one CLI for web **and** mobile | Agentic browser observation and code generation | Agentic device observation and code generation |

The CLI plugin drives **both** web and mobile sessions through a local daemon. The MCP server is split into two profiles to avoid Selenium/Appium tool-name collisions, and all three adapters share the core locator model and secured actions via `AxaFrance.WebEngine.Automation`. See the [development status page](docs/articles/dev-status.html) for the framework APIs added in the latest releases.

## CLI-only distribution

Some organizations do not allow MCP servers. WebEngine also provides a
standalone `webengine` .NET tool: the short-lived CLI is a thin client and a
local daemon owns persistent Selenium browser sessions. This path does not
use MCP or require a repository checkout.

The tool requires the **.NET 10 SDK 10.0.100 or later**. Install it from
[Microsoft](https://dotnet.microsoft.com/download/dotnet/10.0), then install
the stable package:

```powershell
dotnet tool install --global AxaFrance.WebEngine.Cli
webengine daemon start --json
```

When the `webengine-cli` Copilot plugin is installed, its skill checks for the
command and performs this installation automatically. It tries the stable
NuGet package first and uses `--prerelease` only when no stable package is
available.

The current web command surface includes persistent sessions, navigation,
DOM inspection, CSS/ref-based click and type actions, native `<select>`
selection, and an action log:

```text
webengine --json
daemon start
web session open
web navigate --session <id> --url https://example.test
web wait --session <id> --text "Ready"
web inspect --session <id>
web click --session <id> --ref ref=3
web check --session <id> --id agreeTerms
web uncheck --session <id> --name marketing
web select --session <id> --name country --text France
web actions --session <id>
web session close --session <id>
daemon stop
exit
```

The default shell keeps one CLI process and named-pipe connection in memory.
Use `webengine -c "<command>"` for one-shot execution when a host cannot keep
the shell process open. The default browser is visible for observation,
test-authoring, and locator debugging; add `--headless` for CI/CD or cloud
sessions without a desktop display.

`web type` accepts exactly one of `--text`, `--text-file`, or `--stdin`.
UTF-8 file and stdin input preserves embedded CR/LF characters as one value.
File and stdin input avoid command-line exposure but do not bypass the action
log; only recognized password fields are redacted. Use the explicit
`web key --key <name>` command for Enter, Tab, Escape,
Backspace, Delete, Space, Home, End, PageUp, PageDown, or arrow keys.
In the persistent shell, use `--text-file` for multiline values because stdin
is the command channel. Reserve `--stdin` for one-shot direct commands.

Use the `webengine-cli` plugin when MCP is prohibited:

```text
copilot plugin install webengine-cli@webengine-plugins
```

Browser commands target Edge by default and also support Chrome and Firefox.
The same CLI also drives Appium sessions (locators, gestures, device lock and
orientation, screenshots) with credentials read only from environment
variables. Do not submit real quotes, personal data, credentials, payment
details, or other irreversible transactions during exploratory agent runs.

## Build the documentation

The documentation build uses the pinned DocFX .NET tool and writes the English
site to `docs/` and the French articles/tutorials to `docs/fr/`. The generated
API reference is shared and remains in English; language links are in the
footer of every page. Use `-EnglishOnly` with `scripts/build-docs.ps1` to skip
the French build:

```powershell
powershell -ExecutionPolicy Bypass -File scripts/build-docs.ps1
```

## WebEngine 2.0 Roadmap
We are working on the next version of WebEngine Framework, in the next versions we will bring.
- [ ] Enhanced Page-Object Model.
- [ ] Enhanced Element Description Model (with more attributes and relative-identification mode)
- [ ] Integrates Acessibility Testing with axe-core library and comprehensive reports.

To get detailed information with this roadmap, please check [WebEngine 2.0 Roadmap](WebEngine2.0.md)


## Contact us
Feel free to reach us if you want to adopt the Framework, report Bugs, or have good ideas to contribute on it.

#### Repository of .NET Project and shared components:
+ https://github.com/AxaFrance/webengine-dotnet
+ Main contributor: Huaxing YUAN [<img src="src/AxaFrance.WebEngine.Doc/images/linked-in.svg" width="16" />](https://www.linkedin.com/in/huaxing-yuan/) [<img src="src/AxaFrance.WebEngine.Doc/images/github.svg" width="16" />](https://github.com/huaxing-yuan) [<img src="src/AxaFrance.WebEngine.Doc/images/twitter.svg" width="16" />](https://twitter.com/huaxing_yuan)

#### Repository Java Project:
+ https://github.com/AxaFrance/webengine-java
+ Main contributor:
    + Joseph ARUL [<img src="src/AxaFrance.WebEngine.Doc/images/github.svg" width="16" />](https://github.com/josepharul82)
    + Jean-Prince DOTOU-SEGLA [<img src="src/AxaFrance.WebEngine.Doc/images/github.svg" width="16" />](https://github.com/JeanPrince)
