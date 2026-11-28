# Introduction au framework WebEngine

WebEngine est un framework d'automatisation de tests (TAF) qui facilite la création de solutions d'automatisation de tests fiables et maintenables pour les tests **Web**, **Mobile Web** et **Mobile App**.
Le framework est construit sur Selenium et Appium, qu'il étend avec des approches standardisées, des bonnes pratiques intégrées et des outils prêts à l'emploi, afin que votre équipe puisse se concentrer sur la logique des tests plutôt que sur les aspects techniques du framework.

Les tests créés avec WebEngine peuvent s'exécuter localement, sur un Selenium Grid distant, ou être intégrés dans tout pipeline d'intégration continue / livraison continue.

## Pourquoi WebEngine plutôt que Selenium seul ?

Selenium et Appium sont d'excellentes bibliothèques de bas niveau, mais les utiliser seuls signifie que chaque équipe doit résoudre les mêmes problèmes d'infrastructure à partir de zéro.
WebEngine résout ces problèmes une fois pour toutes :

| Problème avec Selenium / Appium seuls | Solution WebEngine |
|---|---|
| Téléchargement manuel du WebDriver et alignement des versions | `BrowserFactory` détecte la version du navigateur et récupère automatiquement le driver correspondant |
| `StaleElementReferenceException` / problèmes de synchronisation | Chaque action sur un élément intègre une **boucle de nouvelle tentative synchronisée** |
| Identification fragile des éléments avec un seul localisateur | `WebElementDescription` prend en charge **plusieurs localisateurs combinés** |
| Mots de passe en texte clair dans les scripts ou les fichiers de données | `SetSecure` + `Encrypter` — texte chiffré stocké, déchiffré à la volée |
| Données de test dupliquées dans les scripts de test | Externalisation dans Excel, changement d'environnement sans modifier le code |
| Aucune convention de structure — intégration difficile des nouveaux venus | Structure de projet recommandée appliquée par les instructions Copilot |
| Selenium / Appium inaccessibles aux outils d'IA | Le **serveur MCP** expose le contrôle du navigateur en direct à GitHub Copilot et à d'autres assistants IA |

Pour une explication détaillée de chaque pratique, consultez [Bonnes pratiques du framework WebEngine](best-practices.md).

## Composants du framework

WebEngine se compose de **7 composants**. N'installez que ce dont vous avez besoin.

* `WebEngine Base Library` (`AxaFrance.WebEngine`) : structures de données essentielles — suites de tests, cas de test, étapes de test, données de test, variables d'environnement et rapports de test. Requis par tous les autres composants.
* `WebEngine Web` (`AxaFrance.WebEngine.Web`) : gestion du WebDriver Selenium, identification des éléments Web, modèles de page (Page Models) et utilitaires de navigateur pour les navigateurs de bureau et mobiles.
* `WebEngine MobileApp` (`AxaFrance.WebEngine.MobileApp`) : gestion du WebDriver Appium, identification des éléments d'application (App Element) et connexion aux appareils pour les applications natives Android et iOS.
* `WebEngine MCP` (`AxaFrance.WebEngine.Mcp`) : un serveur MCP (Model Context Protocol) qui expose les fonctionnalités de Selenium et Appium en direct aux assistants IA tels que GitHub Copilot, permettant une automatisation des navigateurs et des appareils pilotée par l'IA.
* `Excel Add-in` (`AxaFrance.WebEngine.ExcelAddin`) : un complément Excel-DNA permettant de gérer les données de test et de lancer des exécutions de tests pilotées par les données directement depuis les feuilles de calcul Excel.
* `Test Runner` (`WebRunner`) : l'exécutable en ligne de commande permettant d'exécuter des tests automatisés avec une configuration donnée. Il produit un rapport XML structuré exploitable par Report Viewer.
* `Report Viewer` : une visionneuse graphique des rapports de test — vue synthétique et trace détaillée par étape dans un seul outil.

![Webengine Architecture](../images/webengine-architecture.png)

> [!NOTE]
> L'état de développement actuel et les actions prises en charge par composant sont listés dans [État de développement](dev-status.md).

## Installation

Choisissez les packages correspondant à votre scénario. Tous les packages sont disponibles sur NuGet (.NET) et Maven (Java).

| Scénario | Packages requis |
|---|---|
| Tests Web — toutes approches | `AxaFrance.WebEngine` + `AxaFrance.WebEngine.Web` |
| Tests sur navigateur mobile | ci-dessus + serveur Appium ou Selenium Grid |
| Tests d'applications natives Android / iOS | `AxaFrance.WebEngine` + `AxaFrance.WebEngine.MobileApp` |
| Exécution Keyword-Driven ou Data-Driven | ci-dessus + `AxaFrance.WebEngine.Runner` (WebRunner) |
| Consultation locale des rapports | + `AxaFrance.WebEngine.ReportViewer` |
| Automatisation assistée par IA via MCP | + `AxaFrance.WebEngine.Mcp` |

### Exemple : approche Keyword-Driven pour une application Web
```
AxaFrance.WebEngine
AxaFrance.WebEngine.Web
AxaFrance.WebEngine.Runner   ← for test execution via WebRunner
```

### Exemple : tests unitaires pour une application native iOS
```
AxaFrance.WebEngine
AxaFrance.WebEngine.MobileApp
```
Le lanceur de tests est fourni par le framework de tests unitaires que vous choisissez (NUnit, MSTest, XUnit, JUnit).

### Exemple : Gherkin / BDD pour une application Web
```
AxaFrance.WebEngine
AxaFrance.WebEngine.Web
```
Le lanceur est fourni par votre framework Gherkin (SpecFlow, Cucumber).

## Extension

Si vous devez automatiser une application à laquelle Selenium ne peut pas accéder, vous pouvez créer une extension sur la base de `WebEngine Base Library`.
Votre extension hérite de la même structure de tests, de la même gestion des données et des mêmes rapports, tout en utilisant un driver sous-jacent différent.

Par exemple, certaines équipes d'AXA utilisent *MicroFocus UFT Developer* aux côtés de WebEngine.

## Pour aller plus loin

| Sujet | Où |
|---|---|
| Explication des bonnes pratiques intégrées | [Bonnes pratiques](best-practices.md) |
| Navigateurs, plateformes et actions pris en charge | [État de développement](dev-status.md) |
| Référence du fichier de configuration | [Configuration des tests (appsettings.json)](appsettings.md) |
| Intégration de GitHub Copilot | [Utiliser GitHub Copilot avec WebEngine](github-copilot.md) |
| Intégration CI/CD | [Tutoriels → CI/CD](../tutorials/ci-cd.md) |
