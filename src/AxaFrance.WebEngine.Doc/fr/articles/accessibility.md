# Tests d'accessibilité avec WebEngine (ou sans)

Depuis la version 1.2 du framework WebEngine, nous avons intégré des fonctionnalités de test d'accessibilité pour vous aider à garantir que vos applications sont accessibles à tous les utilisateurs. Le framework utilise la bibliothèque Axe-core pour effectuer des tests d'accessibilité sur vos applications et vous fournir un rapport global et détaillé des problèmes détectés.

Vous pouvez exécuter des tests d'accessibilité à deux niveaux distincts :
- **Niveau page unique** : ce niveau exécute les tests d'accessibilité sur la page courante.
- **Parcours utilisateur** : ce niveau exécute le test d'accessibilité sur l'ensemble du parcours utilisateur et vous présente un rapport global.

## Fonctionnalités
Par rapport à d'autres outils de test d'accessibilité basés sur axe-core, nous vous offrons les fonctionnalités suivantes :
- **Adaptabilité** : avec une seule ligne de code, vous pouvez exécuter des tests d'accessibilité sur votre projet Selenium existant. 
- **Extensibilité** : vous pouvez tester votre application selon des règles supplémentaires que vous avez personnalisées.
- **RGAA** : nous avons associé les règles HTML d'axe à la réglementation RGAA. Ainsi, après le test, vous savez quelles règles RGAA sont respectées. *

> [!NOTE]
> \* La couverture d'une règle RGAA signifie qu'une règle est *couverte* par le test. Cela ne signifie pas que la règle est *validée* par le test. Pour valider une règle, toutes les méthodologies de test spécifiées dans la documentation RGAA doivent être vérifiées et réussies.

## Prérequis
Travaillant sur Windows ou MacOS, disposer des packages SDK suivants :
- **AxaFrance.AxeExtended.Selenium** : si vous disposez d'une solution de test basée sur Selenium sans utiliser le framework WebEngine. Vous pouvez tout de même exécuter des tests d'accessibilité avec ce package.
- **AxaFrance.WebEngine.Web** : à partir de la V1.2, le package intègre les tests d'accessibilité et le package AxeExtended.

## Exécuter des tests d'accessibilité sur un projet Selenium existant

Voici des exemples d'exécution de tests d'accessibilité sur une seule page avec `PageReportBuilder` ou sur plusieurs pages d'un parcours utilisateur avec `OverallReportBuilder`. Cela génère.
### Exécuter un test d'accessibilité sur une seule page
Pour exécuter des tests d'accessibilité sur une seule page, vous pouvez utiliser l'extrait de code suivant :
```csharp
// Create a new instance of webdriver using Selenium
using var driver = BrowserFactory.GetDriver(AxaFrance.WebEngine.Platform.Windows, BrowserType.ChromiumEdge);

// Navigate to the page you want to test
driver.Navigate().GoToUrl("https://www.axa.fr");

// Do your orginal functional tests here
var filename = new PageReportBuilder()
    .WithSelenium(driver)
    .Build()
    .Export();

// filename will contain the path to the generated report
```
En résumé, vous devez créer une nouvelle instance de `PageReportBuilder`, lui transmettre le driver Selenium et appeler la méthode Build pour générer le rapport.

### Options d'analyse
Si vous souhaitez personnaliser les options d'analyse, vous pouvez utiliser l'extrait de code suivant :
```csharp
var filename = new PageReportBuilder()
    .WithOptions(new PageReportOptions()
    {
        HighlightColor = Color.Green,
        HighlightThickness = 5,
        ScoringMode = ScoringMode.Weighted,
        Tags = PageReportOptions.WcagAATags,
        ScreenshotIncomplete = true,
        UseAdvancedScreenshot = true,
    })
    .WithSelenium(driver).Build().Export();
```
L'extrait de code ci-dessus exécutera les tests d'accessibilité avec les options suivantes :
- **HighlightColor** : lors de l'utilisation de la capture d'écran avancée, l'élément identifié sera mis en évidence en vert.
- **HighlightThickness** : l'épaisseur de la mise en évidence, 5 pixels.
- **ScoringMode** : Weighted ou NonWeighted.
- **UseAdvancedScreenshot** : lorsqu'elle est active, la capture d'écran couvrira tout l'écran avec les éléments identifiés mis en évidence. Sinon, la capture ne portera que sur l'élément lui-même. La capture avancée facilite la localisation des éléments, mais elle est plus lente et occupe davantage d'espace disque.
- **Tags** : les balises identifient les règles à utiliser. Dans l'exemple ci-dessus, nous analysons uniquement les règles WCAG AA.

Pour en savoir plus sur les options, veuillez consulter <xref:AxaFrance.AxeExtended.HtmlReport.PageReportOptions>.

### Exécuter un test d'accessibilité sur un parcours utilisateur
Pour exécuter des tests d'accessibilité sur un parcours utilisateur, vous devez utiliser `OverallReportBuilder` à la place de `PageReportBuilder`.
Voici un exemple :
```csharp
using var driver = BrowserFactory.GetDriver(AxaFrance.WebEngine.Platform.Windows, BrowserType.ChromiumEdge))
var defaultOptions = new PageReportOptions()
{
    Title = "AXA.FR",
    OutputFormat = OutputFormat.Zip
};
var builder = new OverallReportBuilder().WithDefaultOptions(defaultOptions);

//Analyze first page
driver.Navigate().GoToUrl("https://www.axa.fr/");
builder.WithSelenium(driver, "Main Page").Build();

//Analyze second page
driver.Navigate().GoToUrl("https://www.axa.fr/pro.html");
builder.WithSelenium(driver, "Pro").Build();

//Analyze third page
driver.Navigate().GoToUrl("https://www.axa.fr/pro/services-assistance.html");
builder.WithSelenium(driver, "Assistance").Build();

string report = builder.Build().Export();
```
En observant l'extrait de code ci-dessus, vous pouvez voir que nous utilisons `OverallReportBuilder` pour générer le rapport avec une option par défaut appliquée à toutes les pages. Ensuite, nous naviguons vers différentes pages et appelons la méthode `WithSelenium` en transmettant le driver sur chaque page.

Enfin, nous appelons la méthode `Build` pour analyser et générer le rapport, puis la méthode `Export` pour obtenir le chemin du rapport généré. Comme indiqué dans les options, le rapport sera généré au format zip.

## Exécuter des tests d'accessibilité sur les projets utilisant WebEngine
### Cas de test Keyword-Driven
Lors de l'exécution d'un test d'accessibilité dans un test de bout en bout utilisant la méthode keyword-driven, deux étapes sont à suivre.
#### Activer les tests d'accessibilité
Les tests d'accessibilité doivent être activés au niveau du cas de test, afin que les moteurs d'analyse soient initialisés et que le résultat du test d'accessibilité de chaque analyse soit intégré au rapport de test.
Pour activer les tests d'accessibilité au niveau du cas de test, définissez la propriété <xref:AxaFrance.WebEngine.Web.TestCaseWeb.IsAccessibilityTestEnabled> du cas de test sur `true`. Si vous souhaitez l'activer dynamiquement via les données de test, vous pouvez fournir un cas de test nommé `Accessibility` et le définir sur `True`
#### Analyser une page
Dans une action partagée, appelez la méthode <xref:AxaFrance.WebEngine.Web.SharedActionWeb.RunAccessibilityTest(System.String)> au moment opportun
Cette fonction lance une analyse d'accessibilité à l'emplacement courant, puis intègre le résultat au rapport de test. L'analyse peut être effectuée plusieurs fois à différents emplacements au sein d'un parcours utilisateur. Avec cette méthode, vous n'avez pas besoin d'interagir directement avec des classes telles que `OverallReportBuilder` ou `PageReportBuilder`
### Cas de test basé sur Gherkin
Si vous utilisez un cas de test basé sur Gherkin, vous devez suivre les mêmes étapes :
•	Initialisez `OverallReportBuilder` avant l'exécution du scénario
•	Appelez `builder.WithSelenium(driver, "Page Name").Build()` à l'endroit où vous souhaitez analyser la page
•	Exportez le résultat du test, ou joignez-le au rapport de test
En supposant que `reportBuilder` est de type OverallReportBuilder et que le format d'export est **ZIP**, utilisez les instructions suivantes pour joindre le résultat du test d'accessibilité à votre rapport de test
```csharp
var a11yReport = reportBuilder.Build().Export();
testCaseReport.AttachFile(a11yReport, "AccessibilityReport");
```
La première instruction exporte le résultat du test dans un fichier zip, puis la seconde le joint en tant que `AccessibilityReport`.

### Consulter le résultat du test d'accessibilité
Dans Report Viewer, si un cas de test a un résultat de test d'accessibilité joint, l'onglet `Accessibility` sera disponible. Consultez le résultat global, ou cliquez sur une page précise pour voir le rapport détaillé.
Il est également possible de consulter le rapport dans un navigateur en cliquant sur le bouton `View in Browser`.

![Accessibility Report](../images/a11yreport.png)

## Exemples
Dans l'exemple piloté par les données, vous pouvez voir comment les tests d'accessibilité sont intégrés à la solution de test.
https://github.com/AxaFrance/webengine-dotnet/tree/main/src/Samples.DataDriven

- Données de test : [Data-HomeInsurance.xlsx](../files/Data-HomeInsurance.xlsx) Dans les données de test, nous avons ajouté une ligne nommée `Accessibility` avec la valeur `True` pour activer les tests d'accessibilité sur le cas de test. Le test d'accessibilité est activé sur le premier cas de test.
- Analyse : nous avons appelé `RunAccessibilityTest` pour effectuer un test d'accessibilité sur 3 pages : 
1. Sur l'action Login, effectuez le test avant l'envoi du formulaire.
2. Sur l'action Home details, effectuez le test avant de cliquer sur le bouton suivant.
3. Sur la page Choose offer and options.

Les étapes ci-dessus généreront des résultats de test d'accessibilité pour 3 pages dans le rapport de test, comme illustré dans la capture d'écran ci-dessus.
