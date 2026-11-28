# WebDriver pour les tests d'applications mobiles
Dans cet article, nous verrons comment tester les applications mobiles exécutées sur Android et iOS.
Il est plus facile de tester les applications basées sur le Web, car il suffit d'ouvrir le navigateur et de saisir l'URL pour pouvoir travailler dessus.
Les tests d'applications mobiles sont différents : avant de lancer le script de test, nous devons d'abord installer le paquet de l'application et l'ouvrir.

Pour transmettre le paquet de l'application, dans le framework WebEngine, vous pouvez le définir dans <xref:AxaFrance.WebEngine.Settings.AppId>.
Il existe deux possibilités :
1. Le format AppId pris en charge par votre fournisseur de cloud.
2. Ou, pour un test local, le chemin de l'APK : `c:\mypackage\appv1.0.apk`

Si vous vous connectez à un serveur Appium local, le fichier du paquet sera transmis tel quel : le serveur Appium installera alors le paquet sur l'appareil et l'ouvrira.
Si vous vous connectez à un Selenium Grid distant, assurez-vous que l'AppId est compréhensible par le serveur distant.
Tous les autres paramètres sont exactement les mêmes que pour [WebDriver pour les tests basés sur le Web](web-driver.md).

> [!NOTE]
> Lorsque vous utilisez l'approche de test pilotée par mots-clés,
> la classe <xref:AxaFrance.WebEngine.MobileApp.TestSuiteApp> gère automatiquement le téléversement du paquet d'application vers les fournisseurs de cloud pris en charge et convertit l'AppId d'un chemin local en une valeur compréhensible par le fournisseur de cloud.

Au lieu d'utiliser <xref:AxaFrance.WebEngine.Web.BrowserFactory> pour les tests Web, nous utiliserons <xref:AxaFrance.WebEngine.MobileApp.AppFactory> pour les tests d'applications mobiles.

## Pilote d'automatisation natif
Appium utilise des pilotes d'automatisation natifs pour interagir avec les applications.
Par défaut, le framework WebEngine utilise les pilotes d'automatisation suivants :
* XCUITest sur les appareils iOS
* UIAutomation2 sur les appareils Android

D'autres pilotes d'automatisation pourront être envisagés à l'avenir.

## Connexion à un serveur Appium local
Pour vous connecter à un serveur Appium local lui-même connecté à un seul appareil,
il suffit de spécifier l'URL du serveur et le chemin complet du paquet de l'application.

> [!NOTE]
> Appium 2.x a modifié le chemin de base par défaut. Utilisez `http://localhost:4723` au lieu du format Appium 1.x `http://localhost:4723/wd/hub`.

```csharp
var settings = AxaFrance.WebEngine.Settings.Instance;
settings.GridServerUrl = "http://localhost:4723";
settings.AppId = "C:\\app-packages\\myapp-1.0.apk";
var driver = AppFactory.GetDriver(AxaFrance.WebEngine.Platform.Android);
```
L'extrait de code ci-dessus installera `myapp-1.0.apk` sur l'appareil et renverra un `AndroidDriver` afin que vous puissiez écrire vos scripts de test à partir de celui-ci.

## Connexion à un Selenium Grid sur site
Pour tester sur un Selenium Grid sur site, vous devez spécifier `Settings.Device` et/ou `Settings.OsVersion`

```csharp
var settings = AxaFrance.WebEngine.Settings.Instance;
settings.GridServerUrl = "http://remote-server.internal:8080";
settings.AppId = "C:\\app-packages\\myapp-1.0.apk";
settings.Platform = Platform.Android;
settings.Device = "Android API 30";
//settings.OsVersion = "9.0";
var driver = AppFactory.GetDriver(AxaFrance.WebEngine.Platform.Android);
```

Lors de l'utilisation d'un Selenium Grid sur site, vous devez copier ou téléverser le paquet de l'application dans un emplacement accessible à vos nœuds Appium.
Et convertir l'`AppId` sous une forme compréhensible.

Par exemple, avec des chemins UNC : `settings.AppId = "\\\\SeleniumShare\\package\\myapp-1.0.apk"` ;


## Connexion à BrowserStack
BrowserStack est l'un des fournisseurs de cloud pris en charge par le framework.
Lorsque *.browserstack.com est utilisé comme point de terminaison, le framework téléversera automatiquement le paquet d'application local vers la plateforme BrowserStack et obtiendra un AppId au format `bs://<id>`.
Si vous travaillez avec l'approche de test pilotée par mots-clés, le téléversement et la conversion de l'AppId sont automatiques.
