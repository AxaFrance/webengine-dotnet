# Approche de test pilotée par les données (Java/Spring boot)

Cet article présente les étapes permettant de construire une solution d'automatisation basée sur une approche de test pilotée par les données, avec des `données de test externalisées` et une `exécution dynamique basée sur les données de test`.
Nous poursuivons à partir du projet de test précédent pour l'application http://webengine-test.azurewebsites.net/home-insurance.

# Prérequis :
* Connaître l'[approche de test pilotée par mots-clés](keyworddriven.md)
* Avoir déjà suivi le tutoriel [Approche de test pilotée par mots-clés (Java/Spring boot)](keyword-driven-java.md) et disposer d'un projet fonctionnel.

# Étape 1 : Revoir la modularisation, la structure du projet et les mots-clés
La modélisation de l'application de souscription d'assurance habitation peut ressembler au schéma suivant :

![Schemas](../images/kd-schemas.png)

> [!NOTE]
> Ce tutoriel repose sur le résultat de l'[approche de test pilotée par mots-clés (Java/Spring boot)](keyword-driven-java.md). Si vous ne disposez pas encore d'un projet de test piloté par mots-clés fonctionnel, veuillez d'abord suivre cet article.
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

![](../images/dd-excel-param-java.png)



# [ENV](#tab/env)
Ici, nous listons toutes les variables dépendantes de l'environnement de test, telles que les URL.

Si vous avez plusieurs environnements de test, vous pouvez lister toutes les données avec un préfixe ou un suffixe

![](../images/dd-excelenv-java.png)


# [TEST_SUITE](#tab/testsuite)
Dans les données de test, nous spécifierons les cas de test et les données utilisées pour chaque cas de test.

Par exemple : notre suite de tests comportera 3 cas de test, couvrant Appartement, Maison et Appartement avec antécédent d'accident.
À partir de la feuille de calcul, nous voyons clairement comment les paramètres sont utilisés et nous avons une idée de la couverture de test de chaque paramètre.
Pour augmenter la couverture de test, il suffit de créer de nouvelles colonnes sans avoir à modifier le script de test.

![](../images/dd-exceldata-java.png)
***

> [!NOTE]
> Il n'est pas nécessaire de développer tous les paramètres et variables pour chaque cas de test.
> La solution peut être améliorée au fil du temps en augmentant la couverture de test en largeur (en augmentant le nombre de cas de test) et en profondeur (en augmentant le nombre de paramètres de test).

# Étape 3 : Utiliser les paramètres de test dans le script
## 3.1 : Importer les paramètres de test depuis EXCEL
La fonction du complément WebEngine -> Tools -> Code Generation peut générer pour vous une classe Java `ParameterList` contenant tous les paramètres de test avec leurs descriptions sous forme de commentaires

![Excel Code Generation](../images/excel-code-generation.png)

# [Pourquoi utiliser ParameterList](#tab/why-parameter-list)
L'utilisation de la liste de paramètres présente les avantages suivants :
* Bénéficier de la complétion automatique du code proposée par les outils de développement.
* Comprendre la signification d'un paramètre grâce aux commentaires.
* Éviter les erreurs de type dans le script de test.

# [Contenu de ParameterList](#tab/content-parameter-list)
Vous devez ensuite répartir le code en deux classes pour des raisons de maintenabilité

```java
package fr.axa.automation.parameter;

public class EnvironnementVariable {
    public static final String  URL = "URL";
    public static final String  LOGIN = "LOGIN";
    public static final String  PASSWORD = "PASSWORD";
}
```

```java
package fr.axa.automation.parameter;

public class DataVariable {
    public static final String  PROSPECT_NAME = "Nicolas";
}
```
***

## 3.2 : Utiliser les variables dans le script
Dans les actions, vous pouvez utiliser la constante `EnvironnementVariable.URL` pour récupérer la valeur URL d'une variable d'environnement et la constante `DataVariable.PROSPECT_NAME` pour récupérer les données de test.

Par exemple, par rapport à l'action de connexion codée en dur, le mot-clé `Login` ressemble maintenant à l'extrait de code suivant :

* Nous récupérons le paramètre `Environment` depuis les données de test
* Nous récupérons `URL` depuis les variables d'environnement.
* Nous remplissons `username` et `password` avec les valeurs des paramètres `Username` et `Password`
  Cette action peut effectuer toutes les opérations nécessaires selon les données de test fournies.

# [Login.java (codé en dur)](#tab/login-hc)
```java
package fr.axa.automation.action;

import fr.axa.automation.model.LoginModel;
import fr.axa.automation.parameter.EnvironnementVariable;
import fr.axa.automation.webengine.core.AbstractActionWebBase;
import lombok.AccessLevel;
import lombok.experimental.FieldDefaults;

@FieldDefaults(level = AccessLevel.PRIVATE)
public class LoginAction extends AbstractActionWebBase {
  LoginModel loginModel;

  public LoginAction() {
  }

  @Override
  public void doAction() throws Exception {   
    loginModel = new LoginModel(getWebDriver());
    getWebDriver().get("http://webengine-test.azurewebsites.net/home-insurance/");
    loginModel.getLogin().sendKeys("login");
    loginModel.getPassword().sendKeys("pwd");
    screenShot();
    loginModel.getButton().click();
    addInformation("First step succeed");
  }

  @Override
  public boolean doCheckpoint() throws Exception {
    return true;
  }
}
```
# [Login.java (piloté par les données)](#tab/login-dd)
```java
package fr.axa.automation.action;

import fr.axa.automation.model.LoginModel;
import fr.axa.automation.parameter.EnvironnementVariable;
import fr.axa.automation.webengine.core.AbstractActionWebBase;
import lombok.AccessLevel;
import lombok.experimental.FieldDefaults;

@FieldDefaults(level = AccessLevel.PRIVATE)
public class LoginAction extends AbstractActionWebBase {
  LoginModel loginModel;

  public LoginAction() {
  }

  @Override
  public void doAction() throws Exception {

    String url = getEnvironnementValueWithException(EnvironnementVariable.URL); // URL Define in env.xml file
    String login = getEnvironnementValueWithException(EnvironnementVariable.LOGIN); // URL Define in env.xml file
    String pwd = getEnvironnementValueWithException(EnvironnementVariable.PASSWORD); // URL Define in env.xml file
    loginModel = new LoginModel(getWebDriver());
    getWebDriver().get(url);
    loginModel.getLogin().sendKeys(login);
    loginModel.getPassword().sendKeys(pwd);
    screenShot();
    loginModel.getButton().click();
    addInformation("First step succeed");
  }

  @Override
  public boolean doCheckpoint() throws Exception {
    return true;
  }
}
```
***

# Étape 4 : Script de test piloté par les données

En répétant l'étape 3.2 sur chaque mot-clé, vous pouvez éliminer complètement les données de test codées en dur.
Mais cela ne suffit parfois pas, car la procédure de test peut changer en fonction des données de test.

## 4.1 Gérer le déroulement du test piloté par les données
Dans notre application, `home type` peut valoir `apartment` ou `house` ; selon sa valeur,
les formulaires seront différents.

Notre script doit implémenter cette logique pilotée par les données de test : lorsque le type est `apartment`, le script remplit le formulaire pour un appartement ; sinon, il remplit le formulaire pour une maison.

Cette logique est implémentée dans le mot-clé `HomeAction` : selon la valeur du type de logement, une sous-action différente est exécutée.
package fr.axa.automation.action;

```java
package fr.axa.automation.action;

import fr.axa.automation.model.HomeDetailModel;
import fr.axa.automation.parameter.DataVariable;
import fr.axa.automation.webengine.core.AbstractActionWebBase;
import lombok.AccessLevel;
import lombok.experimental.FieldDefaults;

@FieldDefaults(level = AccessLevel.PRIVATE)
public class homeDetailTypeAppartmentAction extends AbstractActionWebBase {
  HomeDetailModel homeDetailModel;

  public homeDetailTypeAppartmentAction() {
  }

  @Override
  public void doAction() throws Exception {
    String totalFloor = getParameterWithException(DataVariable.TOTAL_FLOOR);
    String floorNumber = getParameterWithException(DataVariable.FLOOR_NUMBER);
    homeDetailModel = new HomeDetailModel(getWebDriver());
    homeDetailModel.getTypeHomeAppartment().click();
    homeDetailModel.getTotalFloor().selectByValue(totalFloor);
    homeDetailModel.getFloorNumber().sendKeys(floorNumber);
    screenShot();
    addInformation("Home subscription step succeed");
  }

  @Override
  public boolean doCheckpoint() throws Exception {
    return true;
  }
}
```


## 4.3 Résumé
Grâce aux techniques ci-dessus, vous pouvez contrôler le déroulement du test ou les actions facultatives à l'aide de données externes.
Cela signifie que si chaque mot-clé est implémenté comme dans les exemples ci-dessus,
vous pouvez exécuter les tests avec n'importe quelle combinaison de données sans avoir à modifier et mettre à jour le code.

En général, les contrôles simples peuvent être implémentés avec une instruction `if`. Mais lorsque le contrôle de flux devient complexe, il est recommandé de séparer ces logiques en sous-actions afin de maintenir une complexité raisonnable pour chaque action.

# Étape 5 : Suite de tests pilotée par les données
Nous avons amélioré chaque mot-clé et, techniquement, nous pouvons exécuter un cas de test avec n'importe quelle combinaison de données de test.

# [Suite de tests](#tab/ts-code)

```java
package fr.axa.automation.testsuite;

import fr.axa.automation.testcase.SubscriptionTypeAppartmentTestCase;
import fr.axa.automation.webengine.core.AbstractTestSuite;
import fr.axa.automation.webengine.core.ITestCase;

import java.util.AbstractMap;
import java.util.ArrayList;
import java.util.List;

public class TestSuite extends AbstractTestSuite {

    public static final String SUBSCRIPTION_HOME = "SUBSCRIPTION_HOME"; //Test case defined in data.xml

    @Override
    public List<AbstractMap.SimpleEntry<String, ? extends ITestCase>> getTestCaseList() {
        List<AbstractMap.SimpleEntry<String, ? extends ITestCase>> testCaseList = new ArrayList();
        testCaseList.add(new AbstractMap.SimpleEntry<String, ITestCase>(SUBSCRIPTION_HOME,new SubscriptionTypeAppartmentTestCase()));
        return testCaseList;
    }
}
```
***

# Étape 6 : Exporter les données de test
Revenez maintenant aux données de test Excel et exportez les données de test et les variables d'environnement.
Enregistrez-les dans le répertoire des ressources.

![](../images/export-test-data-and-env.png)

![](../images/java/data-driven/test-suite-and-env.png)


# Étape 7 : Déboguer et exécuter les cas de test
Comme dans l'article précédent, vous devez configurer les propriétés du projet pour lancer la classe Application avec les paramètres appropriés.


![](../images/java/data-driven/run-data-driven.png)


Cette fois, nous fournirons 2 paramètres supplémentaires :
* `-data:` pour fournir les données de test
* `-env:` pour fournir les variables d'environnement

Nous sommes maintenant prêts.

Lancez votre projet ; nous pouvons voir le test s'exécuter jusqu'à l'affichage du rapport de test :

![](../images/java/data-driven/result-data-driven.png)

Si une erreur survient dans le script de test, vous pouvez définir un point d'arrêt dans le code et déboguer le script ligne par ligne.

# Étape 8 : Exécuter les tests directement depuis EXCEL
Il est également possible d'exécuter les tests directement depuis EXCEL. L'avantage est que vous pouvez exécuter un ou plusieurs tests par sélection.
Mais avant de lancer les tests via EXCEL, vous devez indiquer au complément WebEngine où se trouve votre solution d'automatisation.

Cela peut être configuré dans les paramètres :
`WebEngine` -> `Settings`

![](../images/java/data-driven/run-data-driven-from-excel.png)

* **Export Directory** : le dossier où les données de test et les variables d'environnement doivent être exportées.
* **WebRunner Directory** : le dossier où `webrunner.exe` ou `webrunner.jar` se trouve avec votre solution de test.
  En général, le dossier de sortie de votre projet de test dans `bin\\debug`
* **Test Assembly** : la bibliothèque compilée contenant votre script de test. Par défaut, son nom est `<project_name>.dll` pour un projet C# et `<project_name>.jar` pour Java.

Une fois les paramètres définis, nous pouvons exécuter directement un nombre quelconque de tests :
Par exemple : exécuter `TEST_02` :

# [Sélectionner un test](#tab/run-step-1)

Sélectionnez la cellule `SUBSCRIPTION_HOME`

![](../images/dd-step1-java.png)
# [Lancer le test](#tab/run-step-2)

Cliquez sur `Launch Test`
![Dd Step2](../images/dd-step2.png)

# [Sélectionner le navigateur](#tab/run-step-3)

Choisissez un navigateur de bureau, par exemple `Firefox`. Cliquez ensuite sur `Start`
![Dd Step3](../images/dd-step3.png)

# [Observer l'exécution du test](#tab/run-step-4)

Vous pouvez voir le framework exécuter Test_02 sur Firefox :
![](../images/dd-step4-java.png)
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
