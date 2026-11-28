# Identifier les éléments d'interface d'une application mobile

Au cours des activités d'automatisation, vous devrez identifier les éléments utilisés par l'application.
Pour les tests basés sur le Web, vous pouvez observer les éléments HTML/DOM via les outils de développement
fournis par les navigateurs, mais pour les tests d'applications mobiles, vous aurez besoin des outils suivants :

* `Appium Inspector` : un client Appium vous permettant d'observer l'application et ses éléments d'interface.
* `Appium Server` : fournit l'interface de connexion à un appareil mobile ou à un émulateur.
* `Device` : l'émulateur ou les appareils réels (connectés par USB à la machine hôte) sur lesquels l'application mobile s'exécute.

L'exemple suivant est basé sur Android Emulator ; pour d'autres configurations, veuillez consulter la documentation d'Appium.

## Serveur Appium
![Appium Server](../images/appium-server.png)

Téléchargez et installez le serveur GUI d'Appium, puis démarrez-le. Vous pouvez également installer le serveur Appium via `npm`.
Veuillez consulter la documentation d'Appium à l'adresse http://appium.io/

## Appium Inspector
Installez ensuite et démarrez Appium Inspector avec la configuration suivante :

![Appium Inspector](../images/appium-inspector.png)

* `Remote Path` : /wd/hub
* `Desired Capabilities`
    - `appium:automation` : UIAutomator2
    - `platformName` : Android

Cette configuration vous permet de vous connecter à un serveur Appium local `http://localhost:4723/wd/hub`

> [!NOTE]
> Vous pouvez également connecter Appium Inspector à votre fournisseur de cloud.
> Dans ce cas, veuillez consulter le site Web du fournisseur de services et fournir les capacités nécessaires.

## Observer l'application
Appium Inspector ressemble à l'image suivante :

![Appium Inspector Observe](../images/appium-inspector-observe.png)

Vous pouvez sélectionner un élément dans la capture d'écran ou le localiser dans App Source. Sur le côté droit, un panneau vous aide à choisir un sélecteur valide, tel que `id` ou `xpath`

Dans cet exemple, nous avons sélectionné le chiffre 5 de l'application calculatrice. D'après la recommandation du panneau de droite, nous pouvons utiliser le sélecteur `id`

Vous pouvez maintenant déclarer cet élément à l'aide de <xref:AxaFrance.WebEngine.MobileApp.AppElementDescription>, puis accéder à ses méthodes, comme `Click()`
```csharp
var digit5 = new AppElementDescription(driver){
    Id = "com.Android.calculator2:id/digit_5"
}

digit5.Click()
```

Comme pour les applications Web, vous pouvez organiser tous les éléments d'interface d'une même page dans <xref:AxaFrance.WebEngine.Web.PageModel>. Par exemple, cette classe définit quelques boutons de chiffres, le bouton d'égalité et le bouton de multiplication de l'application calculatrice.
```csharp
public class CalculatorPage : PageModel
{
    public AppElementDescription Digit0 = new AppElementDescription
    {
        Id = "com.Android.calculator2:id/digit_0"
    };

    public AppElementDescription Equals = new AppElementDescription
    {
        Id = "com.Android.calculator2:id/eq"
    };

    public AppElementDescription Multiply = new AppElementDescription
    {
        ClassName = "Android.widget.Button",
        AccessbilityId = "multiply"
    };

    public CalculatorPage(WebDriver driver) : base(driver)
    {
    }
}
```
Vous pouvez utiliser un ou plusieurs sélecteurs pour localiser un élément d'interface :
* `AccessibilityId` : la propriété `accessibility id`
* `ClassName` : la propriété `class`
* `Id` : la propriété `id`
* `XPath` : la propriété xpath
* `Text` : la propriété text
* `Content-Description` : la propriété `content-desc`

Pour un appareil spécifique, vous pouvez également utiliser :
* `UIAutomatorSelector` : un sélecteur natif utilisant UIAutomator sur Android.
* `IosClassChain` : un sélecteur natif fourni par les appareils iOS.

Les deux sélecteurs ci-dessus ne peuvent être utilisés qu'individuellement ; lorsqu'ils sont fournis, tous les autres sélecteurs sont ignorés.


