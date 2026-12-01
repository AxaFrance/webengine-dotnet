# Plugins WebEngine MCP pour les agents de codage

WebEngine fournit trois plugins qui transforment tout agent de codage compatible en opérateur de navigateur/appareil : l'agent observe l'application en direct, interagit avec elle, puis génère du code d'interface dans votre stack (Playwright+TS, Selenium, WebEngine C#).

| Plugin | Profil | Outils | Skills |
|---|---|---|---|
| `plugins/webengine-web` | `--profile web` (Selenium) | 29 | `webengine-web`, `webengine-scaffold` |
| `plugins/webengine-mobile` | `--profile mobile` (Appium) | 28 | `webengine-mobile`, `webengine-scaffold` |
| `plugins/webengine-cli` | démon `webengine` local (sans MCP) | commandes CLI Web/Appium | `webengine-cli` |

Les deux plugins MCP partagent le même binaire de serveur (`AxaFrance.WebEngine.Mcp`, commande `webengine-mcp`) et proposent deux formats de conditionnement dans le même dossier : Agent Plugins 1.0 (`plugin.json` + `mcp.json`) pour VS Code/Copilot, et `.codex-plugin/plugin.json` + `.mcp.json` pour Codex. Le plugin CLI ne contient qu'un skill et un manifeste Agent Plugins 1.0 / Codex ; il ne nécessite aucune configuration MCP.

## Lequel utiliser ?

| | CLI (`webengine-cli`) | MCP Web (`--profile web`) | MCP Mobile (`--profile mobile`) |
|---|---|---|---|
| Automatisation Web | Oui — `webengine -c "web ..."` | Oui — 29 outils Selenium | Non |
| Automatisation mobile | Oui — `webengine -c "mobile ..."` | Non | Oui — 28 outils Appium |
| Outils MCP exposés | Aucun (aucun serveur MCP) | 29 | 28 |
| Modèle de session | Le démon local gère les sessions ; chaque commande est un client de courte durée | session MCP stdio | session MCP stdio |
| Idéal pour | Les organisations qui interdisent MCP, les agents scriptés ou le pilotage du Web **et** du mobile depuis un seul CLI | Observation, interaction et génération de code agentiques dans le navigateur | Observation, interaction et génération de code agentiques sur l'appareil |
| Modèle de localisateur / d'action | Descripteurs partagés du noyau | Descripteurs partagés du noyau | Descripteurs partagés du noyau |
| Secrets | Identifiants cloud et codes PIN uniquement depuis les variables d'environnement | Identique | Identique |

Le plugin CLI peut piloter **à la fois** les sessions Web et mobiles. Le serveur MCP est divisé en deux profils, car exposer les deux ensembles d'outils dans un même processus provoque des collisions de noms entre les outils Selenium et Appium. Les trois adaptateurs associent les localisateurs aux mêmes descripteurs du noyau `WebElementDescription` / `AppElementDescription` via `AxaFrance.WebEngine.Automation`, de sorte que la sémantique des localisateurs et les nouvelles tentatives des actions sécurisées correspondent aux objets de page C# générés.

## Manifestes de place de marché et import dans le harnais

| Harnais | Étape d'import |
|---|---|
| GitHub Copilot CLI | `copilot plugin marketplace add AxaFrance/webengine-dotnet`, puis `copilot plugin install <name>@webengine-plugins` |
| GitHub Copilot (VS Code) | Aucune commande de place de marché : exécutez `Chat: Install Plugin From Source` avec `AxaFrance/webengine-dotnet` ou une source directe `AxaFrance/webengine-dotnet:plugins/<name>`. Le catalogue Copilot est `.github/plugin/marketplace.json`. |
| Codex CLI / IDE / desktop | `codex plugin marketplace add AxaFrance/webengine-dotnet --sparse .agents/plugins`, puis installez depuis le répertoire des plugins (place de marché : WebEngine Plugins). Son catalogue est `.agents/plugins/marketplace.json`. |
| OpenCode, Claude Code, Cursor | Aucun importateur de place de marché : copiez `plugins/<name>/skills/*` dans le dossier de skills du harnais et enregistrez le serveur MCP manuellement. Le plugin CLI ne nécessite que le skill. |

Les deux places de marché répertorient les trois plugins. Le registre MCP conserve deux entrées de serveur distinctes (`io.github.AxaFrance/webengine-mcp` et `io.github.AxaFrance/webengine-mcp-mobile`) afin d'éviter les collisions de noms d'outils.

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
