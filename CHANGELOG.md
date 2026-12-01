### Changelog
All notable changes to this project will be documented in this file.

#### Unreleased
+ Replaced the legacy VSTO Excel Add-in with a new Excel-DNA add-in (`AxaFrance.WebEngine.ExcelAddin`), keeping the worksheet format and settings file.
+ Restored the icon-based browser selection dialog and the original three-field settings layout.
+ Added a custom Stop icon and fixed ribbon loading by declaring the image callback on the `customUI` root.
+ Added Excel add-in automation macros and unit tests for data extraction, filters, runner arguments and settings.
+ Added a GitHub Actions workflow that publishes the packed XLL as a downloadable artifact and attaches it to `v*` releases.
+ Updated dependencies: Selenium 4.53, Appium 9, Deque Axe 4.14, ModelContextProtocol 2.4, Swashbuckle 11, WebView2 1.0.4314, and current test tooling.
+ Fixed Chrome `userPreference=` and `binarylocation=` option parsing.
+ Firefox sessions now use an isolated temporary profile by default (`profile=<path>` opts back in), avoiding migration and update prompts.
+ Fixed `EnvironmentVariables.LoadFrom(Stream)` using the wrong serializer type.
+ Hardened XML deserialization against DTD/XXE payloads.
+ Warnings and errors are no longer duplicated in system output, and report folder timestamps now use a 24-hour clock.
+ Added a shared WebEngine locator guide for the CLI, web MCP, and mobile MCP skills, covering AND-combination semantics, exclusive mobile selectors, ref lifecycle, and surface mappings.
+ Added `scripts/sync-plugin-locators.ps1` and metadata validation so every bundled skill reference stays in sync with the canonical guide.
+ Added `Attributes` to the MCP web element descriptor and `AndroidDataMatcher`/`ImageLocator` to the mobile descriptor; corrected locator priority, AND-combination, and ref-format guidance in MCP tool descriptions.
+ Added `scripts/start-android-emulator.ps1` and `scripts/inspect-android-app.ps1` for local Android emulator setup and native UiAutomator2 inspection.
+ Split the MCP Registry descriptor into `server.json` (web/Selenium, `--profile web`) and `server.mobile.json` (mobile/Appium, `--profile mobile`) so tools no longer shadow each other; release/validation scripts and workflows now handle both entries.
+ Hardened MCP: configuration now loads from the assembly directory, Appium defaults to `http://localhost:4723` with a 600s command timeout, stale sessions return `session_expired`, and typed values are redacted from logs and action logs.
+ Added MCP profile contract tests and wired them into Azure Pipelines and the GitHub validation workflow.
+ Added `webengine mobile ...` daemon commands for Appium sessions: open/list/close, inspect/source, tap/type/clear/long-press, back/hide-keyboard/swipe/wait/text/screenshot, with native `AppElementDescription` locators.
+ Bumped the CLI tool to 3.26.282.2 and the CLI plugin to 0.2.2; the CLI skill now documents the mobile workflow and the shared locator guide marks CLI mobile as available.
+ Added mobile MCP parity tools: `get_contexts`, `switch_context`, `double_tap_element`, `swipe_element`, `drag_and_drop`, and `scroll_into_view`; snapshots now include clickable custom views and skip invisible nodes.
+ Made mobile action-log persistence opt-in via `Appium:PersistActionLogs`; bumped web/mobile plugin manifests to 1.0.1.
+ CI now runs all non-mobile unit tests (61 tests locally). Added a GitHub Actions Android emulator smoke workflow using Appium UiAutomator2 and the native inspection script.
+ Added an "Set up a local Android emulator" tutorial covering standalone SDK setup, ADB authorization, Appium and the new scripts.
+ Screenshots now use MCP image content blocks (not base64 text) with original/delivered dimensions and `scale = 1` metadata, so snapshot bounds match the image directly. No imaging library is required; Axe accessibility highlights remain DOM/CSS-based and unchanged.
+ Added cloud session support for BrowserStack and Perfecto: `cloudProvider` / `--cloud-provider`, optional `capabilitiesJson` / `--capabilities`, with credentials read only from environment variables. Added device lock/unlock, orientation and rotate tools/commands, and a local-emulator CLI smoke script.
+ Fixed mobile `Text`-only locator falling back to Selenium `LinkText` (unsupported by Appium); it now uses a mobile XPath over text/label/value.
+ Added `scripts/smoke-mcp-mobile.ps1` which drives the MCP server over stdio JSON-RPC against a local emulator; extended the CLI smoke to cover five locator forms, swipe, wait, hide-keyboard, screenshot and lock.
+ Added `AxaFrance.WebEngine.Automation` as the shared adapter layer: CLI and MCP now map their locators to the core `WebElementDescription` / `AppElementDescription` and perform actions through the core secured methods (with their existing stale/no-such retry), instead of reimplementing raw WebDriver intersection and actions. Core public APIs are unchanged.
+ Moved the remaining element/device operations into the core secured layer: web `Check`/`Uncheck`, mobile `SwipeScreen`, `LongPress`, `DragAndDropTo`, `ScrollIntoView`, `Lock`/`Unlock`, and orientation get/set. CLI and MCP gestures and device commands now route through these APIs.
+ Android device unlock now accepts an encrypted PIN through `UnlockSecure` / `--pin-secure` / `encryptedPin`, using the same `Encrypter.Encrypt` model as web `SetSecure`; plaintext PINs are still never accepted as arguments.
+ Added `Settings.SetEncryptionKey` and `WEBENGINE_ENCRYPTION_KEY` so CLI/MCP tools can decrypt framework-generated secrets at runtime without baking a CI key into the tool package.
+ Added `cli-v*` GitHub workflow to publish the WebEngine CLI .NET tool; bumped MCP to 1.0.2, CLI tool to 3.26.282.4, and plugin manifests to web/mobile 1.0.3 and CLI 0.2.4.
+ The documentation site is now bilingual: English at the site root, French under `/fr/`, with translated articles and tutorials. The generated API reference stays in English and is shared by both locales; language links are in the navbar, home page and footer of every page.
+ Added CLI and MCP entries to the documentation navigation and home page, with CLI/MCP and open-source icons; removed the dead Dailymotion showcase.
+ Restored the AXA logo and banner navigation on both locales and made language-switch links relative so they work in local previews and on GitHub Pages.
+ Documented how to import the Copilot/Codex marketplaces in each harness, compared the CLI plugin with the web and mobile MCP profiles (the CLI drives both), and listed the additive framework APIs from the latest releases in the development-status page.
+ Refreshed the "Why WebEngine Framework?" copy on the README and both documentation home pages: web/mobile coverage, agentic MCP/CLI and stack-neutral HTML tag observations for code generation in any stack.
+ Documented plugin marketplace and install commands for Copilot CLI, VS Code, Codex, OpenCode, Claude Code and Cursor; added the CLI plugin to the Codex marketplace manifest.

#### 3.22.236
+ All documentation with .NET
+ Upgraded to Selenium 4.4

#### 3.22.210
+ Support additional capabilities from configuration file
+ Support Drag and Drop in desktop browsers


#### 3.22.1
+ Complete refactoring of the existing Framework by using .NET6.0 and multi targets 
