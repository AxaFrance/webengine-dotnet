# État de développement du framework

## Composants du framework WebEngine

|Composant|.NET|Java|Description|
|---------|----|----|-----------|
|AxaFrance.WebEngine|🟢|🟢|Fournit les structures de données de base utilisées dans un projet d'automatisation|
|AxaFrance.WebEngine.Web|🟢|🟢|Fournit des fonctionnalités pour tester les applications Web sur navigateurs de bureau et mobiles (basé sur Selenium 4)|
|AxaFrance.WebEngine.MobileApp|🟢|🔘|Fournit des fonctionnalités pour tester les applications mobiles natives et hybrides sur Android et iOS (basé sur Appium)|
|AxaFrance.WebEngine.Mcp|🟢|🔘|Serveur MCP exposant les capacités de Selenium et Appium aux assistants IA (par exemple GitHub Copilot)|
|AxaFrance.WebEngine.ExcelAddin|??|??|Complément Excel-DNA permettant de gérer les données de test et de lancer des exécutions WebRunner pilotées par les données|
|AxaFrance.WebEngine.Runner (WebRunner)|🟢|🟢|Exécute des tests automatisés selon une approche pilotée par mots-clés|
|AxaFrance.WebEngine.ReportViewer|🟢|🟢|Permet de consulter les rapports de test (version unique pour les versions .NET et Java du framework)|

## Actions sur les éléments Web (Via <xref:AxaFrance.WebEngine.Web.WebElementDescription>)
Ces actions sont disponibles pour WebElementDescription. Veuillez noter que certaines actions ont une signification différente sur les navigateurs de bureau et mobiles.

La mention `Synchronized` signifie que l'action est sécurisée par le framework. Si l'action échoue en raison d'un rechargement de la page ou d'une mise à jour du DOM par des scripts JavaScript, les actions sont automatiquement retentées. Cette fonctionnalité améliore nettement la lisibilité du script de test (code) et réduit les efforts de maintenance.



|Action|.NET|Java|Description|Synchronized|
|---------|----|----|-----------|--------|
|FindElement()|✔|✔|Recherche un élément Web unique correspondant à la description actuelle.|✔|
|FindElement(By)|✔|✔ |Recherche un sous-élément de l'élément Web actuel|✔|
|FindElements()|✔|✔|Recherche un ou plusieurs éléments Web correspondant à la description actuelle (par exemple les options d'un élément `select` ou les boutons d'un même `radio button group`)|✔|
|FindElements(By)|✔|✔|Recherche un ou plusieurs sous-éléments de l'élément Web unique actuel|✔|
|Exists()|✔|✔|Vérifie si un élément Web existe dans le DOM|✔|
|Clear()|✔|✔|Efface la valeur de l'élément (pour les champs de texte, les zones de texte et les champs de mot de passe)|✔|
|Click()|✔|✔|Clique sur l'élément Web|✔|
|CheckByValue(String)|✔|✔|Sélectionne une option d'un groupe de boutons radio selon l'attribut HTML `value`. La description actuelle correspond à tous les boutons radio du même groupe|✔|
|DragAndDropTo(ElementDescription)|✔|✔|Glisse l'élément actuel et le dépose sur un autre élément (fonctionne uniquement sur navigateur de bureau)|✔|
|GetAttribute(string)|✔|✔|Obtient la valeur de l'attribut HTML indiqué|✔|
|GetInnerHtml()|✔|✔|Obtient la valeur de l'attribut HTML `innerHTML`|✔|
|GetOuterHtml()|✔|✔|Obtient la valeur de l'attribut HTML `outerHTML`|✔|
|GetScreenshot()|✔|✔|Génère une screenshot de la page Web actuelle||
|MouseHover()|✔|✔|Place la souris sur un élément donné (bureau uniquement ; sur les appareils mobiles, un clic est effectué à la place.)|✔|
|RightClick()|✔|✔|Effectue un clic droit sur un élément. Sur les appareils mobiles, un appui long est effectué|✔|
|ScrollIntoView()|✔|✔|Fait défiler l'écran jusqu'à ce que l'élément soit visible dans la zone d'affichage actuelle||
|SendKeys(string)|✔|✔|Envoie le texte à un élément de type champ de texte (champ de texte, zone de texte ou champ de mot de passe)|✔|
|SetSecure(String)|✔|✔|Prend des données chiffrées et définit la valeur d'un champ de mot de passe (fonctionne uniquement sur les champs de mot de passe)|✔|
|SetValue(string)|✔|✔|Efface la valeur actuelle d'un élément de type champ de texte et la remplace par la valeur fournie (pour les champs de texte, les zones de texte et les champs de mot de passe)|✔|
|GetText()|✔|✔|Obtient la propriété de texte de l'élément (pour les champs de texte et les zones de texte)|✔|
|Value|✔|✔|Obtient l'attribut `value` de l'élément (généralement dans les formulaires HTML)|✔|
|IsSelected|✔|✔|Vérifie si l'élément Web est sélectionné. S'applique uniquement aux cases à cocher, aux options d'un élément select et aux boutons radio|✔|
|IsEnabled|✔|✔|Vérifie si l'élément Web est activé||
|IsDisplayed|✔|✔|Vérifie si l'élément Web est visible (dans la zone d'affichage ou non sur les appareils mobiles)||
|IsVisibleInViewPort|✔|✔|Vérifie si l'élément Web est visible dans la zone d'affichage actuelle||
|AsSelect()|✔|✔|Convertit l'élément Web en `SelectElement`||
|SelectByIndex(Int32)|✔|✔|Considère que l'élément Web actuel est un `select` et choisit une option selon son index|✔|
|SelectByText(String)|✔|✔|Considère que l'élément Web actuel est un `select` et choisit une option selon le texte affiché|✔|
|SelectByValue(String)|✔|✔|Considère que l'élément Web actuel est un `select` et choisit une option selon l'attribut `value`|✔|


