# Bonnes pratiques du framework WebEngine

Un objectif clé du framework WebEngine est d'intégrer les bonnes pratiques directement dans le framework, plutôt que de les laisser sous forme de recommandations distinctes que les équipes pourraient ou non suivre.
Cet article explique chaque pratique, son importance et la manière exacte dont le framework la met en œuvre, afin que vous en bénéficiiez automatiquement.

## 1. Gestion automatique du WebDriver

**Problème avec Selenium seul :** chaque développeur doit télécharger manuellement le ChromeDriver, EdgeDriver ou GeckoDriver correspondant à la version installée de son navigateur.
Lorsqu'un navigateur se met à jour automatiquement, les tests échouent jusqu'à ce que le driver correspondant soit également mis à jour. Dans une équipe, cela crée des frictions et des incohérences.

**La solution de WebEngine :** <xref:AxaFrance.WebEngine.Web.BrowserFactory.GetDriver(AxaFrance.WebEngine.Platform,AxaFrance.WebEngine.BrowserType)> gère tout automatiquement.

```csharp
// One line — no driver download, no version tracking.
var driver = BrowserFactory.GetDriver(Platform.Windows, BrowserType.ChromiumEdge);
```

À l'exécution, la fabrique :
1. Détecte la version du navigateur installée sur la machine.
2. Télécharge le driver correspondant depuis le dépôt officiel s'il n'est pas déjà en cache.
3. Initialise et renvoie un `WebDriver` prêt à l'emploi.

> [!TIP]
> La même API `BrowserFactory` fonctionne avec les navigateurs de bureau (Windows, macOS), les navigateurs mobiles (Android Chrome, iOS Safari) et les Selenium Grids dans le cloud — votre code de test ne change jamais.

---

## 2. Identification robuste des éléments avec plusieurs localisateurs

**Problème avec Selenium seul :** un seul localisateur (par exemple un XPath) est fragile. Les moindres modifications du HTML cassent les tests et le coût de maintenance augmente rapidement.

**La solution de WebEngine :** <xref:AxaFrance.WebEngine.Web.WebElementDescription> vous permet de combiner plusieurs localisateurs indépendants. Le framework filtre le DOM selon chaque propriété tour à tour, afin que les éléments soient identifiés plus précisément et résistent aux modifications partielles du HTML.

```csharp
// Identify by TagName AND ClassName — both must match.
var panel = new WebElementDescription(driver)
{
    TagName = "div",
    ClassName = "summary-panel"
};

// Identify using a non-standard HTML attribute (common in JS frameworks).
var customButton = new WebElementDescription(driver)
{
    Attributes = new HtmlAttribute[]
    {
        new HtmlAttribute("data-action", "submit")
    }
};
```

> [!NOTE]
> Vous pouvez utiliser toute combinaison de `Id`, `Name`, `TagName`, `ClassName`, `CssSelector`, `XPath`, `InnerText`, `LinkText` et `Attributes` dans une seule description.
> Plus vous fournissez de localisateurs, plus l'élément sera identifié avec précision et robustesse.

---

## 3. Nouvelle tentative et synchronisation intégrées

**Problème avec Selenium seul :** les applications Web modernes mettent à jour le DOM de façon asynchrone. Sans attentes explicites ni logique de nouvelle tentative, les tests lèvent `StaleElementReferenceException` ou `NoSuchElementException` lorsque la page est encore en cours de chargement ou que JavaScript est encore en cours d'exécution.
Les développeurs ajoutent généralement des appels à `Thread.Sleep()` ou des chaînes complexes de `WebDriverWait`, ce qui est fragile et lent.

**La solution de WebEngine :** chaque action sur un `WebElementDescription` est enveloppée dans une **boucle de nouvelle tentative synchronisée**. Si l'action échoue parce que le DOM est en cours de mise à jour, le framework réessaie automatiquement jusqu'à ce que l'élément soit stable ou que le délai d'attente configurable expire.

Cela signifie que :

```csharp
// No Thread.Sleep(), no WebDriverWait — the framework handles it.
page.NextButton.Click();

// Waits until the title element exists (e.g. after a page navigation).
Assert.IsTrue(page.Page2Title.Exists());
```

Consultez la liste complète des actions synchronisées dans [État de développement](dev-status.md).

> [!IMPORTANT]
> Le motif de nouvelle tentative est transparent. Vous écrivez une logique de test claire et linéaire, et le framework absorbe la complexité liée aux délais.

---

## 4. Motif Page Model (séparation des préoccupations)

**Problème avec Selenium seul :** les localisateurs intégrés directement dans les méthodes de test sont impossibles à réutiliser. Lorsque l'interface utilisateur change, vous devez rechercher et mettre à jour chaque test qui utilise cet élément.

**La solution de WebEngine :** WebEngine formalise le motif **Page Object Model** via <xref:AxaFrance.WebEngine.Web.PageModel>. Chaque page ou écran est représenté par une classe. Les descriptions des éléments se trouvent dans le modèle de page ; la logique de test se trouve dans les actions ou les cas de test.

```csharp
// Page model class — all element descriptions in one place.
public class LoginPage : PageModel
{
    public LoginPage(WebDriver driver) : base(driver) { }

    public WebElementDescription Username = new WebElementDescription
    {
        Id = "username"
    };
    public WebElementDescription Password = new WebElementDescription
    {
        Id = "password"
    };
    public WebElementDescription LoginButton = new WebElementDescription
    {
        TagName = "button",
        InnerText = "Login"
    };
}

// Test script — reads like a specification, no locators in sight.
var page = new LoginPage(driver);
page.Username.SetValue("admin@example.com");
page.Password.SetSecure(encryptedPassword);
page.LoginButton.Click();
```

Avantages :
- Une modification de l'interface utilisateur ne nécessite de mettre à jour que le modèle de page, et non chaque test utilisant l'élément.
- Les scripts de test sont lisibles par des non-développeurs (analystes QA, utilisateurs métier).
- Les modèles de page sont réutilisés dans les approches Linear Scripting, Gherkin, Keyword-Driven et Data-Driven.

Pour des conseils détaillés, consultez [Organiser les éléments d'interface avec PageModel](../tutorials/page-model.md).

---

## 5. Gestion sécurisée des identifiants

**Problème avec Selenium / les frameworks de test seuls :** les mots de passe sont souvent stockés en texte clair dans les scripts de test ou les fichiers de données de test — un risque de sécurité, notamment pour les dépôts et les pipelines CI/CD.

**La solution de WebEngine :** le framework fournit un chiffrement intégré et une méthode `SetSecure` qui déchiffre et saisit le mot de passe à la volée, de sorte que la valeur en clair n'apparaît jamais dans le code source, les journaux ou les données de test.

```csharp
// Encrypt once (e.g. from command line: WebRunner.exe -encrypt mypassword)
// Then store the cipher text in your test data or appsettings.json.

var passwordBox = new WebElementDescription(driver) { Id = "password" };
passwordBox.SetSecure("Iw6buAX7oY97dbk/w3gXLA=="); // decrypts internally, never logged
```

Règles clés appliquées par le framework :
- `SetSecure` **ne fonctionne que sur les éléments `<input type="password">`**. L'appeler sur tout autre élément lève une exception, évitant toute exposition accidentelle.
- La clé de déchiffrement peut être fournie à l'exécution via le paramètre `-encryptionKey`, ce qui permet de la tenir entièrement à l'écart du contrôle de source.

Consultez [Mots de passe sécurisés](../tutorials/secure-password.md) pour le guide complet.

---

## 6. Externalisation des données de test

**Problème avec Selenium seul :** les données de test intégrées dans le script de test ne sont pas réutilisables. Ajouter un nouveau cas de test signifie dupliquer du code. La couverture ne peut pas croître sans modifier les scripts.

**La solution de WebEngine :** le framework sépare les données de test de la logique de test. Les données de test sont stockées dans des **feuilles de calcul Excel** selon un format standardisé et chargées à l'exécution par le Test Runner.

- Feuille `PARAMS` : décrit tous les paramètres possibles et leur signification.
- Feuille `ENV` : valeurs dépendantes de l'environnement (URL, noms de serveurs) — la même suite de tests s'exécute en Dev, QA et Production simplement en changeant la colonne d'environnement.
- Feuille `TEST_SUITE` : liste les cas de test et attribue des valeurs de paramètres à chacun. Ajouter un nouveau cas de test revient à ajouter une colonne dans Excel — aucune modification de code nécessaire.

```
Test Coverage without code change:
┌────────────────────┬──────────────────┬──────────────────┬──────────────────┐
│ Parameter          │ TC_Apartment     │ TC_House         │ TC_Apartment+Acc │
├────────────────────┼──────────────────┼──────────────────┼──────────────────┤
│ HomeType           │ Apartment        │ House            │ Apartment        │
│ HasPreviousAccident│ false            │ false            │ true             │
│ ...                │ ...              │ ...              │ ...              │
└────────────────────┴──────────────────┴──────────────────┴──────────────────┘
```

Consultez [Tests pilotés par les données (.NET)](../tutorials/data-driven-cs.md) pour plus de détails.

---

## 7. Organisation structurée du projet

**Problème avec Selenium seul :** sans conventions, un projet de test accumule des classes à des emplacements aléatoires, ce qui rend l'intégration des nouveaux venus et la maintenance difficiles.

**La solution de WebEngine :** le framework recommande une structure de dossiers cohérente, et le fichier d'instructions GitHub Copilot l'applique automatiquement lorsqu'une assistance IA est utilisée.

```
<TestProject>
├── PageModels/       # One class per page/screen — WebElementDescriptions only
├── Actions/          # Reusable keywords / SharedActions
├── TestCases/        # Test case classes — sequences of actions + assertions
├── TestData/         # Excel or XML test data files
└── <OtherFiles>
```

Cette structure est compatible avec les quatre approches de test : Linear Scripting, Gherkin, Keyword-Driven et Data-Driven.

---

## 8. Création de tests assistée par IA

**La solution de WebEngine :** WebEngine fournit un **fichier d'instructions GitHub Copilot** et un **serveur MCP** qui exposent les conventions du framework directement aux assistants IA.

- Le [fichier d'instructions Copilot](github-copilot.md) apprend à Copilot à générer automatiquement du code conforme à toutes les bonnes pratiques ci-dessus : des PageModels utilisant `WebElementDescription`, des actions dans des classes dédiées et des données de test externalisées.
- Le [serveur MCP](../articles/webengine-web.md) (`AxaFrance.WebEngine.Mcp`) expose les fonctionnalités de Selenium et Appium en direct aux assistants IA, leur permettant d'inspecter une session de navigateur en cours, d'interagir avec elle et de raisonner à son sujet — ce qui rend possible un test exploratoire piloté par l'IA.

---

## 9. Choisir la bonne approche de test

WebEngine prend en charge quatre approches de test. Chacune a un cas d'usage clair :

| Approche | Idéal pour | Réutilisabilité | Séparation des données |
|---|---|---|---|
| **Linear Scripting** | Scénarios simples, tests de type unitaire | Faible | Non |
| **Gherkin / BDD** | Tests d'acceptation de fonctionnalités, équipes BDD | Moyenne | Partielle |
| **Keyword-Driven** | Tests de bout en bout complexes, actions partagées | Élevée | Facultative |
| **Keyword + Data-Driven** | Grandes suites de non-régression, multi-environnements | Maximale | Oui (Excel) |

> [!TIP]
> Pour la plupart des projets professionnels d'automatisation de tests, la combinaison **Keyword-Driven + Data-Driven** est recommandée. Elle offre la plus grande réutilisabilité, le coût de maintenance le plus faible et permet d'accroître la couverture des tests sans toucher au code.

---

## Résumé

| Bonne pratique | Fonctionnalité du framework |
|---|---|
| Aucun téléchargement manuel de driver | `BrowserFactory.GetDriver` |
| Identification robuste des éléments | `WebElementDescription` à localisateurs multiples |
| Nouvelle tentative et synchronisation automatiques | Actions synchronisées sur `WebElementDescription` |
| Séparation des localisateurs et de la logique | Motif `PageModel` |
| Gestion sécurisée des identifiants | `SetSecure` + `Encrypter` |
| Externalisation des données de test | Format Excel + chargement des données par `WebRunner` |
| Structure de projet cohérente | Conventions de dossiers + instructions Copilot |
| Création assistée par IA | Serveur MCP + fichier d'instructions Copilot |
