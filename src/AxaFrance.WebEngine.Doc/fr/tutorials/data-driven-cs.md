# Approche de test pilotée par les données (C#/.NET)

Cet article présente les étapes permettant de construire une solution d'automatisation basée sur une approche de test pilotée par les données, avec des `données de test externalisées` et une `exécution dynamique basée sur les données de test`.
Nous poursuivons à partir du projet de test précédent pour l'application http://webengine-test.azurewebsites.net/home-insurance.

# Prérequis :
* Connaître l'[approche de test pilotée par mots-clés](keyworddriven.md)
* Avoir déjà suivi le tutoriel [Approche de test pilotée par mots-clés (C#/.NET)](keyword-driven-cs.md) et disposer d'un projet fonctionnel.

# Étape 1 : Revoir la modularisation, la structure du projet et les mots-clés
La modélisation de l'application de souscription d'assurance habitation peut ressembler au schéma suivant :

![Schemas](../images/kd-schemas.png)

> [!NOTE]
> Ce tutoriel repose sur le résultat de l'[approche de test pilotée par mots-clés (C#/.NET)](keyword-driven-cs.md). Si vous ne disposez pas encore d'un projet de test piloté par mots-clés fonctionnel, veuillez d'abord suivre cet article.
>
> Le flux de travail basé sur Excel décrit ci-dessous repose sur le complément WebEngine pour Excel, désormais retiré. Les fichiers XML générés peuvent également être rédigés ou produits par un autre outil.

# Étape 2 : Identifier les variables
Dans cette étape, nous devons identifier les variables utilisées dans la solution d'automatisation des tests.
Pour enregistrer et gérer les données de test, le moyen le plus pratique est d'utiliser une feuille de calcul Excel au format WebEngine.
Vous pouvez ainsi exécuter tous vos tests directement depuis Excel avec le complément WebEngine pour Excel.

Pour plus d'informations sur les données de test Excel :
* [Complément Excel](../articles/excel-addin.md)
* [Télécharger les données de test Excel pour ce tutoriel](../files/Data-HomeInsurance.xlsx)

Les données de test comporteront 3 feuilles :
* `PARAMS` : tous les paramètres possibles d'un cas de test et leur description.
* `ENV` : les variables dépendantes de l'environnement de test, telles que l'URL du site ou le nom du serveur.
* `TEST_SUITE` : représente la suite de tests (y compris la liste des cas de test).


Pour ce test, nous avons élaboré les données de test suivantes
# [PARAMS](#tab/param)
Décrit tous les paramètres de test

![Test Parameters](../images/dd-excelparam.png)
# [ENV](#tab/env)
Ici, nous listons toutes les variables dépendantes de l'environnement de test, telles que les URL.

Si vous avez plusieurs environnements de test, vous pouvez lister toutes les données avec un préfixe ou un suffixe

![Excel ENV](../images/dd-excelenv.png)
# [TEST_SUITE](#tab/testsuite)
Dans les données de test, nous spécifierons les cas de test et les données utilisées pour chaque cas de test.

Par exemple : notre suite de tests comportera 3 cas de test, couvrant Appartement, Maison et Appartement avec antécédent d'accident.
À partir de la feuille de calcul, nous voyons clairement comment les paramètres sont utilisés et nous avons une idée de la couverture de test de chaque paramètre.
Pour augmenter la couverture de test, il suffit de créer de nouvelles colonnes sans avoir à modifier le script de test.

![Test Data](../images/dd-exceldata.png)
***

> [!NOTE]
> Il n'est pas nécessaire de développer tous les paramètres et variables pour chaque cas de test.
> La solution peut être améliorée au fil du temps en augmentant la couverture de test en largeur (en augmentant le nombre de cas de test) et en profondeur (en augmentant le nombre de paramètres de test).

# Étape 3 : Utiliser les paramètres de test dans le script
## 3.1 : Importer les paramètres de test depuis EXCEL
La fonction du complément WebEngine -> Tools -> Code Generation peut générer pour vous une classe C# `ParameterList` contenant tous les paramètres de test avec leurs descriptions sous forme de commentaires

![Excel Code Generation](../images/excel-code-generation.png)

# [Pourquoi utiliser ParameterList](#tab/why-parameter-list)
L'utilisation de la liste de paramètres présente les avantages suivants :
* Bénéficier de la complétion automatique du code proposée par les outils de développement.
* Comprendre la signification d'un paramètre grâce aux commentaires.
* Éviter les erreurs de type dans le script de test.

# [Contenu de ParameterList](#tab/content-parameter-list)
[!code-csharp[Main](../../Samples.DataDriven/Parameterlist.cs "ParameterList")]
***

## 3.2 : Utiliser les variables dans le script
Dans les actions, vous pouvez utiliser `EnvironmentVariables.Current.GetValue("NAME")` pour récupérer la valeur d'une variable d'environnement (listée dans la feuille ENV) et la fonction `GetParameter("NAME")` pour récupérer les données de test.

Par exemple, par rapport à l'action de connexion codée en dur, le mot-clé `Login` ressemble maintenant à l'extrait de code suivant :

* Nous récupérons le paramètre `Environment` depuis les données de test
* Nous récupérons `URL` depuis les variables d'environnement.
* Nous remplissons `username` et `password` avec les valeurs des paramètres `Username` et `Password`
Cette action peut effectuer toutes les opérations nécessaires selon les données de test fournies.

# [Login.cs (codé en dur)](#tab/login-hc)
[!code-csharp[Main](../../Samples.KeywordDriven/Actions/Login.cs "Login")]
# [Login.cs (piloté par les données)](#tab/login-dd)
[!code-csharp[Main](../../Samples.DataDriven/Actions/Login.cs "Login")]
***

# Étape 4 : Script de test piloté par les données

En répétant l'étape 3.2 sur chaque mot-clé, vous pouvez éliminer complètement les données de test codées en dur.
Mais cela ne suffit parfois pas, car la procédure de test peut changer en fonction des données de test.

## 4.1 Gérer le déroulement du test piloté par les données
Dans notre application, `home type` peut valoir `apartment` ou `house` ; selon sa valeur,
les formulaires seront différents.

Notre script doit implémenter cette logique pilotée par les données de test : lorsque le type est `apartment`, le script remplit le formulaire pour un appartement ; sinon, il remplit le formulaire pour une maison.

Cette logique est implémentée dans le mot-clé `HomeDetails` : selon la valeur du type de logement, une sous-action différente est exécutée.
[!code-csharp[Main](../../Samples.DataDriven/Actions/HomeDetails.cs "Home Details")]

## 4.2 Gérer les actions facultatives dans le script
Il arrive qu'une partie du script de test soit facultative selon les données de test.

Prenons la page des antécédents pour exemple : lorsque l'utilisateur coche `no`, il n'y a rien de plus à faire. Mais lorsqu'il coche `yes`, il doit saisir les détails. Cette logique peut être codée dans une instruction `if` :

# [Page des antécédents](#tab/antecedent)
![Antecedent WebPage](../images/dd-antecedent.png)
# [Mot-clé Antecedent.cs](#tab/antecedent-code)
[!code-csharp[Main](../../Samples.DataDriven/Actions/Antecedents.cs "Login")]
***

Vous pouvez également contrôler des actions facultatives telles que les vérifications.

## 4.3 Résumé
Grâce aux techniques ci-dessus, vous pouvez contrôler le déroulement du test ou les actions facultatives à l'aide de données externes.
Cela signifie que si chaque mot-clé est implémenté comme dans les exemples ci-dessus,
vous pouvez exécuter les tests avec n'importe quelle combinaison de données sans avoir à modifier et mettre à jour le code.

En général, les contrôles simples peuvent être implémentés avec une instruction `if`. Mais lorsque le contrôle de flux devient complexe, il est recommandé de séparer ces logiques en sous-actions afin de maintenir une complexité raisonnable pour chaque action.

# Étape 5 : Suite de tests dynamique pilotée par les données
Nous avons amélioré chaque mot-clé et, techniquement, nous pouvons exécuter un cas de test avec n'importe quelle combinaison de données de test.
Mais il reste un dernier problème : la suite de tests est toujours codée en dur.

La suite de tests ne contient qu'un seul cas de test et nous ne l'avons pas associé aux données de test :

Nous allons maintenant corriger cela en modifiant la fonction `getTestCases` afin qu'elle génère dynamiquement les cas de test à partir des données de test fournies.

# [Suite de tests (codée en dur)](#tab/ts-hardcoded)

L'exemple précédent utilise une suite de tests codée en dur : les données de test ne sont pas utilisées et la liste des cas de test est fixe.

[!code-csharp[Main](../../Samples.KeywordDriven/TestSuite.cs "TestSuite")]
# [Suite de tests (dynamique)](#tab/ts-dynamic)

Dans cet exemple, nous initialiserons les cas de test avec les données fournies.
Comme le montre le fichier de données de test Excel utilisé en exemple, le code suivant doit générer 3 cas de test lors de l'exécution.

[!code-csharp[Main](../../Samples.DataDriven/TestSuite.cs "TestSuite")]
***

# Étape 6 : Exporter les données de test
Revenez maintenant aux données de test Excel et exportez les données de test et les variables d'environnement.
Enregistrez-les au même niveau que WebRunner.exe et votre assembly de test.

![Exportdata Menu](../images/dd-exportdata-menu.png)

Nous pouvons voir ces deux fichiers dans le dossier `/bin/debug/.net6.0-windows`, avec les autres fichiers liés à la solution de test.

> Selon la version de .NET Framework utilisée, le nom du dossier peut varier.

![Export data](../images/dd-exportdata.png)

# Étape 7 : Déboguer et exécuter les cas de test
Comme dans l'article précédent, vous devez configurer les propriétés du projet pour lancer WebRunner avec les paramètres appropriés.

Cliquez avec le bouton droit sur le projet -> Propriétés -> Débogage -> Open debug launch profiles UI
Supprimez le profil existant et créez un nouveau `Executable profile`

![Debug profile](../images/dd-debugprofile.png)

Cette fois, nous fournirons 2 paramètres supplémentaires :
* `-data:` pour fournir les données de test
* `-env:` pour fournir les variables d'environnement

Nous sommes maintenant prêts.

Lancez votre projet ; nous pouvons voir le test s'exécuter jusqu'à l'affichage du rapport de test :
![Report](../images/dd-report.png)

Si une erreur survient dans le script de test, vous pouvez définir un point d'arrêt dans le code et déboguer le script ligne par ligne.

# Étape 8 : Exécuter les tests directement depuis EXCEL
Il est également possible d'exécuter les tests directement depuis EXCEL. L'avantage est que vous pouvez exécuter un ou plusieurs tests par sélection.
Mais avant de lancer les tests via EXCEL, vous devez indiquer au complément WebEngine où se trouve votre solution d'automatisation.

Cela peut être configuré dans les paramètres :
`WebEngine` -> `Settings`

![Excel Settings](../images/dd-excelsettings.png)

* **Export Directory** : le dossier où les données de test et les variables d'environnement doivent être exportées.
* **WebRunner Directory** : le dossier où `webrunner.exe` ou `webrunner.jar` se trouve avec votre solution de test.
En général, le dossier de sortie de votre projet de test dans `bin\\debug`
* **Test Assembly** : la bibliothèque compilée contenant votre script de test. Par défaut, son nom est `<project_name>.dll` pour un projet C# et `<project_name>.jar` pour Java.

Une fois les paramètres définis, nous pouvons exécuter directement un nombre quelconque de tests :
Par exemple : exécuter `TEST_02` :

# [Sélectionner un test](#tab/run-step-1)
Sélectionnez la cellule `TEST_02_Home_NoAntecedents`

![Dd Step1](../images/dd-step1.png)
# [Lancer le test](#tab/run-step-2)
Cliquez sur `Launch Test`

![Dd Step2](../images/dd-step2.png)
# [Sélectionner le navigateur](#tab/run-step-3)
Choisissez un navigateur de bureau, par exemple `Firefox`. Cliquez ensuite sur `Start`

![Dd Step3](../images/dd-step3.png)
# [Observer l'exécution du test](#tab/run-step-4)
Vous pouvez voir le framework exécuter Test_02 sur Firefox :

![Dd Step4](../images/dd-step4.png)
***

> [!NOTE]
> Lorsque les tests sont exécutés directement depuis Excel, WebRunner n'est pas associé au débogueur de Visual Studio. Il n'est donc pas possible de déboguer le code ligne par ligne.
> Si vous souhaitez déboguer un cas de test ou une action particulière, vous pouvez utiliser le complément Excel pour exporter ce cas de test spécifique, puis lancer le projet dans Visual Studio.

# Conclusion
Félicitations ! Vous êtes arrivé jusqu'ici et disposez d'une solution de test dynamique pilotée par les données pour votre application.

Vous pouvez désormais étudier la couverture de test et développer d'autres cas de test, si nécessaire, dans deux directions :
* En largeur : développer des cas de test supplémentaires avec de nouvelles combinaisons de données de test.
Cela peut être fait exclusivement dans Excel, sans avoir à modifier le code ni le projet de test.
* En profondeur : si nous souhaitons effectuer davantage de vérifications ou couvrir plus de fonctionnalités, nous devrons mettre à jour les mots-clés concernés ou ajouter un nouveau mot-clé, puis externaliser les données de test pour ces nouveaux codes.
