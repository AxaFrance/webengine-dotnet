# Plugins WebEngine MCP pour les agents de codage

WebEngine fournit trois plugins qui transforment tout agent de codage compatible en opérateur de navigateur/appareil : l'agent observe l'application en direct, interagit avec elle, puis génère du code d'interface dans votre stack (Playwright+TS, Selenium, WebEngine C#).

| Plugin | Profil | Outils | Skills |
|---|---|---|---|
| `plugins/webengine-web` | `--profile web` (Selenium) | 29 | `webengine-web`, `webengine-scaffold` |
| `plugins/webengine-mobile` | `--profile mobile` (Appium) | 28 | `webengine-mobile`, `webengine-scaffold` |
| `plugins/webengine-cli` | démon `webengine` local (sans MCP) | commandes CLI Web/Appium | `webengine-cli` |

Les deux plugins MCP partagent le même binaire de serveur (`AxaFrance.WebEngine.Mcp`, commande `webengine-mcp`) et proposent deux formats de conditionnement dans le même dossier : Agent Plugins 1.0 (`plugin.json` + `mcp.json`) pour VS Code/Copilot, et `.codex-plugin/plugin.json` + `.mcp.json` pour Codex. Le plugin CLI ne contient qu'un skill et un manifeste Agent Plugins 1.0 / Codex ; il ne nécessite aucune configuration MCP.

## Prérequis

- .NET 10 SDK 10.0.100 ou ultérieur (le lanceur `dnx` est fourni avec le SDK) pour l'exécution sans installation ci-dessous. Les versions modernes de .NET ne sont pas incluses par défaut dans Windows.
- `AxaFrance.WebEngine.Mcp` 1.0.2 est publié sur NuGet, donc `dnx` le résout directement. Les responsables de la maintenance peuvent préparer une version avec `scripts/prepare-mcp-release.ps1` et le workflow de publication protégé. Une solution de repli par compilation locale reste disponible dans le README de chaque plugin.
- Un navigateur (Chrome/Edge/Firefox) pour le Web ; un serveur Appium (par défaut `http://localhost:4723`) pour le mobile.

Testez le serveur une fois (aucun agent nécessaire) :

```powershell
dnx AxaFrance.WebEngine.Mcp --profile web --transport stdio
# or, after dotnet tool install -g AxaFrance.WebEngine.Mcp:
webengine-mcp --help
```

## GitHub Copilot CLI

La place de marché du CLI Copilot est hébergée dans le dépôt ; il n'y a pas de téléversement de package distinct. Après la publication des métadonnées du dépôt sur GitHub :

```bash
copilot plugin marketplace add AxaFrance/webengine-dotnet
copilot plugin marketplace browse webengine-plugins
copilot plugin install webengine-web@webengine-plugins      # MCP Selenium
copilot plugin install webengine-mobile@webengine-plugins   # MCP Appium
copilot plugin install webengine-cli@webengine-plugins       # CLI local, sans MCP
copilot plugin list
```

Le catalogue est `.github/plugin/marketplace.json` et la source de chaque plugin se trouve sous `plugins/`. Pour une installation directe depuis la source, utilisez `AxaFrance/webengine-dotnet:plugins/webengine-web`, `...:plugins/webengine-mobile` ou `...:plugins/webengine-cli`.

## GitHub Copilot (VS Code)

Plugin complet (skills + serveur) :

1. Exécutez `Chat: Install Plugin From Source` et collez `https://github.com/AxaFrance/webengine-dotnet`, ou utilisez une source directe `AxaFrance/webengine-dotnet:plugins/<name>`, ou pointez `chat.pluginLocations` vers le dossier `plugins/<name>` d'un clone local.
2. Activez le plugin. Son serveur MCP démarre automatiquement avec lui.
3. Vérifiez : `MCP: List Servers` affiche `webengine-web`/`webengine-mobile` ; `Chat: Configure Skills` liste les skills.

Installation manuelle (sans plugin) : copiez `plugins/<name>/skills/*` vers `.github/skills/` et le contenu de `mcp.json` dans `.vscode/mcp.json`. Le `.vscode/mcp.json` de ce dépôt constitue un exemple fonctionnel (compilation locale).

## Codex (CLI, IDE extension, desktop)

```bash
codex plugin marketplace add AxaFrance/webengine-dotnet --sparse .agents/plugins
# puis installez webengine-web, webengine-mobile ou webengine-cli depuis le répertoire des plugins
# (marketplace : WebEngine Plugins)
```

Ce dépôt fournit également `.agents/plugins/marketplace.json` pour les installations à portée de dépôt ; il liste les trois plugins. Solution manuelle :

```bash
codex mcp add webengine-web -- dnx AxaFrance.WebEngine.Mcp --profile web --transport stdio
```

plus la copie de `plugins/<name>/skills/*` vers `~/.codex/skills/` (redémarrez Codex). Le MCP à portée de projet se configure dans `.codex/config.toml` (projets approuvés) ; consultez `plugins/<name>/config.toml.snippet`.

## Claude Code

Copiez `plugins/<name>/skills/*` vers `.claude/skills/` (projet) ou `~/.claude/skills/` (personnel), puis enregistrez le serveur dans `claude_desktop_config.json` :

```json
{ "mcpServers": { "webengine-web": {
  "command": "dnx",
  "args": ["AxaFrance.WebEngine.Mcp", "--profile", "web", "--transport", "stdio"]
} } }
```

Redémarrez Claude Code et vérifiez la liste des outils.

## Registre MCP et automatisation des versions

`server.json` publie l'entrée web/Selenium `io.github.AxaFrance/webengine-mcp` (`--profile web`) et `server.mobile.json` publie l'entrée mobile/Appium `io.github.AxaFrance/webengine-mcp-mobile` (`--profile mobile`). Des entrées distinctes évitent les collisions de noms d'outils. Le README du package NuGet contient les deux marqueurs de propriété requis par le registre MCP, et la place de marché Copilot reflète cette séparation avec deux profils de plugin.

Pour préparer localement sans publier :

```powershell
powershell -ExecutionPolicy Bypass -File scripts/prepare-mcp-release.ps1
```

Le workflow protégé `.github/workflows/publish-mcp.yml` ne publie que les tags nommés `mcp-v<version>`. La publication utilise NuGet Trusted Publishing (OIDC) avec des stratégies pour les fichiers de workflow web et mobile ; configurez le secret de dépôt `NUGET_USER` avec votre nom d'utilisateur nuget.org et l'environnement `mcp-registry-publish` avec des règles protégées de version/tag (et, recommandé, un réviseur obligatoire). La tâche utilise également GitHub OIDC pour `mcp-publisher` ; l'identité de publication doit être autorisée pour l'espace de noms `io.github.AxaFrance`. Aucune clé API NuGet de longue durée n'est stockée.

## OpenCode

Skills : copiez `plugins/<name>/skills/*` vers `.agents/skills/` (projet, également détecté par Codex/Cursor) ou `~/.config/opencode/skills/`. Serveur dans `opencode.json` :

```json
{ "$schema": "https://opencode.ai/config.json",
  "mcp": { "webengine-web": { "type": "local",
    "command": ["dnx", "AxaFrance.WebEngine.Mcp", "--profile", "web", "--transport", "stdio"],
    "enabled": true } } }
```

(OpenCode v2 imbrique les serveurs sous `mcp.servers` ; consultez la documentation de votre version.)

## Cursor

Skills de projet dans `.cursor/skills/` (global : `~/.cursor/skills/`), serveur dans `.cursor/mcp.json` avec la même commande stdio que ci-dessus.

## Dépannage

- **Aucun outil / connexion confuse** : un simple `dotnet run` affiche une bannière de lancement sur stdout, ce qui perturbe le stdio de MCP. Utilisez `dnx`, `dotnet tool`, un exécutable publié ou `dotnet exec <dll>`.
- **`dnx` ne résout pas le package** : vérifiez l'accès au flux/réseau et que le SDK .NET 10 est installé ; `AxaFrance.WebEngine.Mcp` 1.0.2 est sur NuGet. Si nécessaire, utilisez la solution de repli par compilation locale du README du plugin.
- **La session mobile échoue** : démarrez d'abord le serveur Appium et vérifiez `appsettings.json` (`Appium:DefaultServerUrl`).
- **Les deux ensembles d'outils se télescopent** (`StartSession` à deux reprises) : n'exposez jamais les deux profils dans un même processus ; utilisez `--profile web|mobile`.
- **Clic intercepté / références obsolètes** : il s'agit d'un comportement de la page, et non d'un problème d'installation — le fichier `references/blockers.md` des skills (cookies, fenêtres modales, re-rendus SPA) décrit le protocole à suivre.
