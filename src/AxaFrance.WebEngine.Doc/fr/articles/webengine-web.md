# Tester des applications Web
Grâce aux fonctionnalités fournies par <xref:AxaFrance.WebEngine.Web>, il est facile de créer des tests avec Selenium WebDriver s'exécutant sur des navigateurs de bureau et mobiles.
Pour tester une application Web, nous devons généralement ouvrir le navigateur Web et effectuer trois types d'actions sur le système testé :

* Localiser les éléments Web : le bouton que nous voulons cliquer, la zone de texte que nous voulons remplir, etc.
* Effectuer des actions sur les éléments Web : le bouton que nous voulons cliquer, la zone de texte que nous voulons remplir, etc.
* Comparer les informations récupérées depuis un élément Web avec la valeur attendue.

Dans le framework WebEngine, nous avons fourni :
* <xref:AxaFrance.WebEngine.Web.BrowserFactory> pour gérer facilement les navigateurs Web et les WebDriver Selenium 
* <xref:AxaFrance.WebEngine.Web.PageModel> et <xref:AxaFrance.WebEngine.Web.WebElementDescription> pour gérer les éléments Web.

## Prérequis
Pour tester des applications Web avec le framework WebEngine, vous devez disposer des connaissances préalables suivantes :
* Des connaissances de base sur le Web et les documents HTML
* Être capable d'utiliser les outils de développement fournis par le navigateur Web pour inspecter les éléments Web
* Avoir des connaissances de base sur Selenium WebDriver, en C# ou en Java


## Utiliser BrowserFactory pour gérer Selenium WebDriver
<xref:AxaFrance.WebEngine.Web.BrowserFactory> permet d'ouvrir le navigateur sélectionné sur lequel la suite de tests s'exécutera. Par exemple :

# [.NET](#tab/browserfactorynet)
```csharp
var driver = BrowserFactory.GetDriver(AxaFrance.WebEngine.Platform.Windows, AxaFrance.WebEngine.BrowserType.ChromiumEdge);
```

# [JAVA](#tab/browserfactoryjava)
```java
Optional<WebDriver> webDriver = BrowserFactory.getDriver(Platform.WINDOWS,Browser.CHROMIUM_EDGE); 
```
***


Effectuera les actions suivantes :
-	Détermine le navigateur Edge installé sur votre ordinateur
-	Télécharge l'Edge WebDriver depuis le dépôt officiel selon sa version
-	Initialise le Selenium WebDriver

Pour les tests sur navigateur mobile, la ligne de code suivante :
```csharp
var driver = BrowserFactory.GetDriver(AxaFrance.WebEngine.Platform.Android, AxaFrance.WebEngine.BrowserType.Chrome);
```
Effectuera les actions suivantes :
-	Se connecte à un Selenium Grid ou à un serveur Appium
-	Initialise le Selenium WebDriver et ouvre Chrome sur l'appareil sélectionné
-	Renvoie un `AppiumDriver` à l'utilisateur final

## Utiliser ElementDescription pour identifier les éléments Web
<xref:AxaFrance.WebEngine.Web.WebElementDescription> permet d'identifier un objet de test (bouton, zone de texte, libellé ou autres éléments Web) sur la page Web.
Un élément Web peut être identifié par une ou plusieurs propriétés, par exemple son Tag Name, son Id, son Name, sa CssClass, son XPath ou d'autres attributs HTML.

Le framework WebEngine utilisera les propriétés fournies pour filtrer et sélectionner l'élément dans la page Web courante.
Par exemple, pour identifier la balise `<input>`, nous pouvons utiliser ces deux attributs :

![Web Element](../images/webelement.png)

# [.NET](#tab/ednet)
```csharp
//In C#, you can declare the Web Element with any combination of properties
var TxtUserName = new WebElementDescription(driver)
{
    TagName = "input",
    Name = "txtUser"
};

//then perform any actions on this object.
TxtUserName.SetValue("admin@test.com");
```
# [JAVA](#tab/edjava)
```java
/* In Java you can declare the Web Element by using a builder. */
WebElementDescription txtUserName = new WebElementDescription.builder()
    .useDriver(driver)
    .tagName("input")
    .name("txtUser")
    .build();

/* then perform any actions on this object. */
txtUserName.setValue("admin@test.com");
```
***

Dans le framework WebEngine, l'identification des objets est protégée contre les problèmes de synchronisation et de rechargement des pages Web.
Cela signifie qu'il n'est pas nécessaire d'ajouter des attentes temporisées partout dans le code, comme le font beaucoup,
Le framework gère de manière transparente le chargement synchronisé des pages ou les mises à jour asynchrones.


> [!NOTE]
> L'objet WebElementDescription n'est pas l'IWebElement lui-même utilisé par Selenium,
> mais un descripteur indiquant comment identifier l'élément.


## Utiliser PageModel pour stocker les objets de test
L'une des bonnes pratiques de l'automatisation des tests est de séparer :
-	l'identification des objets 
-	la logique du script de test.

Dans le framework WebEngine, vous pouvez stocker un ou plusieurs objets de test dans un <xref:AxaFrance.WebEngine.Web.PageModel>.

Concrètement, imaginez une page de connexion contenant le nom d'utilisateur et le mot de passe, le bouton d'envoi et un `span` contenant les messages d'erreur.
Vous pouvez créer un PageModel nommé LoginPage, contenant les 4 objets de test ci-dessus qui seront utilisés dans le script.

![Pagemodel](../images/pagemodel.png)

Ainsi, vous pouvez déclarer le modèle de page comme suit :

# [.NET](#tab/pmnet)
```csharp
public class LoginPage : PageModel
{
    public WebElementDescription TxtUsername = new WebElementDescription
    {
        TagName = "input",
        Name = "username",
    };

    public WebElementDescription TxtPassword = new WebElementDescription
    {
        TagName = "input",
        Name = "password",
    };

    public WebElementDescription ButtonSubmit = new WebElementDescription
    {
        Id = "submit"
    };

    public WebElementDescription SpanErrorMessage = new WebElementDescription
    {
        TagName = "span",
        ClassName = "alert errormessage"
    };

    public LoginPage(WebDriver driver) : base(driver)
    {
    }
}
```
# [JAVA](#tab/pmjava)
```java
public class LoginPage extends AbstractPageModel{
    @Getter
    WebElementDescription txtUsername = WebElementDescription.builder().tagName("input").name("username").build();
        
    @Getter
    WebElementDescription txtPassword = WebElementDescription.builder().tagName("input").name("password").build();  
    
    @Getter
    WebElementDescription buttonSubmit = WebElementDescription.builder().id("submit").build();
    
    @Getter
    WebElementDescription spanErrorMessage = WebElementDescription.builder().id("span").className("alert errormessage").build();
    
    public LoginPage(WebDriver webDriver) throws Exception {
        populateDriver(webDriver);
    }

}
```
***

Dans le script de test, lorsque vous devez effectuer des actions sur cette page de connexion, initialisez simplement le modèle de page et utilisez-le.
Le script de test est orienté objet, clair à lire et facile à maintenir.
# [.NET](#tab/usepmnet)
```csharp
LoginPage page = new LoginPage(driver);
page.TxtUsername.SetValue("admin@test.com");    //fill username
page.TxtPassword.SendKeys("password");          //fill password
page.ButtonSubmit.Click();                      

if (page.SpanErrorMessage.IsDisplayed)          //check if error message shows
{
    //error message displayed, test failed.
    return false;
}
else
{
    //error message not displayed, test success.
    return true;
}
```
# [JAVA](#tab/usepmjava)
```java
LoginPage page = new LoginPage(driver);
page.getTxtUsername().setValue("admin@test.com");    //fill username
page.getTxtPassword().sendKeys("password");          //fill password
page.getButtonSubmit().click();                      

if (page.getSpanErrorMessage().isDisplayed()){        //check if error message shows
    //error message displayed, test failed.
    return false;
}else{
    //error message not displayed, test success.
    return true;
}
```
***

## Projets d'exemple
Des projets d'exemple sont disponibles dans différents langages et avec différentes approches de test, veuillez suivre ce lien :
[Sample Projects](../tutorials/toc-sample.md)
