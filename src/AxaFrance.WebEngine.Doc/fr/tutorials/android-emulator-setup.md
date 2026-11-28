# Configurer un émulateur Android local

Android Studio n'est **pas nécessaire** pour les tests mobiles avec WebEngine. L'émulateur,
`adb`, les images système et les outils en ligne de commande sont des paquets autonomes du SDK Android.

## Prérequis

- Java 17 ou version ultérieure (Java 21 fonctionne)
- Node.js/npm pour Appium
- Accélération matérielle : Windows Hypervisor Platform ou le pilote d'hyperviseur
  de l'émulateur Android (AEHD, Android Emulator Hypervisor Driver). Vérifiez avec `emulator-check accel`.
- Outils en ligne de commande du SDK Android installés dans
  `<sdk>\cmdline-tools\latest\bin` (`sdkmanager` / `avdmanager`)

## Créer l'AVD une seule fois

```powershell
$avdmanager = "$env:ANDROID_HOME\cmdline-tools\latest\bin\avdmanager.bat"
& $avdmanager create avd -n Medium_Phone_API_35 `
  -k "system-images;android-35;google_apis_playstore;x86_64" `
  -d medium_phone --force
```

## Démarrer l'émulateur

Depuis la racine du dépôt :

```powershell
pwsh -NoProfile -ExecutionPolicy Bypass -File scripts/start-android-emulator.ps1
```

Options utiles : `-ColdBoot`, `-Headless`, `-NoWait`, `-AvdName <name>`.

La première connexion ADB depuis un nouvel hôte nécessite d'approuver **Allow USB
debugging** dans l'émulateur. Pour un émulateur local non interactif, le script
démarre avec `-skip-adb-auth`. Si `adb devices` affiche `unauthorized`, supprimez
les clés périmées et redémarrez ADB :

```powershell
Remove-Item "$env:USERPROFILE\.android\adbkey*" -Force
adb kill-server
adb start-server
```

`adb devices` doit afficher `device` avant de démarrer une session Appium.

## Démarrer Appium

```powershell
npm install -g appium
appium driver install uiautomator2
appium
```

Appium 2/3 utilise `http://localhost:4723` par défaut. Les utilisateurs d'Appium 1.x
doivent définir `/wd/hub` explicitement dans la CLI (`--appium-url`) ou le MCP (`serverUrl`).

## Vérifier avec l'inspection native UiAutomator2

```powershell
pwsh -NoProfile -ExecutionPolicy Bypass -File scripts/inspect-android-app.ps1 `
  -FindBy 'accessibility id' -FindValue 'Accessibility'
```

Le script crée une session sur le `ApiDemos-debug.apk` fourni, écrit la source de la
page et la capture d'écran dans `%TEMP%\webengine-appium-inspect`, puis supprime la session.

## Piloter l'application avec WebEngine

- CLI : `webengine -c "mobile session open --platform Android --device emulator-5554 --app <apk>"`
  suivi de `mobile inspect`, `mobile tap`, `mobile type`, etc.
- MCP : `webengine-mcp --profile mobile --transport stdio`

Consultez les skills CLI et Mobile MCP pour les règles de localisation. La sémantique
des localisateurs Desktop/WebEngine est documentée dans [Identifier les éléments d'interface d'une application mobile](app-elements.md).
