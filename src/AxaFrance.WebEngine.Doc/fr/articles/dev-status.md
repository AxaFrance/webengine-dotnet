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
|AxaFrance.WebEngine.Automation|🟢|🔘|Adaptateur partagé qui associe les spécifications de localisateurs CLI/MCP aux descripteurs d'éléments Web/mobile du noyau ; fourni dans les outils CLI et MCP|

## Récentes mises à jour du framework

Il s'agit de modifications additives issues des dernières versions. Les API publiques déjà fournies par le framework restent inchangées.

| Domaine | Mise à jour |
|---|---|
| Couche d'automatisation partagée | Le CLI et MCP associent désormais les localisateurs à `WebElementDescription` / `AppElementDescription` et effectuent les actions via les méthodes sécurisées du noyau, au lieu de réimplémenter l'interaction WebDriver. |
| Actions Web | Ajout de `Check()` et `Uncheck()` à `WebElementDescription` (actions sécurisées, avec nouvelle tentative automatique). |
| Actions mobiles | Ajout de `SwipeScreen`, `LongPress`, `DragAndDropTo`, `ScrollIntoView`, `Lock`, `Unlock`, `IsLocked`, `GetOrientation`, `SetOrientation` et `UnlockSecure` à `AppElementDescription`. |
| Secrets | Ajout de `Settings.SetEncryptionKey(string)` et de la variable d'environnement `WEBENGINE_ENCRYPTION_KEY`, afin que les outils CLI/MCP puissent déchiffrer à l'exécution les valeurs produites avec la même clé, sans intégrer de clé CI dans le package de l'outil. |
| Localisateurs MCP | Les descripteurs Web ont gagné `Attributes` ; les descripteurs mobiles ont gagné `AndroidDataMatcher` et `ImageLocator`. La documentation précise désormais que les propriétés standard sont combinées avec AND et que les sélecteurs mobiles exclusifs ne constituent pas des solutions de repli. |
| Captures d'écran | Le `TakeScreenshot` de MCP renvoie un bloc de contenu image à la résolution d'origine avec `scale = 1` ; aucun repli en texte base64 et aucune bibliothèque d'imagerie. Les limites de l'instantané utilisent les mêmes coordonnées. |
| Registre MCP | Séparation en `io.github.AxaFrance/webengine-mcp` (Web, 29 outils) et `io.github.AxaFrance/webengine-mcp-mobile` (mobile, 28 outils). |
| Sécurité cloud et sur appareil | Les identifiants cloud ne sont lus que depuis les variables d'environnement ; le déverrouillage Android n'accepte qu'un code PIN chiffré (`UnlockSecure` / `--pin-secure` / `encryptedPin`), jamais en texte clair. |
| Versions des outils | Outil MCP 1.0.2, outil CLI 3.26.282.4, plugins 1.0.3 (Web/mobile) et 0.2.4 (CLI). Le site de documentation est désormais bilingue. |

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
|Check()|✔|🔘|Coche une case à cocher ou un bouton radio ; action sécurisée avec nouvelle tentative automatique|✔|
|Uncheck()|✔|🔘|Décoche une case à cocher ; action sécurisée avec nouvelle tentative automatique|✔|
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


