# Approche de scripting linéaire (C#/.NET)
Dans cet article, nous vous montrerons comment écrire des cas de test en utilisant l'approche de scripting linéaire.
L'approche de scripting linéaire est l'approche la plus utilisée dans les tests unitaires et pour les scénarios de test simples.
Dans cette approche, les cas de test sont traduits directement en scripts de test. Cette méthode est rapide pour écrire des cas de test simples, mais ne garantit pas la réutilisation des fonctionnalités et de parties du script de test entre différents projets de test.

Ce tutoriel est basé sur le framework de tests unitaires MsTest sous Visual Studio 2022. Si vous utilisez NUnit, XUnit ou un autre outil de développement, la solution sera similaire.

> [!NOTE]
> L'approche de scripting linéaire est facile et rapide à implémenter.
>
> L'approche de scripting linéaire ne garantit ni la modélisation ni la réutilisation. Évitez cette approche pour les tests de bout en bout, car elle peut devenir trop complexe à faire évoluer et à maintenir.

## Composants du framework requis
* `AxaFrance.WebEngine` : pour les structures de données de base.
* `AxaFrance.WebEngine.Web` : pour les applications Web exécutées sur ordinateurs de bureau et appareils mobiles.
* `AxaFrance.WebEngine.MobileApp` : Requis uniquement si vous testez des applications mobiles natives ou hybrides.

Les autres composants du framework WebEngine ne sont pas utilisés.

## Étapes pour construire une solution d'automatisation des tests avec le scripting linéaire
### Étape 1 : Créer un projet de test
Avec Visual Studio, créez un projet MSTest et nommez-le `Samples.LinearScripting`.
Vous pouvez utiliser toute version prise en charge de .NET (`.NET 8` ou ultérieur est recommandé ; `.NET Framework 4.8` est également pris en charge)

![Étape 1 : Création du projet](../images/ls-step1-createproject.png)

Un projet de test vide est alors créé, avec une classe nommée `UnitTest1`
```csharp
namespace Samples.LinearScripting
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void TestMethod1()
        {
        }
    }
}
```
Nous pouvons maintenant écrire nos scripts de test basés sur Selenium. Notre système testé est l'application : http://webengine-test.azurewebsites.net/Step1.html

Après l'initialisation du projet, vous devez installer les packages NuGet :
* AxaFrance.WebEngine
* AxaFrance.WebEngine.Web
* Selenium WebDriver (>= 4.1.0)
* Appium.WebDriver (>= 5.0.0-beta01) (pour la version bêta d'Appium, vous devez cocher « inclure les préversions » dans le gestionnaire de packages NuGet)

### Étape 2 : Écrire les fonctions Setup et Teardown
Dans cette étape, nous écrirons les fonctions `Setup` et `Teardown` pour initialiser l'environnement de test avant chaque cas de test et nettoyer les résultats après chaque cas de test.

* Setup : Initialise l'objet WebDriver.
* Teardown : Ferme le driver et le navigateur.

Pour cela, insérez le code suivant dans `UnitTest.cs`
```csharp
using OpenQA.Selenium;

namespace Samples.LinearScripting
{
    [TestClass]
    public class UnitTest1
    {
        //WebDriver object will be used for each test case.
        WebDriver? driver = null;

        [TestInitialize]
        public void Setup()
        {
            //Initialize the driver by platform and browser type, then open test application
            driver = AxaFrance.WebEngine.Web.BrowserFactory.GetDriver(AxaFrance.WebEngine.Platform.Windows, AxaFrance.WebEngine.BrowserType.Chrome);
            driver.Navigate().GoToUrl("https://webengine-test.azurewebsites.net/Step1.html");
        }

        [TestCleanup]
        public void Teardown()
        {
            //Close the driver (and browser) after each test case.
            driver?.Close();
            driver?.Dispose();
        }

        [TestMethod]
        public void TestMethod1()
        {
            //Here will be the test script.
        }
    }
}
```

### Étape 3 : Observer le SUT et identifier les éléments d'interface

Observez le système testé à l'aide des outils de développement fournis par le navigateur. Dans ce tutoriel, nous allons manipuler 3 éléments. Pour tirer parti des avantages du framework, nous placerons ces 3 éléments dans un `PageModel`.

![Étape 3 : Éléments d'interface](../images/ls-step3-uielements.png)

Lors de l'identification d'un élément d'interface, nous pouvons combiner plusieurs localisateurs afin de garantir qu'ils ne sélectionnent que l'élément souhaité :

* La liste déroulante « Choose Language » peut être identifiée par `TagName = "select"` et `id="language"`.
* Le groupe de boutons radio « Choose to buy » peut être identifié par `name="fav_language"`, qui correspond aux 3 boutons radio du même groupe.
* Le bouton « Next » peut être identifié par `TagName="button"` et `onclick attribute="testSleep()"`

Le PageModel de cette page Web peut être codé comme dans l'extrait suivant :
[!code-csharp[Main](../../Samples.LinearScripting/MyPageModel.cs "Page Model")]


### Étape 4 : Écrire le script de test.
Nous sommes maintenant prêts à écrire le script de test automatisé pour cette page Web :
* Initialiser l'objet PageModel
* Utiliser le PageModel pour interagir avec les éléments d'interface

Au lieu d'utiliser les commandes Selenium natives, il est recommandé d'utiliser les actions implémentées dans `WebElementDescription`. Le script sera plus facile à lire, à comprendre et à maintenir, car la plupart des actions sont protégées contre les modifications de la page Web, telles qu'un rechargement de page ou un JavaScript asynchrone. Sans ce motif, le script peut rencontrer `NoSuchElementException` et `StaleElementReferenceException`.

Avec le PageModel, vous pouvez remplir la fonction TestMethod1 avec l'extrait de code suivant
```csharp
//initialize the page model with current driver
MyPageModel page = new MyPageModel(driver);

//choose the option by value="fr" in the select
page.SelectLanguage.SelectByValue("fr");
//choose the radiobutton where the value is "Coffee"
page.RadioChooseToBuy.CheckByValue("Coffee");
//click on the Next button
page.NextButton.Click();

//Verify if the current page title is page 2 
Assert.IsTrue(page.Page2Title.Exists());
//The above assertion will not fail because exists will wait until the second page has loaded within the timeout

```

### Exécuter les tests
Pour exécuter le cas de test, ouvrez Test -> Test Explorer et sélectionnez le cas de test que nous venons de coder :

![Exécuter le test](../images/ls-run-test.png)


### Améliorer les cas de test
Vous pouvez maintenant poursuivre l'automatisation de ce scénario jusqu'à son terme en :
* Ajoutant de nouveaux éléments d'interface dans le `PageModel`
* Manipulant ces éléments d'interface
* Récupérant les informations de ces éléments d'interface afin de les comparer aux valeurs attendues

> [!NOTE]
> Le code source de cet exercice se trouve dans notre dépôt GitHub.
> Nom du projet : Samples.LinearScripting

