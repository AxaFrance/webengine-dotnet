# Set up a local Android emulator

Android Studio is **not required** for WebEngine mobile testing. The emulator,
`adb`, system images and command-line tools are standalone Android SDK packages.

## Prerequisites

- Java 17 or later (Java 21 works)
- Node.js/npm for Appium
- Hardware acceleration: Windows Hypervisor Platform or the Android Emulator
  Hypervisor Driver (AEHD). Verify with `emulator-check accel`.
- Android SDK command-line tools installed in
  `<sdk>\cmdline-tools\latest\bin` (`sdkmanager` / `avdmanager`)

## Create the AVD once

```powershell
$avdmanager = "$env:ANDROID_HOME\cmdline-tools\latest\bin\avdmanager.bat"
& $avdmanager create avd -n Medium_Phone_API_35 `
  -k "system-images;android-35;google_apis_playstore;x86_64" `
  -d medium_phone --force
```

## Start the emulator

From the repository root:

```powershell
pwsh -NoProfile -ExecutionPolicy Bypass -File scripts/start-android-emulator.ps1
```

Useful switches: `-ColdBoot`, `-Headless`, `-NoWait`, `-AvdName <name>`.

The first ADB connection from a new host requires approving **Allow USB
debugging** in the emulator. For a local, non-interactive emulator, the script
starts with `-skip-adb-auth`. If `adb devices` shows `unauthorized`, clear stale
keys and restart ADB:

```powershell
Remove-Item "$env:USERPROFILE\.android\adbkey*" -Force
adb kill-server
adb start-server
```

`adb devices` must show `device` before starting an Appium session.

## Start Appium

```powershell
npm install -g appium
appium driver install uiautomator2
appium
```

Appium 2/3 uses `http://localhost:4723` by default. Appium 1.x users must set
`/wd/hub` explicitly in the CLI (`--appium-url`) or MCP (`serverUrl`).

## Verify with native UiAutomator2 inspection

```powershell
pwsh -NoProfile -ExecutionPolicy Bypass -File scripts/inspect-android-app.ps1 `
  -FindBy 'accessibility id' -FindValue 'Accessibility'
```

The script creates a session against the bundled `ApiDemos-debug.apk`, writes
the page source and screenshot to `%TEMP%\webengine-appium-inspect`, and deletes
the session.

## Drive the app with WebEngine

- CLI: `webengine -c "mobile session open --platform Android --device emulator-5554 --app <apk>"`
  followed by `mobile inspect`, `mobile tap`, `mobile type`, etc.
- MCP: `webengine-mcp --profile mobile --transport stdio`

See the CLI and Mobile MCP skills for locator rules. Desktop/WebEngine locator
semantics are documented in [Identify Mobile App Elements](app-elements.md).
