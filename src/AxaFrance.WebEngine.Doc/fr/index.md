# AxaFrance WebEngine Framework

**Langue / Language :** [🇬🇧 English](../index.html) | [🇫🇷 Français](index.html)

<a href="https://github.com/AxaFrance/webengine-dotnet"><img src="images/open-source.svg" alt="Open Source sur GitHub" width="140" /></a>

Un framework d'automatisation de tests (TAF) est un ensemble de directives et de bibliothèques permettant de créer et de concevoir des cas de test.
C'est une composante conceptuelle des tests automatisés qui fournit des fonctionnalités courantes et des bonnes pratiques, aidant les ingénieurs en automatisation de tests à construire des solutions d'automatisation de tests (TAS) fiables, maintenables et bien structurées.

Le framework AxaFrance WebEngine facilite la création de solutions d'automatisation de tests très efficaces pour les tests **Web**, **Web mobile** et **application mobile**.

Développé par la Test Guild d'AXA France, disponible en **.NET** et en **Java**, et utilisé dans une douzaine de projets d'automatisation de tests au sein d'AXA France. Nous avons décidé d'ouvrir ce framework en source afin de partager notre expertise en automatisation des tests avec la communauté et d'améliorer ensemble la qualité logicielle 😉.

## Pourquoi le framework WebEngine ?

WebEngine résout les problèmes courants rencontrés dans les projets d'automatisation de tests en intégrant les bonnes pratiques directement dans le framework, afin que chaque équipe en bénéficie automatiquement.

* **Web, Web mobile et applications mobiles natives** - Selenium prend en charge les navigateurs de bureau et mobiles, Appium les applications Android et iOS, avec un modèle commun de locateurs et d'actions sécurisées.
* **Fini les casse-têtes liés à la gestion des drivers** - BrowserFactory détecte la version du navigateur installé et télécharge automatiquement le WebDriver correspondant.
* **Identification résiliente des éléments** - WebElementDescription vous permet de combiner plusieurs locateurs (Id, Name, CSS, XPath, attributs HTML personnalisés).
* **Synchronisation intégrée** - Chaque action sur un élément dispose d'une boucle de nouvelle tentative automatique. Les StaleElementReferenceException et les problèmes de temporisation sont gérés par le framework, et non par des Thread.Sleep() dans votre code.
* **Page Object Model par conception** - PageModel sépare clairement les descriptions des éléments de la logique de test.
* **Gestion sécurisée des identifiants** - SetSecure déchiffre et saisit les mots de passe à la volée.
* **Externalisation des données de test** - Ajoutez de nouveaux cas de test et changez d'environnement sans modifier le code.
* **Serveur MCP et CLI pour les agents** - Le serveur MCP expose les applications Web (Selenium) et mobiles (Appium) à GitHub Copilot et à d'autres agents de codage via deux profils distincts. Le plugin CLI ne nécessite aucun serveur MCP et pilote **à la fois** le Web et le mobile depuis un seul daemon.
* **Observations neutres vis-à-vis de la stack** - Le CLI et le MCP renvoient des balises HTML neutres, des attributs stables, des noms accessibles, des rôles et des valeurs (ainsi que des snapshots d'accessibilité natifs sur mobile), et non des objets propres au framework. Les agents peuvent ainsi générer du code dans n'importe quelle stack : Playwright+TS, Selenium, WebEngine C# ou la vôtre.
* **Multiplateforme avec une seule API** - Le même BrowserFactory fonctionne sous Windows, macOS, Android et iOS.
* **Rapports de test graphiques** - Report Viewer fournit une vue synthétique et un détail par étape.
* **Open Source** - Gratuit à utiliser. Les contributions sont les bienvenues !

Pour une explication détaillée de chaque pratique intégrée, consultez [Les bonnes pratiques du framework WebEngine](articles/best-practices.md).

<style>
table {
	text-align: center
}

td, th, tr {
   border: none!important;
   text-align: center
}
</style>


## Pour commencer
* Introduction : Explique les concepts courants du framework.
* Référence API : Décrit chaque classe, méthode et propriété.
* Tutoriels : Suivez des tutoriels pas à pas pour construire votre première solution d'automatisation de tests selon différentes approches.

| <img src="images/info.svg" alt="Introduction" width="72" style="text-align: center" />|<img src="images/net_core.svg" alt=".NET API Reference" width="72" style="text-align: center" />| <img src="images/java.svg" alt="JAVA API Reference" width="72" style="text-align: center" />|<img src="images/build.svg" alt="Tutoriels" width="72" style="text-align: center" />| <img src="images/cli.svg" alt="CLI" width="72" style="text-align: center" />| <img src="images/mcp.svg" alt="MCP" width="72" style="text-align: center" />|
|--------------|--------------|--------------|--------------|--------------|--------------|
| [Introduction](articles/intro.md) | [Référence API<br />.NET](<xref:AxaFrance.WebEngine>) | <a href="api_java/toc.html">Référence API<br />JAVA</a> | [Tutoriels &<br />Exemples](tutorials/intro.md) | [CLI](articles/webengine-cli.md) | [Plugins MCP](articles/mcp-plugins.md) |

## Utiliser la dernière version
Le framework est distribué via des gestionnaires de paquets : NuGet pour la version .NET et Maven pour la version Java.


## Nous contacter
N'hésitez pas à nous contacter si vous souhaitez adopter le framework, signaler des bugs ou proposer des idées d'amélioration.

### Dépôt du projet .NET et des composants partagés :
+ https://github.com/AxaFrance/webengine-dotnet
+ Contributeur principal : Huaxing YUAN [<img src="images/linked-in.svg" width="16" />](https://www.linkedin.com/in/huaxing-yuan/) [<img src="images/github.svg" width="16" />](https://github.com/huaxing-yuan) [<img src="images/twitter.svg" width="16" />](https://twitter.com/huaxing_yuan)

### Dépôt du projet Java :
+ https://github.com/AxaFrance/webengine-java
    + Contributeur principal : Joseph ARUL [<img src="images/github.svg" width="16" />](https://github.com/josepharul82),
    Jean-Prince DOTOU-SEGLA [<img src="images/github.svg" width="16" />](https://github.com/JeanPrince),


