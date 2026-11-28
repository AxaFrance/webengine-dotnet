# CLI WebEngine et daemon local

La CLI WebEngine offre une voie d'intégration sans MCP pour les organisations dans lesquelles les serveurs MCP ne sont pas autorisés. Un agent appelle l'outil .NET `webengine` via un skill. Chaque commande est un processus client de courte durée, tandis qu'un daemon local gère les drivers des navigateurs et maintient les sessions actives entre les commandes.

## Architecture

```text
Agent skill
  -> webengine CLI process
  -> local named-pipe protocol
  -> webengine daemon process
  -> Selenium WebDriver
  -> browser
```

Le package de la CLI est `AxaFrance.WebEngine.Cli` et expose la commande `webengine`. Le même exécutable sert de client et de `webengine daemon run`, ce qui garantit l'alignement des versions du protocole entre le client et le daemon. Le daemon est strictement local et utilise un canal nommé (named pipe) propre à l'utilisateur par défaut. Utilisez `--pipe` pour isoler les instances de développement ou de test.

La CLI ne contient pas de manifeste MCP. Le serveur MCP existant reste une voie de distribution distincte.

## Installation

Le package d'outil standard cible `net10.0` et nécessite le **SDK .NET 10 version 10.0.100 ou ultérieure**. Les installations modernes de Windows n'incluent pas ce SDK par défaut.

```powershell
dotnet tool install --global AxaFrance.WebEngine.Cli
```

N'ajoutez `--prerelease` que lorsque le package stable est absent des flux NuGet configurés. Le skill de l'agent nécessite la CLI version 3.26.282 ou ultérieure (le package utilise des builds `major.YY.dayOfYear.revision` ; les builds ultérieurs du même jour de l'année répondent donc également à cette exigence) : il réutilise une installation conforme, ou exécute sinon `dotnet tool update --global AxaFrance.WebEngine.Cli` avant de vérifier la version signalée.

Les sessions de navigateur utilisent Edge par défaut et prennent également en charge Chrome et Firefox. Selenium Manager résout le WebDriver correspondant lors de l'ouverture du navigateur. Le premier lancement du navigateur peut donc nécessiter un accès réseau pour obtenir un driver.

## Cycle de vie du daemon

Le daemon gère les sessions de navigateur. Une commande web démarre automatiquement le daemon s'il n'est pas déjà en cours d'exécution, et toutes les commandes suivantes le réutilisent : un flux de travail n'a donc jamais besoin d'une étape de démarrage explicite :

```text
webengine -c "web session open"
```

Le daemon s'arrête de lui-même après une période d'inactivité (15 minutes par défaut) sans session ouverte. Définissez la variable d'environnement `WEBENGINE_DAEMON_IDLE_MINUTES` pour ajuster le délai, ou `0` pour le désactiver. `daemon start`, `daemon status` et `daemon stop` restent disponibles pour le contrôler explicitement :

```text
webengine -c "daemon status"
webengine -c "daemon start"
webengine -c "daemon stop"
```

Chaque commande est un processus de courte durée. Exécutez une commande par appel de shell avec `-c` (les sous-commandes directes équivalentes fonctionnent également) :

```text
webengine -c "web session open"
webengine -c "web navigate --session <id> --url https://example.test"
webengine -c "web wait --session <id> --text "Ready""
webengine -c "web inspect --session <id>"
webengine -c "web click --session <id> --ref ref=3"
webengine -c "web session close --session <id>"
```

Un échec de commande est renvoyé sous forme d'erreur structurée avec un code de sortie non nul. Aucune commande ne maintenant un processus ouvert, une commande ayant expiré ne met jamais fin au navigateur : le daemon conserve la session et la commande suivante reprend.

La commande `webengine` par défaut démarre un shell interactif et `webengine --json` un shell JSON-lines sans invite. Envoyez une commande par ligne d'entrée et lisez une ligne de réponse JSON avant d'envoyer la suivante. Ces shells sont utiles pour le débogage interactif, mais les environnements d'agent qui ne peuvent pas conserver un handle de processus entre les appels d'outils doivent utiliser `-c` à la place. Les sous-commandes directes restent disponibles pour compatibilité. Les diagnostics sont écrits dans `stderr`, et une déconnexion brutale du client ne met pas fin au daemon.

## Sessions Web

Ouvrez une session explicite et conservez l'ID renvoyé pour les commandes suivantes :

```text
web session open
web session list
```

Naviguer et inspecter :

```text
web navigate --session <id> --url https://example.test
web inspect --session <id>
web html --session <id>
```

`web inspect` renvoie les contrôles de formulaire visibles, les liens, les boutons, les rôles ARIA et des références telles que `ref=3`. Les références ne sont valables que pour l'état du DOM inspecté et sont invalidées après une navigation ou une action.

Agir sur la dernière inspection :

```text
web click --session <id> --ref ref=3
web type --session <id> --selector '#query' --text 'example'
web type --session <id> --selector '#notes' --text-file .\notes.txt
web key --session <id> --selector '#query' --key Enter
web select --session <id> --selector '#country' --text 'France'
web actions --session <id>
```

La session de navigateur par défaut est visible, pour l'observation, la création de tests et le débogage des locateurs. Ajoutez `--headless` pour les sessions CI/CD ou cloud/distantes sans affichage de bureau. Ne basculez pas silencieusement un flux d'observation en mode headless.

Utilisez `web wait` pour les routes SPA, le texte visible ou les sélecteurs CSS qui prouvent qu'un état asynchrone de la page est prêt. Cela évite les attentes arbitraires :

```text
web wait --session <id> --url /userstory/TQSI-3457
web wait --session <id> --text "Test Cases"
web wait --session <id> --selector "[role='alert']"
```

Chaque action réussie enregistre la balise réelle de l'élément et les attributs stables disponibles dans le journal d'actions de la session. Il est ainsi possible de vérifier quels contrôles ont été sollicités sans s'appuyer sur des locateurs supposés.

Les métadonnées d'inspection sont collectées en une seule snapshot côté navigateur, plutôt que par des appels WebDriver distincts pour chaque attribut de chaque candidat. Les actions utilisant une référence réutilisent les métadonnées de la dernière inspection. Utilisez `--limit` lorsqu'une page contient de nombreux contrôles et que le flux de travail ne nécessite que la première partie pertinente de l'inspection.

Les actions sur les éléments utilisent les mêmes concepts de locateur natifs que WebEngine : `--ref`, `--id`, `--name`, `--tag`, `--element-text`, `--link-text`, `--class`, `--aria-label`, `--xpath`, `--selector`, et `--index`.
Les cases à cocher et les boutons radio utilisent `web check` et `web uncheck` ; les contrôles `<select>` natifs utilisent `web select` avec le texte visible ou la valeur de l'option.

`web type` nécessite exactement l'une des options `--text`, `--text-file` ou `--stdin`. `--text-file` lit du texte UTF-8 ; le contenu du fichier et celui de l'entrée standard sont envoyés comme une seule valeur, en préservant les caractères CR/LF intégrés sans placer le contenu dans la ligne de commande du daemon. Ces modes ne contournent pas le journal d'actions : seuls les champs de mot de passe reconnus sont masqués. Utilisez `web key --key Enter` ou une autre touche nommée prise en charge lorsqu'un formulaire nécessite une frappe de touche intentionnelle ; un saut de ligne dans un champ monoligne n'est pas une commande équivalente.
Dans le shell persistant, utilisez `--text-file` pour les valeurs multilignes, car l'entrée standard est le canal de commande. Réservez `--stdin` aux commandes directes ponctuelles et à la forme `-c`, où l'entrée standard est dédiée au texte.

Fermez les sessions explicitement :

```text
web session close --session <id>
```

## Protocole et limites opérationnelles

La CLI et le daemon échangent du JSON délimité par des retours à la ligne via le canal nommé local. Le protocole comprend actuellement :

| Commande | Objectif |
|---|---|
| `daemon.ping` | Renvoyer l'état du protocole et du processus |
| `daemon.shutdown` | Arrêter le daemon |
| `web.session.open` | Créer une session Edge, Chrome ou Firefox |
| `web.session.list` | Lister les sessions actives |
| `web.session.close` | Terminer une session de navigateur |
| `web.navigate` | Naviguer dans une session existante |
| `web.inspect` | Renvoyer les éléments visibles sur lesquels il est possible d'agir |
| `web.html` | Renvoyer le code source de la page de façon limitée |
| `web.click` | Cliquer sur une référence inspectée ou un sélecteur CSS |
| `web.type` | Saisir du texte dans une référence inspectée ou un sélecteur CSS |
| `web.key` | Envoyer une touche nommée prise en charge à une référence inspectée ou un sélecteur CSS |
| `web.select` | Sélectionner une option `<select>` native |
| `web.check` | Cocher une case à cocher ou un bouton radio |
| `web.uncheck` | Décocher une case à cocher |
| `web.wait` | Attendre une URL, un texte visible ou une condition de sélecteur CSS |
| `web.actions` | Renvoyer le journal d'actions de la session |
| `mobile.session.open` / `list` / `close` | Gérer les sessions Appium |
| `mobile.inspect` / `mobile.source` | Renvoyer une snapshot compacte ou le XML brut |
| `mobile.tap` / `type` / `clear` / `long-press` / `wait` / `text` | Actions sur les éléments |
| `mobile.swipe` / `hide-keyboard` / `back` | Gestes et navigation |
| `mobile.lock` / `unlock` / `is-locked` / `orientation` / `rotate` | État de l'appareil |
| `mobile.screenshot` | Enregistrer une screenshot et renvoyer les métadonnées de dimensions |

Les erreurs utilisent des codes stables lisibles par machine, tels que `daemon_not_running`, `session_not_found`, `inspection_required`, `element_not_found` et `web_driver_error`.

Le daemon est volontairement limité au local. Maintenez les sessions de navigateur et l'accès au canal nommé dans le périmètre de l'utilisateur courant. Ne placez pas de mots de passe, jetons, clés de chiffrement, données de paiement ou données personnelles réelles dans les arguments de ligne de commande ni dans les journaux d'actions. Les flux exploratoires doivent s'arrêter avant toute soumission irréversible.

## Sessions mobiles

Le même daemon pilote également Appium. Installez le serveur Appium 2/3 avec le driver UiAutomator2 (Android) ou XCUITest (iOS) avant d'ouvrir une session :

```text
webengine -c "mobile session open --platform Android --device emulator-5554 --app C:\path\app.apk"
webengine -c "mobile inspect --session <id>"
webengine -c "mobile tap --session <id> --accessibility-id login_button"
webengine -c "mobile screenshot --session <id> --output screen.png"
webengine -c "mobile session close --session <id>"
```

Les commandes d'état de l'appareil incluent `mobile lock`, `mobile unlock`, `mobile is-locked`, `mobile orientation` et `mobile rotate --orientation Portrait|Landscape`. Le déverrouillage Android accepte un code PIN chiffré via `--pin-secure <encrypted>` (produit par `Encrypter.Encrypt`, selon le même modèle que `SetSecure` pour le Web), ou lit `WEBENGINE_DEVICE_PIN` dans l'environnement. Si la valeur chiffrée a été produite avec la clé de chiffrement du framework, définissez `WEBENGINE_ENCRYPTION_KEY` sur cette clé dans l'environnement afin que l'outil puisse la déchiffrer. Ne transmettez jamais un code PIN en clair ; l'agent doit demander à l'utilisateur de le chiffrer ou de le définir plutôt que de le deviner.

### Fournisseurs cloud

`mobile session open --cloud-provider browserstack|perfecto` ajoute les capacités propres au fournisseur. La détection du fournisseur à partir de `--appium-url` fonctionne également. Des capacités supplémentaires non secrètes peuvent être fournies au format JSON :

```text
webengine -c "mobile session open --platform Android --device 'Google Pixel 7' --app bs://abc123 --cloud-provider browserstack --appium-url https://hub.browserstack.com/wd/hub --capabilities '{\"projectName\":\"WebEngine\",\"buildName\":\"Smoke\"}'"
```

Les identifiants sont lus **uniquement** depuis les variables d'environnement, jamais depuis les arguments de la CLI ni depuis `--capabilities` :

| Fournisseur | Variables d'environnement |
|---|---|
| BrowserStack | `BROWSERSTACK_USERNAME`, `BROWSERSTACK_ACCESS_KEY` (fallback : `WEBENGINE_CLOUD_USERNAME`, `WEBENGINE_CLOUD_ACCESS_KEY`) |
| Perfecto | `PERFECTO_TOKEN` (fallback : `WEBENGINE_CLOUD_TOKEN`) |

Si une variable est absente, la CLI renvoie `cloud_credentials_missing`. Un agent doit demander à l'utilisateur de définir la variable plutôt que de lui demander de coller un secret dans la conversation.

## Vérification avant la mise en paquet

Exécutez les tests de fumée sur émulateur local avec une CLI et un serveur MCP compilés :

```powershell
pwsh -File scripts/smoke-cli-mobile.ps1
pwsh -File scripts/smoke-mcp-mobile.ps1
```

Ils couvrent le cycle de vie des sessions, les locateurs, les gestes, les screenshots et les outils MCP via JSON-RPC sur stdio, en utilisant `src/WebEngine.Test/TestData/ApiDemos-debug.apk`.
