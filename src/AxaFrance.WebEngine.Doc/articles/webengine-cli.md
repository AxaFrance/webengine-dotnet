# WebEngine CLI and local daemon

The WebEngine CLI provides an MCP-free integration path for organizations
where MCP servers are not permitted. An agent invokes the `webengine` .NET
tool through a skill. Each command is a short-lived client process while a
local daemon owns the browser drivers and keeps sessions alive between
commands.

## Architecture

```text
Agent skill
  -> webengine CLI process
  -> local named-pipe protocol
  -> webengine daemon process
  -> Selenium WebDriver
  -> browser
```

The CLI package is `AxaFrance.WebEngine.Cli` and exposes the `webengine`
command. The same executable runs as the client and as `webengine daemon run`,
which keeps the client and daemon protocol versions aligned. The daemon is
local-only and uses a per-user named pipe by default. Use `--pipe` to isolate
development or test instances.

The CLI does not contain an MCP manifest. The existing MCP server remains a
separate distribution path.

## Installation

The standard tool package targets `net10.0` and requires the **.NET 10 SDK
10.0.100 or later**. Modern Windows installations do not include the required
SDK by default.

```powershell
dotnet tool install --global AxaFrance.WebEngine.Cli
```

Add `--prerelease` only when the stable package is absent from the configured
NuGet feeds. The agent skill requires CLI version 3.26.282 or later (the
package uses `major.YY.dayOfYear.revision` builds, so later day-of-year builds
also satisfy this requirement): it reuses a
satisfying installation and otherwise runs
`dotnet tool update --global AxaFrance.WebEngine.Cli` before verifying the
reported version.

Browser sessions use Edge by default and also support Chrome and Firefox.
Selenium Manager resolves the matching WebDriver when the browser is opened.
The first browser launch may therefore require network access to obtain a
driver.

## Daemon lifecycle

The daemon owns the browser sessions. A web command starts the daemon
automatically when it is not already running, and every later command reuses
it, so a workflow never needs an explicit startup step:

```text
webengine -c "web session open"
```

The daemon stops itself after an idle period (15 minutes by default) with no
open session. Set the `WEBENGINE_DAEMON_IDLE_MINUTES` environment variable to
tune the timeout, or `0` to disable it. `daemon start`, `daemon status`, and
`daemon stop` remain available to control it explicitly:

```text
webengine -c "daemon status"
webengine -c "daemon start"
webengine -c "daemon stop"
```

Each command is a short-lived process. Run one command per shell invocation
with `-c` (the equivalent direct subcommands also work):

```text
webengine -c "web session open"
webengine -c "web navigate --session <id> --url https://example.test"
webengine -c "web wait --session <id> --text "Ready""
webengine -c "web inspect --session <id>"
webengine -c "web click --session <id> --ref ref=3"
webengine -c "web session close --session <id>"
```

A command failure is returned as a structured error and a nonzero exit code.
Because no command holds a process open, a timed-out command never kills the
browser: the daemon keeps the session and the next command continues.

The default `webengine` command starts an interactive shell, and
`webengine --json` a prompt-free JSON-lines shell. Send one command per input
line and read one JSON response line before sending the next. These shells are
useful for interactive debugging, but agent harnesses that cannot keep a
process handle between tool calls should use `-c` instead. Direct subcommands
remain available for compatibility. Diagnostics are written to `stderr`, and an
abrupt client disconnect does not terminate the daemon.

## Web sessions

Open one explicit session and keep its returned ID for subsequent commands:

```text
web session open
web session list
```

Navigate and inspect:

```text
web navigate --session <id> --url https://example.test
web inspect --session <id>
web html --session <id>
```

`web inspect` returns visible form controls, links, buttons, ARIA roles, and
references such as `ref=3`. References are valid only for the inspected DOM
state and are invalidated after navigation or an action.

Act on the latest inspection:

```text
web click --session <id> --ref ref=3
web type --session <id> --selector '#query' --text 'example'
web type --session <id> --selector '#notes' --text-file .\notes.txt
web key --session <id> --selector '#query' --key Enter
web select --session <id> --selector '#country' --text 'France'
web actions --session <id>
```

The default browser session is visible for observation, test authoring, and
locator debugging. Add `--headless` for CI/CD or cloud/remote sessions
without a desktop display. Do not silently switch an observation workflow to
headless mode.

Use `web wait` for SPA routes, visible text, or CSS selectors that prove an
asynchronous page state is ready. It avoids arbitrary sleeps:

```text
web wait --session <id> --url /userstory/TQSI-3457
web wait --session <id> --text "Test Cases"
web wait --session <id> --selector "[role='alert']"
```

Each successful action records the actual element tag and available stable
attributes in the session action log. This makes it possible to review which
controls were touched without relying on guessed locators.

Inspection metadata is collected in one browser-side snapshot rather than
through separate WebDriver calls for every attribute on every candidate.
Actions using a reference reuse the metadata from the latest inspection.
Use `--limit` when a page contains many controls and the workflow only needs
the first relevant part of the inspection.

Element actions use the same native locator concepts as WebEngine:
`--ref`, `--id`, `--name`, `--tag`, `--element-text`, `--link-text`,
`--class`, `--aria-label`, `--xpath`, `--selector`, and `--index`.
Checkboxes and radio buttons use `web check` and `web uncheck`; native
`<select>` controls use `web select` with visible text or option value.

`web type` requires exactly one of `--text`, `--text-file`, or `--stdin`.
`--text-file` reads UTF-8 text and both file and stdin input are sent as one
value, preserving embedded CR/LF characters without putting the content in
the daemon command line. These modes do not bypass the action log: only
recognized password fields are redacted. Use `web key --key Enter` or another
supported named key when a form requires an intentional key press; a newline
in a single-line field is not an equivalent command.
In the persistent shell, use `--text-file` for multiline values because stdin
is the command channel. Reserve `--stdin` for one-shot direct commands and the
`-c` form, where standard input is dedicated to the text.

Close sessions explicitly:

```text
web session close --session <id>
```

## Protocol and operational boundaries

The CLI and daemon exchange newline-delimited JSON over the local named pipe.
The protocol currently includes:

| Command | Purpose |
|---|---|
| `daemon.ping` | Return protocol and process status |
| `daemon.shutdown` | Stop the daemon |
| `web.session.open` | Create an Edge, Chrome, or Firefox session |
| `web.session.list` | List active sessions |
| `web.session.close` | Quit a browser session |
| `web.navigate` | Navigate an existing session |
| `web.inspect` | Return actionable visible elements |
| `web.html` | Return bounded page source |
| `web.click` | Click an inspected ref or CSS selector |
| `web.type` | Type into an inspected ref or CSS selector |
| `web.key` | Send a supported named key to an inspected ref or CSS selector |
| `web.select` | Select a native `<select>` option |
| `web.check` | Check a checkbox or radio button |
| `web.uncheck` | Uncheck a checkbox |
| `web.wait` | Wait for a URL, visible text, or CSS selector condition |
| `web.actions` | Return the session's action log |
| `mobile.session.open` / `list` / `close` | Manage Appium sessions |
| `mobile.inspect` / `mobile.source` | Return compact snapshot or raw XML |
| `mobile.tap` / `type` / `clear` / `long-press` / `wait` / `text` | Element actions |
| `mobile.swipe` / `hide-keyboard` / `back` | Gestures and navigation |
| `mobile.lock` / `unlock` / `is-locked` / `orientation` / `rotate` | Device state |
| `mobile.screenshot` | Save a screenshot and return dimension metadata |

Errors use stable machine-readable codes such as `daemon_not_running`,
`session_not_found`, `inspection_required`, `element_not_found`, and
`web_driver_error`.

The daemon is intentionally local-only. Keep browser sessions and named-pipe
access scoped to the current user. Do not put passwords, tokens, encryption
keys, payment data, or real personal data in command-line arguments or action
logs. Exploratory workflows must stop before irreversible submissions.

## Mobile sessions

The same daemon also drives Appium. Install the Appium 2/3 server with the
UiAutomator2 (Android) or XCUITest (iOS) driver before opening a session:

```text
webengine -c "mobile session open --platform Android --device emulator-5554 --app C:\path\app.apk"
webengine -c "mobile inspect --session <id>"
webengine -c "mobile tap --session <id> --accessibility-id login_button"
webengine -c "mobile screenshot --session <id> --output screen.png"
webengine -c "mobile session close --session <id>"
```

Device state commands include `mobile lock`, `mobile unlock`,
`mobile is-locked`, `mobile orientation`, and
`mobile rotate --orientation Portrait|Landscape`. Android unlock accepts an
encrypted PIN via `--pin-secure <encrypted>` (produced by `Encrypter.Encrypt`,
the same model as web `SetSecure`), or reads `WEBENGINE_DEVICE_PIN` from the
environment. If the encrypted value was produced with the framework encryption
key, set `WEBENGINE_ENCRYPTION_KEY` to that key in the environment so the tool
can decrypt it. Never pass a plaintext PIN; the agent must ask the user to
encrypt or set it rather than guessing.

### Cloud providers

`mobile session open --cloud-provider browserstack|perfecto` adds vendor
capabilities. Provider detection from `--appium-url` also works. Extra
non-secret capabilities can be supplied as JSON:

```text
webengine -c "mobile session open --platform Android --device 'Google Pixel 7' --app bs://abc123 --cloud-provider browserstack --appium-url https://hub.browserstack.com/wd/hub --capabilities '{\"projectName\":\"WebEngine\",\"buildName\":\"Smoke\"}'"
```

Credentials are **only** read from environment variables, never from CLI
arguments or `--capabilities`:

| Provider | Environment variables |
|---|---|
| BrowserStack | `BROWSERSTACK_USERNAME`, `BROWSERSTACK_ACCESS_KEY` (fallback: `WEBENGINE_CLOUD_USERNAME`, `WEBENGINE_CLOUD_ACCESS_KEY`) |
| Perfecto | `PERFECTO_TOKEN` (fallback: `WEBENGINE_CLOUD_TOKEN`) |

If a variable is missing, the CLI returns `cloud_credentials_missing`. An
agent should ask the user to set the variable rather than asking them to paste
a secret into chat.

## Verification before packaging

Run the local-emulator smoke tests against a built CLI and MCP server:

```powershell
pwsh -File scripts/smoke-cli-mobile.ps1
pwsh -File scripts/smoke-mcp-mobile.ps1
```

These exercise session lifecycle, locators, gestures, screenshots and MCP
tools over stdio JSON-RPC using `src/WebEngine.Test/TestData/ApiDemos-debug.apk`.
