---
name: webengine-mobile
description: Inspect and interact with live mobile apps via WebEngine MCP (Appium). Use when the user asks to observe an Android/iOS screen, tap/type/swipe, debug an app, or generate mobile UI code (Appium, WebEngine MobileApp C#).
license: MIT
metadata:
  author: axafrance
  version: "1.0"
---

# WebEngine Mobile — observe, act, generate

You drive a real device/emulator through WebEngine MCP Appium tools. Inspect first, act in bulk, generate in the user's stack.

## 0. Prerequisites (first-time device setup)

- **Android real device:** enable **Developer options → USB debugging**. The first time the host connects, the device shows **Allow USB debugging?** — accept it (check **Always allow from this computer**). Without this, `adb devices` reports `unauthorized` and no Appium session can start.
- **Android emulator:** the same ADB dialog appears on first launch. For a local, non-interactive emulator, start it with `-skip-adb-auth`, then clear stale keys and restart ADB:

  ```powershell
  Remove-Item "$env:USERPROFILE\.android\adbkey*" -Force
  adb kill-server
  adb start-server
  ```

- **Verify before `start_session`:** `adb devices` must show `device`, not `unauthorized` or `offline`.
- **iOS simulator/device on macOS:** install Xcode, run `xcode-select -p`, install the Appium XCUITest driver, and make sure WebDriverAgent can launch/sign on the target device. Use the simulator/device UDID as `deviceName` when more than one is available.
- `start_session` also accepts `cloudProvider` (`browserstack` / `perfecto`, auto-detected from `serverUrl`) and `capabilitiesJson` for vendor options. Credentials come **only** from environment variables: `BROWSERSTACK_USERNAME` + `BROWSERSTACK_ACCESS_KEY`, or `PERFECTO_TOKEN`. Never put secrets in tool arguments or `capabilitiesJson`. If credentials are missing, ask the user to set the variables rather than guessing or pasting secrets.
- If `start_session` fails with `device not found`, `unauthorized`, or `device offline`, fix the connection first. Do not retry locators or actions.

## 1. Workflow (always this order)

1. `start_session(platform: 'Android'|'iOS', appPath, deviceName)` → `sessionId`. Ask for missing platform/app/device before proceeding.
2. `get_accessibility_snapshot(sessionId)` — default inspection (`[Role] accId="…" id="…" text="…"`).
3. `execute_bulk_actions(sessionId, [...])` — batch all same-screen actions.
4. `close_session(sessionId)` → log path. Share it.

Escalate to `get_page_source_chunk` / `get_page_source` only for missing attributes — see [inspection policy](references/inspection.md).

## 2. Locators (critical)

- **Preference order, not fallback:** `AccessibilityId` (`content-desc`) > `Id` (full resource-id) > `UIAutomatorSelector` (Android) / `IosClassChain` or `IosPredicate` (iOS) > `Text` > `ClassName` > `XPath` (last resort).
- **Combination is AND.** `Id` + `Text` means both must match. Add a property only to disambiguate.
- **Native selectors are exclusive.** `IosClassChain`, `IosPredicate`, `UIAutomatorSelector`, `AndroidDataMatcher`, and `ImageLocator` ignore every other property. Set only one.
- `ContentDescription` wins over `Name` when both are set.
- Full surface mapping (MCP, planned CLI, C#), combination examples, and anti-patterns: [locators](references/locators.md).

## 3. Acting

- Single: `tap_element`, `double_tap_element`, `long_press_element(durationMs)`, `type_text(clearFirst)`, `clear_text`, `wait_for_element`, `swipe_screen`, `swipe_element`, `scroll_into_view`, `drag_and_drop`, `press_back` (Android), `hide_keyboard`, `take_screenshot`, `get_element_text`.
- Device state: `lock_device`, `is_device_locked`, `unlock_device`, `get_orientation`, `set_orientation`. Android unlock accepts `encryptedPin` from `Encrypter.Encrypt` (same model as web `SetSecure`), or reads `WEBENGINE_DEVICE_PIN` from the environment. If the encrypted value was produced with the framework's encryption key, set `WEBENGINE_ENCRYPTION_KEY` in the environment to that key before decrypting. STOP and ask the user for a PIN/key rather than guessing; never pass a plaintext PIN. iOS unlocks directly. Re-inspect after rotating or unlocking.
- Hybrid apps: the native Appium tree shows only the WebView container (`android.webkit.WebView`), not its HTML. Call `get_contexts` then `switch_context` (e.g. `WEBVIEW_*`) to inspect DOM elements, and switch back to `NATIVE_APP` before native actions. Switching to WEBVIEW requires a matching Chromedriver (or `appium:chromedriverAutodownload`).
- Action logs are kept in memory by default; disk persistence requires `Appium:PersistActionLogs=true`.
- `take_screenshot` returns an image block plus metadata with original/delivered dimensions and `scale`. The image is returned at its original device resolution (`scale = 1`); snapshot bounds use the same coordinates.
- Bulk `ActionType`: `Tap|TypeText|SetText|Clear|LongPress|SwipeUp|SwipeDown|SwipeLeft|SwipeRight`. Continues on failure.
- Every success returns `Element tag: <...xml.../>` — ground truth for codegen.

## 4. Gestures

`SwipeScreen Up` reveals content below; `Down` reveals above. After swipe, re-snapshot. `HideKeyboard` before tapping covered buttons. iOS back = tap visible back element, not `press_back`.

## 5. Generate code in the USER's stack

Ask once if unknown: language + framework (WebEngine MobileApp C#? raw Appium Java/Python?).
Mapping + PageModel rules: [codegen](references/codegen.md). Full solution scaffolding: skill `webengine-scaffold`.

## 6. Blocking points (system dialogs, onboarding, keyboard)

Protocol: failure → re-snapshot FIRST → classify (dismissible vs escalate) → dismiss once → re-snapshot → retry once.
Dismiss: permissions per scenario need, onboarding/rate-us carousels, OS popups if tappable, keyboard via `hide_keyboard` before taps.
STOP + ask human: biometric/PIN, wrong app start-state (report, don't improvise a login).
Full catalog + script setup rules: [blockers](references/blockers.md).
