# Identifier les éléments Web
Pour identifier des éléments Web sur une page Web, vous pouvez utiliser toute combinaison de localisateurs fournis par le framework, et celui-ci trouvera l'élément Web adéquat.


## Utiliser WebElementDescription
Utiliser <xref:AxaFrance.WebEngine.Web.WebElementDescription> est la façon la plus simple de localiser les éléments Web et d'interagir avec eux.
Pour identifier un élément, vous pouvez utiliser les stratégies d'identification suivantes :
* `ClassName` : équivalent à l'attribut HTML **class**. Le nom de classe peut contenir des espaces.
* `CssSelector` : utilise un sélecteur CSS pour localiser l'élément Web.
* `Id` : équivalent à l'attribut HTML **id**
* `InnerText` : Le texte contenu dans la balise HTML.
* `LinkText` : Le texte contenu dans un hyperlien HTML (généralement dans la balise **a**).
* `Name` : équivalent à l'attribut HTML **name**
* `TagName` : le nom de la balise HTML. ex. : *div*, *a*, *input*, ...
* `XPath` : utilise XPath pour localiser l'élément Web/
* `Attributes` : tous les attributs HTML, standard ou non.


## Identifier un seul élément Web
La première étape pour identifier un élément Web sur une page HTML consiste à utiliser les `Developer Tools` intégrés au navigateur.
Pour ouvrir les Developer Tools dans le navigateur, vous pouvez faire un clic droit sur la page Web et sélectionner `Inspect`, ou appuyer sur `F12` pour les activer.

Activez ensuite la fonction Inspect et déplacez-vous vers l'élément à manipuler par le script de test.


Par exemple : une liste déroulante comme illustrée ci-dessous :
![Identifiant d'un élément Web](../images/web-element-id.png)

### Identifier les éléments correctement balisés
Dans le code HTML affiché, on voit qu'il s'agit d'un élément avec la balise `select` et quelques attributs comme `id` et `name`.
Pour identifier cet élément, le localisateur `Id` suffit :

```csharp
//Identify element with Id
var SelectLanguage = new WebElementDescription(driver)
{
    Id = "language"
};

//Select an option by value attribute
SelectLanguage.SelectByValue("fr");
//Or Select an option by displayed text
SelectLanguage.SelectByText("Français");
```

### Identifier les éléments avec plusieurs localisateurs
Il est fortement recommandé que les équipes de développement et de test travaillent ensemble pour améliorer la testabilité de l'application testée. Cela consiste à baliser les éléments d'interface afin qu'ils puissent être facilement identifiés par le script de test.
Mais il n'est pas toujours facile, pour les testeurs, de disposer d'éléments correctement balisés. Pour résoudre ce problème, le framework WebEngine simplifie l'identification des éléments Web à l'aide de plusieurs localisateurs :

Par exemple, pour identifier l'élément `div` suivant, il n'y a ni `id` ni `name`. Mais nous pouvons identifier cet élément par son TagName et sa Class.
![Élément Web avec plusieurs localisateurs](../images/web-element-multiple.png)

```csharp
//Identify element with multiple locators
var SelectLanguage = new WebElementDescription(driver)
{
    TagName = "div",
    ClassName = "class1 class2"
};
```

Le framework WebEngine filtrera les éléments du DOM, d'abord par nom de balise, puis par nom de classe.
Si nécessaire, vous pouvez utiliser toute combinaison de localisateurs fournis par le framework pour identifier les éléments.

### Identifier les éléments avec des attributs HTML non standard
Parfois (notamment lorsque l'interface Web est composée par des frameworks JavaScript), un élément ne possède aucun localisateur exploitable pris en charge nativement.
Par exemple : l'élément `button` suivant n'a ni `id`, ni `name`, ni `class`, ni aucun autre attribut HTML standard.
![Attribut d'un élément Web](../images/web-element-attribute.png)

Pour identifier cet élément, nous pouvons utiliser le localisateur `HtmlAttribute`.

```csharp
var customDiv = new WebElementDescription(driver)
{
    Attributes = new HtmlAttribute[]
    {
        new HtmlAttribute("custom_name", "scroll_intoview"),
    }
};
```
Avec le localisateur d'attributs HTML, vous pouvez littéralement identifier n'importe quel élément en HTML. Choisir la combinaison de localisateurs la plus simple et la plus stable est essentiel pour maintenir votre script.


## Identifier plusieurs éléments Web
Avec les localisateurs ci-dessus, vous pouvez identifier un élément Web unique avec lequel interagir.

Mais vous aurez parfois besoin d'identifier plusieurs éléments, par exemple pour parcourir les éléments d'une liste ou récupérer toutes les options d'un groupe de boutons radio. Pour identifier plusieurs éléments Web, vous utiliserez exactement la même méthode.

Dans l'exemple ci-dessous, nous voulons identifier les options disponibles du groupe de boutons radio (dont toutes les options partagent le même `name`).
![Plusieurs éléments Web](../images/web-element-multielements.png)

Nous pouvons utiliser la méthode suivante pour identifier ce groupe de boutons radio et effectuer `CheckByValue` afin de sélectionner l'option CSS.
```csharp
var radioGroup = new WebElementDescription(driver)
{
    Name = "fav_language"
};

//Checks the option where value="CSS"
var check = radioGroup.CheckByValue("CSS");  

//Find all elements matches the current description (populates IWebElement of 3 options)
var elements = radioGroup.FindElements(); 
```

> [!WARNING]
> Lorsque la description d'un élément correspond à plusieurs éléments,
> l'appel de méthodes prévues pour un seul élément, comme `Click()` ou `SetValue()`, lèvera une exception InvalidSelectorException.

