# WebEngine MCP Plugins for Coding Agents

WebEngine ships three plugins that turn any compatible coding agent into a browser/device operator: the agent observes the live application, interacts with it, then generates UI code in your stack (Playwright+TS, Selenium, WebEngine C#).

| Plugin | Profile | Tools | Skills |
|---|---|---|---|
| `plugins/webengine-web` | `--profile web` (Selenium) | 29 | `webengine-web`, `webengine-scaffold` |
| `plugins/webengine-mobile` | `--profile mobile` (Appium) | 28 | `webengine-mobile`, `webengine-scaffold` |
| `plugins/webengine-cli` | local `webengine` daemon (no MCP) | web/Appium CLI commands | `webengine-cli` |

The two MCP plugins share one server binary (`AxaFrance.WebEngine.Mcp`, command `webengine-mcp`) and carry two packaging formats in the same folder: Agent Plugins 1.0 (`plugin.json` + `mcp.json`) for VS Code/Copilot, and `.codex-plugin/plugin.json` + `.mcp.json` for Codex. The CLI plugin carries only a skill and an Agent Plugins 1.0 / Codex manifest; it needs no MCP configuration.

## Which one should I use?

| | CLI (`webengine-cli`) | Web MCP (`--profile web`) | Mobile MCP (`--profile mobile`) |
|---|---|---|---|
| Web automation | Yes — `webengine -c "web ..."` | Yes — 29 Selenium tools | No |
| Mobile automation | Yes — `webengine -c "mobile ..."` | No | Yes — 28 Appium tools |
| MCP tools exposed | None (no MCP server) | 29 | 28 |
| Session model | Local daemon owns sessions; each command is a short-lived client | stdio MCP session | stdio MCP session |
| Best for | Organizations that disallow MCP, scripted agents, or driving web **and** mobile from one CLI | Agentic browser observation, interaction and code generation | Agentic device observation, interaction and code generation |
| Locator / action model | Shared core descriptors | Shared core descriptors | Shared core descriptors |
| Secrets | Cloud credentials and PINs only from environment variables | Same | Same |

The CLI plugin can drive **both** web and mobile sessions. The MCP server is split into two profiles because exposing both tool sets in one process makes Selenium and Appium tool names collide. All three adapters map locators onto the same core `WebElementDescription` / `AppElementDescription` through `AxaFrance.WebEngine.Automation`, so locator semantics and secured-action retries match generated C# page objects.

## Marketplace manifests and harness import

| Harness | Import step |
|---|---|
| GitHub Copilot CLI | `copilot plugin marketplace add AxaFrance/webengine-dotnet`, then `copilot plugin install <name>@webengine-plugins` |
| GitHub Copilot (VS Code) | No marketplace command: run `Chat: Install Plugin From Source` with `AxaFrance/webengine-dotnet` or a direct `AxaFrance/webengine-dotnet:plugins/<name>` source. The Copilot catalog is `.github/plugin/marketplace.json`. |
| Codex CLI / IDE / desktop | `codex plugin marketplace add AxaFrance/webengine-dotnet --sparse .agents/plugins`, then install from the Plugins Directory (marketplace: WebEngine Plugins). Its catalog is `.agents/plugins/marketplace.json`. |
| OpenCode, Claude Code, Cursor | No marketplace importer: copy `plugins/<name>/skills/*` into the harness skills folder and register the MCP server manually. The CLI plugin needs only the skill. |

Both marketplaces list all three plugins. The MCP Registry keeps two separate server entries (`io.github.AxaFrance/webengine-mcp` and `io.github.AxaFrance/webengine-mcp-mobile`) to avoid tool-name collisions.

## Prerequisites

- .NET 10 SDK 10.0.100 or later (the `dnx` launcher ships with the SDK) for the zero-install run below. Modern .NET is not included with Windows by default.
- `AxaFrance.WebEngine.Mcp` 1.0.2 is published to NuGet, so `dnx` resolves it directly. Maintainers can prepare a release with `scripts/prepare-mcp-release.ps1` and the guarded release workflow. A local-build fallback remains available in each plugin README.
- A browser (Chrome/Edge/Firefox) for web; an Appium server (default `http://localhost:4723`) for mobile.

Test the server once (no agent needed):

```powershell
dnx AxaFrance.WebEngine.Mcp --profile web --transport stdio
# or, after dotnet tool install -g AxaFrance.WebEngine.Mcp:
webengine-mcp --help
```

## GitHub Copilot CLI

The Copilot CLI marketplace is repository-hosted; there is no separate package upload. After the repository metadata is pushed to GitHub:

```bash
copilot plugin marketplace add AxaFrance/webengine-dotnet
copilot plugin marketplace browse webengine-plugins
copilot plugin install webengine-web@webengine-plugins      # Selenium MCP
copilot plugin install webengine-mobile@webengine-plugins   # Appium MCP
copilot plugin install webengine-cli@webengine-plugins       # MCP-free CLI
copilot plugin list
```

The catalog is `.github/plugin/marketplace.json`, and each plugin source is under `plugins/`. For a direct source install, use `AxaFrance/webengine-dotnet:plugins/webengine-web`, `...:plugins/webengine-mobile` or `...:plugins/webengine-cli`.

## GitHub Copilot (VS Code)

Full plugin (skills + server):

1. Run `Chat: Install Plugin From Source` and paste `https://github.com/AxaFrance/webengine-dotnet`, or use a direct `AxaFrance/webengine-dotnet:plugins/<name>` source, or point `chat.pluginLocations` at a local clone's `plugins/<name>` folder.
2. Enable the plugin. Its MCP server starts automatically with it.
3. Verify: `MCP: List Servers` shows `webengine-web`/`webengine-mobile`; `Chat: Configure Skills` lists the skills.

Manual (no plugin install): copy `plugins/<name>/skills/*` to `.github/skills/` and the `mcp.json` content into `.vscode/mcp.json`. This repository's own `.vscode/mcp.json` is a working example (local build).

## Codex (CLI, IDE extension, desktop)

```bash
codex plugin marketplace add AxaFrance/webengine-dotnet --sparse .agents/plugins
# then install webengine-web, webengine-mobile or webengine-cli from the Plugins Directory
# (marketplace: WebEngine Plugins)
```

This repository also ships `.agents/plugins/marketplace.json` for repo-scoped installs; it lists all three plugins. Manual alternative:

```bash
codex mcp add webengine-web -- dnx AxaFrance.WebEngine.Mcp --profile web --transport stdio
```

plus copying `plugins/<name>/skills/*` to `~/.codex/skills/` (restart Codex). Project-scoped MCP goes in `.codex/config.toml` (trusted projects); see `plugins/<name>/config.toml.snippet`.

## Claude Code

Copy `plugins/<name>/skills/*` to `.claude/skills/` (project) or `~/.claude/skills/` (personal), and register the server in `claude_desktop_config.json`:

```json
{ "mcpServers": { "webengine-web": {
  "command": "dnx",
  "args": ["AxaFrance.WebEngine.Mcp", "--profile", "web", "--transport", "stdio"]
} } }
```

Restart Claude Code and verify the tools list.

## MCP Registry and release automation

`server.json` publishes the web/Selenium entry `io.github.AxaFrance/webengine-mcp` (`--profile web`) and `server.mobile.json` publishes the mobile/Appium entry `io.github.AxaFrance/webengine-mcp-mobile` (`--profile mobile`). Separate entries avoid tool-name collisions. The NuGet package README carries both ownership markers required by the MCP Registry, and the Copilot marketplace mirrors the split with two plugin profiles.

To prepare locally without publishing:

```powershell
powershell -ExecutionPolicy Bypass -File scripts/prepare-mcp-release.ps1
```

The guarded `.github/workflows/publish-mcp.yml` workflow publishes only tags named `mcp-v<version>`. Publishing uses NuGet Trusted Publishing (OIDC) with policies for the web and mobile workflow files; configure the `NUGET_USER` repository secret with your nuget.org username, and the `mcp-registry-publish` environment with protected release/tag rules (and, recommended, a required reviewer). The job also uses GitHub OIDC for `mcp-publisher`; the publishing identity must be authorized for the `io.github.AxaFrance` namespace. No long-lived NuGet API key is stored.

## OpenCode

Skills: copy `plugins/<name>/skills/*` to `.agents/skills/` (project, also picked up by Codex/Cursor) or `~/.config/opencode/skills/`. Server in `opencode.json`:

```json
{ "$schema": "https://opencode.ai/config.json",
  "mcp": { "webengine-web": { "type": "local",
    "command": ["dnx", "AxaFrance.WebEngine.Mcp", "--profile", "web", "--transport", "stdio"],
    "enabled": true } } }
```

(OpenCode v2 nests servers under `mcp.servers`; check your version's docs.) The `webengine-cli` plugin needs only the skills; register no MCP server for it.

## Cursor

Project skills in `.cursor/skills/` (global: `~/.cursor/skills/`), server in `.cursor/mcp.json` using the same stdio command as above.

## Troubleshooting

- **No tools / garbled handshake**: plain `dotnet run` prints a launch banner to stdout, which breaks MCP stdio. Use `dnx`, `dotnet tool`, a published exe, or `dotnet exec <dll>`.
- **`dnx` cannot resolve the package**: check feed/network access and that the .NET 10 SDK is installed; `AxaFrance.WebEngine.Mcp` 1.0.2 is on NuGet. If needed, use the local-build fallback from the plugin README.
- **Mobile session fails**: start the Appium server first and check `appsettings.json` (`Appium:DefaultServerUrl`).
- **Both tool sets collide** (`StartSession` twice): never expose both profiles in one process; use `--profile web|mobile`.
- **Click intercepted / stale refs**: this is page behavior, not an install issue — the skills' `references/blockers.md` (cookies, modals, SPA re-renders) covers the protocol.
