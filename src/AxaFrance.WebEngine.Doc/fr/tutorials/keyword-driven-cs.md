# Approche de test pilotée par mots-clés (C#/.NET)
Cet article présente les étapes permettant de construire une solution d'automatisation basée sur l'approche de test pilotée par mots-clés avec le framework WebEngine.
Veuillez consulter [l'approche de test pilotée par mots-clés](keyworddriven.md) pour plus d'informations sur cette approche.

Considérons que nous construisons une solution d'automatisation de tests pour l'application de souscription d'assurance habitation : http://webengine-test.azurewebsites.net/home-insurance

## Étape 1 : Analyse et modélisation
Dans cette étape, nous analysons l'application testée, créons des cas d'utilisation et des actions de haut niveau (mots-clés), en gardant à l'esprit que ces actions peuvent être réutilisées dans différents cas de test.

Par exemple, nous pouvons décomposer le scénario de souscription d'assurance en plusieurs mots-clés d'actions de haut niveau :
* Login
* Search Prospect
* Underwriting
* Choose offer and options
* Validate contract
* Logout

Pour l'action Underwriting, il y a 3 étapes :
* Localisation du logement
* Détails selon le type de logement : **Appartement** ou **Maison**.
* Et les antécédents s'il y en a

La modélisation de l'application de souscription d'assurance habitation peut ressembler au schéma suivant :

![Schemas](../images/kd-schemas.png)

Avec la modélisation, il est également nécessaire de définir les données de test à utiliser pour chaque mot-clé. Ces données de test sont manipulées dans l'application testée et permettent également de vérifier les résultats attendus.

## Étape 2 : Initialiser le projet de test avec le framework WebEngine
### 2.1 Créer un projet de bibliothèque de classes
Créez une nouvelle bibliothèque de classes avec Visual Studio.

![Kd Classlibrary](../images/kd-classlibrary.png)

> [!NOTE]
> Le type de projet peut être `Class Library (.NET Framework)` basé sur .NET 4.8 ou `Class Library` basé sur .NET Core

### 2.2 Installer les packages NuGet requis
Pour construire une solution d'automatisation de tests avec l'approche pilotée par mots-clés, vous avez besoin des composants suivants :
* `AxaFrance.WebEngine` - Requis
* `AxaFrance.WebEngine.Web` - Requis
* `AxaFrance.WebEngine.Runner` - Requis
* `AxaFrance.WebEngine.MobileApp` - Facultatif, uniquement pour les applications natives Android et iOS
* `AxaFrance.WebEngine.ReportViewer` - Facultatif, permet de consulter le rapport localement.

### 2.3 Initialiser la structure du projet
Un projet de test WebEngine typique présente la structure suivante :
<table>
<tr>
<td width="40%" style="text-align:center">

![Project Structure](../images/tc-projectstructure.png)

</td>
<td>

#### Actions
Ce dossier contient tous les mots-clés d'action.

#### Page Models
Ce dossier contient tous les page models.
Il est recommandé de créer un page model par page Web (ou écran).
Si une page Web contient trop d'éléments d'interface à manipuler pendant le test, vous pouvez également les répartir dans différents page models.

#### Test Cases
Définit les cas de test en réutilisant les mots-clés d'action.
Un cas de test peut être réutilisé plusieurs fois avec des données de test différentes (combinaison avec l'approche pilotée par les données)

#### Test Suite
Le point d'entrée du projet de test. Il liste les cas de test à exécuter.
</td>
</tr>
</table>

### 2.4 Définir les page models
Comme pour les autres méthodes, il est recommandé d'utiliser un page model pour séparer l'identification des objets du script de test.

Veuillez consulter [Organiser les éléments d'interface avec un Page Model](page-model.md)
* Pour une application Web, utilisez [WebElementDescription](web-elements.md)
* Pour une application mobile native, utilisez [AppElementDescription](app-elements.md)

Dans cet exemple, nous définirons un model par page.
* Veuillez consulter la section [Implémentation du mot-clé Login](#implémentation-du-mot-clé-login)


### 2.5 Définir les cas de test
Le cas de test hérite de <xref:AxaFrance.WebEngine.Web.TestCaseWeb> pour disposer des comportements courants des tests Web, tels que : la vérification du WebDriver, l'ouverture du navigateur avant le test et sa fermeture après le test.
Il définit également quels mots-clés seront exécutés les uns après les autres. Selon la modélisation, le cas de test ressemblera à l'extrait de code suivant :

  [!code-csharp[Main](../../Samples.KeywordDriven/TestCases/TC_InsuranceQuote.cs "Test Case")]

## Étape 3 : Développer les scripts de test
Nous entrons maintenant dans la partie la plus intéressante : développer les scripts de test. Cela consiste à implémenter chaque mot-clé d'action par un script de test. Dans cet article, nous présenterons l'implémentation de 2 mots-clés :
`Login` et `Underwriting`

`Login` est un mot-clé normal qui effectue les actions suivantes :
* Se connecter à l'application.
* Remplir le nom d'utilisateur dans la zone de texte
* Remplir le mot de passe dans la zone de texte
* Cliquer sur le bouton "Login"
* Vérifier que la connexion a réussi

Cette action nécessite 3 paramètres : l'`URL` de l'application, `Username` et `Password`

`Underwriting` est un mot-clé complexe. Pour améliorer la lisibilité et la maintenabilité de la solution, ce mot-clé sera divisé en 3 sous-actions.

> [!NOTE]
> Dans ce tutoriel, nous utiliserons des données de test codées en dur à des fins de démonstration.
>
> Les données de test externalisées et la suite de tests dynamique seront abordées dans [l'approche de test pilotée par les données](data-driven-cs.md)

### Implémentation du mot-clé `Login`
Pour implémenter le mot-clé Login, nous devons analyser la page de connexion.
# [Page Web](#tab/webpage-login)
Dans ce mot-clé, le script doit accéder à 3 éléments Web : le nom d'utilisateur, le mot de passe et le bouton de connexion, et **important** le quatrième : le message d'erreur.

Utilisez les `Developer Tools` du navigateur ; créons un page model `PageLogin.cs`

![Login Web page](../images/kd-login-web.png)

# [Page Model](#tab/model-login)
Voici l'extrait de code de `PageLogin.cs`. Comme nous pouvons le voir, grâce aux descriptions d'éléments, il est moins nécessaire de commenter chaque chose si le nom du page model et celui des éléments Web sont bien choisis.

[!code-csharp[Main](../../Samples.KeywordDriven/PageModels/PageLogin.cs "Test Case")]
Le page model sera utilisé dans le mot-clé `Login.cs`

# [Mot-clé d'action](#tab/action-login)
Dans le script du mot-clé d'action, nous naviguons vers l'URL de l'application.
Puis nous initialisons une nouvelle instance du page model en lui passant l'objet WebDriver actif.
Ensuite, nous remplissons le login et le mot de passe, cliquons sur le bouton de connexion et vérifions qu'aucun message d'erreur n'est affiché.

Tous les mots-clés d'action doivent hériter de <xref:AxaFrance.WebEngine.SharedActionBase>. Pour un mot-clé Web, héritez de <xref:AxaFrance.WebEngine.Web.SharedActionWeb>, puis implémentez les méthodes `DoAction` et `DoCheckpoint`.

[!code-csharp[Main](../../Samples.KeywordDriven/Actions/Login.cs "Test Case")]
***



### Implémentation du mot-clé `Underwriting`

Le mot-clé Underwriting est complexe, car nous devons saisir de nombreuses données dans le formulaire pour obtenir un devis d'assurance. Nous simplifierons donc le sujet en divisant ce mot-clé en plusieurs mots-clés de niveau inférieur :
* Préciser la localisation du logement
* Remplir les détails du logement selon son type (Maison ou Appartement)
* Remplir les antécédents (accidents précédemment déclarés)

# [Action Underwriting](#tab/action-underwriting)
Comme nous pouvons le voir, l'implémentation de l'action Underwriting consiste simplement à dispatcher vers les sous-actions. Vous pouvez maintenant implémenter chacune des sous-actions, ce qui est beaucoup plus facile à faire.
[!code-csharp[Main](../../Samples.KeywordDriven/Actions/Underwriting.cs "Unterwriting")]

# [Action HomeLocation](#tab/home-location)
La sous-action Home location est appelée par l'action Underwriting. Une sous-action peut être utilisée lorsque le mot-clé d'action est trop complexe.

[!code-csharp[Main](../../Samples.KeywordDriven/Actions/HomeLocation.cs "Home Location")]

# [Action HomeDetails](#tab/home-details)
La sous-action Home Details est appelée par l'action Underwriting. Une sous-action peut être utilisée lorsque le mot-clé d'action est trop complexe. Comme vous pouvez le voir, cette action appelle une autre sous-action selon le type de logement (Appartement ou Maison)

[!code-csharp[Main](../../Samples.KeywordDriven/Actions/HomeDetails.cs "Test Case")]

# [Action Antecedentes](#tab/antecedentes)
[!code-csharp[Main](../../Samples.KeywordDriven/Actions/Antecedents.cs "Test Case")]
***

Nous pouvons maintenant utiliser cette technique pour implémenter d'autres mots-clés d'action et créer des page models si nécessaire.

## Étape 4 : Définir la suite de tests
Une suite de tests définit une liste de cas de test à exécuter.
Un cas de test peut être utilisé plusieurs fois avec des données de test différentes.
Un seul `TestSuite` est autorisé par projet.

Dans cet exemple, nous n'utilisons pas de données de test externalisées ; toutes les données de test sont codées en dur dans le mot-clé d'action.
Dans ce cas, nous fournirons une liste codée en dur de cas de test avec le nom :

[!code-csharp[Main](../../Samples.KeywordDriven/TestSuite.cs "Test Case")]

> [!NOTE]
> L'utilisation de données de test codées en dur et d'une liste de cas de test codée en dur est uniquement destinée à la démonstration.
> Dans un projet réel, il est fortement recommandé d'utiliser des variables dans chaque mot-clé et d'exécuter les tests de manière dynamique pilotée par des données externes.
> Veuillez consulter [l'approche de test pilotée par les données](data-driven-cs.md) une fois ce tutoriel terminé.

## Étape 5 : Déboguer et exécuter
Pour lancer ou déboguer votre solution, vous devez configurer les propriétés du projet afin de lancer `WebRunner` avec les paramètres appropriés.

![Launch Webrunner](../images/kd-launch-webrunner.png)

Vous pouvez ensuite définir des points d'arrêt dans le code pour déboguer pas à pas.
Pour plus d'informations sur `WebRunner`, veuillez consulter [WebRunner](../articles/webrunner.md)

> [!NOTE]
> Lorsque les données de test sont externalisées, vous pouvez exécuter les cas de test dynamiquement depuis Excel via le complément WebEngine pour Excel.
> Pour plus d'informations sur l'ancien complément Excel, veuillez consulter [Utilisation du complément WebEngine pour Excel](../articles/excel-addin.md)

## Visualiser les rapports
Après l'exécution, le journal est généré dans le dossier indiqué. Vous pouvez l'ouvrir avec `ReportViewer` pour voir la structure, les détails et même les captures d'écran :

![Viewreport](../images/kd-viewreport.png)

Lors de l'exécution des tests avec `WebRunner`, vous pouvez ajouter `-showReport` pour démarrer ReportViewer après l'exécution des tests.


## Résumé
Comme vous pouvez le voir, cette méthode prend plus de temps pour automatiser le premier cas de test. Mais à long terme, vous disposez d'un projet de test bien structuré et modélisé, plus facile à améliorer et à maintenir. Nous recommandons cette approche pour les scénarios de bout en bout complexes.

MAIS ce n'est pas terminé. Dans ce tutoriel, tout est codé en dur :
* L'URL est codée en dur ; vous souhaiterez peut-être tester dans plusieurs environnements de test
* Les données de test sont codées en dur ; vous souhaiterez peut-être exécuter le cas de test avec d'autres combinaisons de données de test
* La suite de tests est codée en dur ; vous souhaiterez peut-être exécuter un, plusieurs ou tous les cas de test selon les besoins.
* La logique est codée en dur ; vous souhaiterez peut-être modifier une partie de la logique du script selon les données de test.
Dans l'article suivant [Approche pilotée par les données](data-driven-cs.md), nous convertirons toutes ces parties codées en dur en éléments dynamiques.

> [!NOTE]
> Le projet d'exemple de cet article se trouve dans Samples.KeywordDriven
