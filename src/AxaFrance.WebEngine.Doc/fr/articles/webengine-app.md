# Tester des applications mobiles
Si vous êtes déjà familiarisé avec l'automatisation des applications Web,
il n'est pas difficile de créer des solutions d'automatisation de tests pour les applications natives ou hybrides.
À l'instar des fonctionnalités fournies dans <xref:AxaFrance.WebEngine.Web>,
le framework WebEngine expose une API similaire dans l'espace de noms <xref:AxaFrance.WebEngine.MobileApp>.

L'API fournie dans l'espace de noms MobileApp est basée sur Appium 5.0.

> [!NOTE]
> La bibliothèque MobileApp permet de tester des applications mobiles natives. Les applications sont fournies sous forme de paquet APK ou IPA.
> Pour tester des applications Web dans un navigateur Web, veuillez utiliser la bibliothèque <xref:AxaFrance.WebEngine.Web>.

Pour tester des applications mobiles avec le framework WebEngine, vous devez disposer des connaissances préalables suivantes :
* Des connaissances de base sur les appareils Android et iOS.
* Être capable d'utiliser [Appium Inspector](https://github.com/appium/appium-inspector) pour identifier les éléments de l'interface utilisateur.
* Avoir des connaissances de base sur Selenium WebDriver, en C# ou en Java.

## Utiliser AppFactory pour gérer le paquet d'application et la connexion à l'appareil
<xref:AxaFrance.WebEngine.MobileApp.AppFactory> permet d'initialiser la connexion au device cloud et le téléversement du paquet d'application.

Avant de lancer les tests automatisés sur des appareils mobiles, vous devez indiquer au serveur Appium de démarrer l'application à tester.
Ou, si l'application n'est pas encore installée, de l'installer.
Le framework WebEngine peut téléverser le paquet de l'application vers les plateformes compatibles ; cette action est automatique selon le fournisseur de la plateforme et renvoie le véritable `AppId` à utiliser pour se connecter aux appareils distants.

Vous pouvez ensuite utiliser <xref:AxaFrance.WebEngine.MobileApp.AppFactory.GetDriver(AxaFrance.WebEngine.Platform)> pour obtenir un AppiumDriver afin d'interagir avec les scripts de test.
Selon vos paramètres de test, l'AppiumDriver peut être :
* <xref:OpenQA.Selenium.Appium.iOS.IOSDriver> si vous testez sur des appareils iOS. Dans ce cas, WebEngine utilise XCUITest comme moteur d'automatisation natif.
* <xref:OpenQA.Selenium.Appium.Android.AndroidDriver> si vous testez sur des appareils Android. Dans ce cas, WebEngine utilise UIAutomator2 comme moteur d'automatisation natif.

## Utiliser ElementDescription pour gérer l'identification des objets d'application
<xref:AxaFrance.WebEngine.MobileApp.AppElementDescription>, qui hérite de <xref:AxaFrance.WebEngine.Web.ElementDescription>, permet d'identifier facilement et efficacement les objets de test d'une application (bouton, zone de texte, libellé ou autres éléments).

Prenons l'exemple suivant : nous voulons identifier le bouton situé en bas de l'écran, tel que nous l'avons obtenu depuis Appium Inspector
![App Element](../images/app-element.png)

Cet élément peut être identifié comme suit :
# [.NET](#tab/ednet)
```csharp
//In C#, you can declare the app element with any combination of properties
var btnCity = new AppElementDescription(driver)
{
    Id = "com.google.Android.deskclock:id/fab"
};

//then perform any actions on this object.
btnCity.Click();
```
# [JAVA](#tab/edjava)
```java
/* In Java you can declare the Web Element by using a builder. */
AppElementDescription btnCity = new AppElementDescription.builder()
    .useDriver(driver)
    .id("com.google.Android.deskclock:id/fab")
    .build();

/* then perform any actions on this object. */
btnCity.click();
```
***

## Utiliser PageModel pour stocker les objets de test
Comme pour les tests d'applications Web, vous pouvez stocker tous les <xref:AxaFrance.WebEngine.MobileApp.AppElementDescription> utilisés dans un script dans des <xref:AxaFrance.WebEngine.Web.PageModel>.

Si vous travaillez sur des applications hybrides, vous pouvez même mixer <xref:AxaFrance.WebEngine.Web.WebElementDescription> et <xref:AxaFrance.WebEngine.MobileApp.AppElementDescription> dans le même PageModel.

## Applications hybrides
Une application hybride est une application qui contient des WebViews. Pendant le test, vous pouvez avoir besoin de basculer vers les vues Web, d'effectuer une action, puis de revenir en arrière.
Pour changer de contexte, utilisez <xref:AxaFrance.WebEngine.MobileApp.AppFactory.SwitchContext(OpenQA.Selenium.Appium.AppiumDriver,System.String,System.Int32)>.

## Projet d'exemple
Des projets d'exemple sont disponibles dans différents langages et avec différentes approches de test, veuillez suivre ce lien :
[Sample Projects](../tutorials/toc-sample.md)
