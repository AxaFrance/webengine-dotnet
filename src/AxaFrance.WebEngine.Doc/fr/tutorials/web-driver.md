# WebDriver pour les tests basés sur le Web
Avec WebEngine, il existe une manière unique d'initialiser le Web Driver pour tout type de plateforme et tout type de navigateur :
<xref:AxaFrance.WebEngine.Web.BrowserFactory.GetDriver(AxaFrance.WebEngine.Platform,AxaFrance.WebEngine.BrowserType)>

## Tester sur les navigateurs de bureau
WebEngine prend en charge les navigateurs de bureau suivants :
* `Microsoft Edge` : WebEngine téléchargera et utilisera automatiquement le driver Microsoft Edge depuis le dépôt officiel en fonction de la version d'Edge installée sur votre ordinateur.
* `Google Chrome` : WebEngine téléchargera et utilisera automatiquement le driver Chrome depuis le dépôt officiel en fonction de la version de Chrome installée sur votre ordinateur.
* `Mozilla Firefox` : WebEngine utilise geckodriver pour automatiser Firefox.
* `Safari` : Pris en charge sur macOS. Le WebDriver de Safari (SafariDriver) est intégré à macOS et ne nécessite aucun téléchargement supplémentaire. Activez-le une fois avec `safaridriver --enable` dans le Terminal.

```csharp
var webdriver = BrowserFactory.GetDriver(AxaFrance.WebEngine.Platform.Windows, AxaFrance.WebEngine.BrowserType.ChromiumEdge);
webdriver.Navigate().GoToUrl("https://webengine-test.azurewebsites.net/");
```
L'objet `webdriver` retourné est de type `OpenQA.Selenium.WebDriver`

> [!IMPORTANT]
> WebEngine ne prend en charge que Microsoft Edge basé sur Chromium. L'ancien Edge basé sur EdgeHTML n'est plus pris en charge.

## Tester sur les navigateurs mobiles
WebEngine prend en charge les navigateurs de bureau suivants :
* `Chrome` : pour les appareils Android via Appium ou les plateformes compatibles Selenium Grid.
* `Safari` : pour les appareils iOS via Appium ou les plateformes compatibles Selenium Grid.

```csharp
var webdriver = BrowserFactory.GetDriver(AxaFrance.WebEngine.Platform.Android, AxaFrance.WebEngine.BrowserType.Chrome);
webdriver.Navigate().GoToUrl("https://webengine-test.azurewebsites.net/");
```

L'objet `webdriver` retourné est de type `OpenQA.Selenium.Appium.AppiumDriver`. Plus précisément, AndroidDriver ou IOSDriver selon l'appareil connecté.
Cela vous permet de passer des commandes spécifiques aux appareils mobiles.

Pour tester sur les navigateurs mobiles, vous devez spécifier le serveur Appium ou le Selenium Grid auquel l'appareil est connecté.

L'extrait de code suivant est utilisé pour se connecter à un appareil `Android` nommé `Nexus 5` exécutant `Android 10.1` et le navigateur `Chrome`.

Les paramètres `Username` et `Password` seront utilisés pour l'authentification auprès du Grid. `Device` et `OsVersion` serviront à sélectionner l'appareil parmi ceux disponibles dans votre cloud d'appareils.
Vous pouvez utiliser ces paramètres pour vous connecter à certains fournisseurs de cloud d'appareils basés sur Selenium Grid.

```csharp
var settings = AxaFrance.WebEngine.Settings.Instance;
settings.GridServerUrl = "http://<grid-server>:<port>/wd/hub";
settings.Username = "user-of-grid";
settings.Password = "user-access-key";
settings.Device = "Nexus 5";
settings.OsVersion = "10.1";
driver = BrowserFactory.GetDriver(AxaFrance.WebEngine.Platform.Android, AxaFrance.WebEngine.BrowserType.Chrome);
driver.Navigate().GoToUrl("https://webengine-test.azurewebsites.net/");
```

> [!NOTE]
> La connexion au Selenium Grid, ainsi que le nom d'utilisateur et le mot de passe, peuvent être configurés dans les [fichiers de configuration](../articles/appsettings.md).

## Considérations relatives au pare-feu
Pendant l'exécution des tests, la machine cible doit avoir accès aux adresses Internet suivantes pour télécharger le webdriver correspondant à la version du navigateur installé.
* Pour Edge : https://msedgedriver.azureedge.net
* Pour Chrome : https://googlechromelabs.github.io/chrome-for-testing/

Si l'exécution des tests a lieu dans un environnement contrôlé, configurez un proxy ou des règles de pare-feu afin de garantir l'accessibilité des URL ci-dessus.
Le framework WebEngine respecte les paramètres de proxy du système.
