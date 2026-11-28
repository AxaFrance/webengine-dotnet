# Approche de test pilotée par mots-clés (Java/Spring boot)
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

## Étape 2 : Prérequis pour l'approche pilotée par mots-clés

JDK 8, maven et lombok


## Étape 3 : Créer un simple projet maven

Ouvrez pom.xml et collez le code ci-dessous

```xml
<?xml version="1.0" encoding="UTF-8"?>
<project xmlns="http://maven.apache.org/POM/4.0.0" xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance" xsi:schemaLocation="http://maven.apache.org/POM/4.0.0 http://maven.apache.org/xsd/maven-4.0.0.xsd">

<modelVersion>4.0.0</modelVersion>

<groupId>fr.axa.automation</groupId>
<artifactId>sample-keyword-driven-webengine-java</artifactId>
<version>1.0.0-SNAPSHOT</version>
<packaging>jar</packaging>
<name>sample-keyword-driven-webengine-java</name>

  <properties>
    <project.build.sourceEncoding>UTF-8</project.build.sourceEncoding>
    <start-class>fr.axa.automation.Application</start-class>

    <spring-boot-starter.version>2.2.0.RELEASE</spring-boot-starter.version>

    <spring-boot-maven-plugin.version>2.5.4</spring-boot-maven-plugin.version>
    <maven-compiler-plugin.version>3.10.1</maven-compiler-plugin.version>
    <maven-surefire-plugin.version>3.0.0-M7</maven-surefire-plugin.version>
    <webengine-boot-keyword-driven.version>2.2.0</webengine-boot-keyword-driven.version>
  </properties>

  <dependencies>

    <dependency>
      <groupId>fr.axa.automation.webengine</groupId>
      <artifactId>webengine-boot-keyword-driven</artifactId>
      <version>${webengine-boot-keyword-driven.version}</version>
    </dependency>

  </dependencies>

  <dependencyManagement>
    <dependencies>
      <dependency>
        <!-- Import dependency management from Spring Boot -->
        <groupId>org.springframework.boot</groupId>
        <artifactId>spring-boot-starter-parent</artifactId>
        <version>${spring-boot-starter.version}</version>
        <type>pom</type>
        <scope>import</scope>
      </dependency>
    </dependencies>
  </dependencyManagement>

  <build>
    <plugins>

      <plugin>
        <groupId>org.apache.maven.plugins</groupId>
        <artifactId>maven-compiler-plugin</artifactId>
        <version>${maven-compiler-plugin.version}</version>
      </plugin>

      <plugin>
        <groupId>org.springframework.boot</groupId>
        <artifactId>spring-boot-maven-plugin</artifactId>
        <version>${spring-boot-maven-plugin.version}</version>
        <configuration>
          <mainClass>${start-class}</mainClass>
          <classifier>exec</classifier>
          <excludeDevtools>true</excludeDevtools>
        </configuration>
        <executions>
          <execution>
            <goals>
              <goal>repackage</goal>
            </goals>
          </execution>
        </executions>
      </plugin>

      <plugin>
        <groupId>org.apache.maven.plugins</groupId>
        <artifactId>maven-surefire-plugin</artifactId>
        <version>${maven-surefire-plugin.version}</version>
        <configuration>
          <useSystemClassLoader>false</useSystemClassLoader>
        </configuration>
      </plugin>

      <plugin>
        <groupId>org.apache.maven.plugins</groupId>
        <artifactId>maven-dependency-plugin</artifactId>
        <executions>
          <execution>
            <id>unpack</id>
            <phase>generate-resources</phase>
            <goals>
              <goal>unpack</goal>
            </goals>
            <configuration>
              <artifactItems>
                <artifactItem>
                  <groupId>fr.axa.automation.webengine</groupId>
                  <artifactId>webengine-report</artifactId>
                  <version>3.0.0-SNAPSHOT</version>
                  <type>jar</type>
                  <includes>html-report/**</includes>
                  <outputDirectory>${basedir}/src/main/resources/</outputDirectory>
                </artifactItem>
              </artifactItems>
            </configuration>
          </execution>
        </executions>
      </plugin>

    </plugins>
    <pluginManagement>
      <plugins />
    </pluginManagement>
  </build>
</project>
```

> [!NOTE]
> Exécutez la commande « mvn clean install -U »

## Étape 3 : Initialiser la structure du projet
Un projet de test WebEngine typique présente la structure suivante :
<table>
<tr>
<td width="40%" style="text-align:center">

![](../images/java/keyword-driven/keyword-driven-project-structure.png)


</td>
<td>

#### model
Ce dossier contient tous les page models.
Il est recommandé de créer un page model par page Web (ou écran).
Si une page Web contient trop d'éléments d'interface à manipuler pendant le test, vous pouvez également les répartir dans différents page models.

#### action
Ce dossier contient tous les mots-clés d'action.

#### teststep
Étape de test associée à une action.

#### testcase
Définit les cas de test en réutilisant les mots-clés d'action.
Un cas de test peut être réutilisé plusieurs fois avec des données de test différentes (combinaison avec l'approche pilotée par les données)

#### Testsuite
Le point d'entrée du projet de test. Il liste les cas de test à exécuter.

</td>
</tr>
</table>

## Étape 4 : Définir les page models
Comme pour les autres méthodes, il est recommandé d'utiliser un page model pour séparer l'identification des objets du script de test.

Veuillez consulter [Organiser les éléments d'interface avec un Page Model](page-model.md)
* Pour une application Web, utilisez [WebElementDescription](web-elements.md)

[//]: # (* For Native mobile app, use [AppElementDescription]&#40;app-elements.md&#41;)

Dans cet exemple, nous définirons un model par page.
* Veuillez consulter la section [Implémentation du mot-clé Login](#implémentation-du-mot-clé-login)


# [Page model de connexion](#tab/login-page-model)
```java
package fr.axa.automation.model;

import fr.axa.automation.webengine.core.AbstractPageModel;
import fr.axa.automation.webengine.core.WebElementDescription;
import lombok.AccessLevel;
import lombok.Getter;
import lombok.experimental.FieldDefaults;
import org.openqa.selenium.WebDriver;


@FieldDefaults(level = AccessLevel.PUBLIC)
public class LoginModel extends AbstractPageModel {

    @Getter
    WebElementDescription login = WebElementDescription.builder().tagName("input").name("login").build();

    @Getter
    WebElementDescription password = WebElementDescription.builder().tagName("input").name("password").build();

    @Getter
    WebElementDescription button = WebElementDescription.builder().tagName("button").innerText("Login").build();

    public LoginModel(WebDriver webDriver) throws Exception {
        populateDriver(webDriver);
    }
}
```

# [Page model de recherche de prospect](#tab/search-prospect-page-model)
```java
package fr.axa.automation.model;

import fr.axa.automation.webengine.core.AbstractPageModel;
import fr.axa.automation.webengine.core.WebElementDescription;
import lombok.AccessLevel;
import lombok.Getter;
import lombok.experimental.FieldDefaults;
import org.openqa.selenium.WebDriver;


@FieldDefaults(level = AccessLevel.PUBLIC)
public class ProspectModel extends AbstractPageModel {

    @Getter
    WebElementDescription customerId = WebElementDescription.builder().tagName("input").id("prospectId").build();

    @Getter
    WebElementDescription customerName = WebElementDescription.builder().tagName("input").name("prospectName").build();

    @Getter
    WebElementDescription searchName = WebElementDescription.builder().xPath("/html/body/div/div[2]/button").build();

    public ProspectModel(WebDriver webDriver) throws Exception {
        populateDriver(webDriver);
    }
}
```
***

## Étape 5 : Développer les scripts de test
Nous entrons maintenant dans la partie la plus intéressante : développer les scripts de test.
Cela consiste à implémenter chaque mot-clé d'action par un script de test. Dans cet article, nous présenterons l'implémentation de 2 mots-clés :
`Login` et `searching module`

`Login` est un mot-clé normal qui effectue les actions suivantes :
* Se connecter à l'application.
* Remplir le nom d'utilisateur dans la zone de texte
* Remplir le mot de passe dans la zone de texte
* Cliquer sur le bouton "Login"
* Vérifier que la connexion a réussi

Cette action nécessite 3 paramètres : l'`URL` de l'application, `Username` et `Password`

`searching module` est une page de recherche de client :
Saisissez le nom ou l'identifiant du client
Cliquez sur le bouton "search"

> [!NOTE]
> Dans ce tutoriel, nous utiliserons des données de test codées en dur à des fins de démonstration.
>
> Les données de test externalisées et la suite de tests dynamique seront abordées dans [l'approche de test pilotée par les données](data-driven-cs.md)

### Implémentation du mot-clé `Login`

# [Page de connexion](#tab/login-page)

![Login Web page](../images/kd-login-web.png)

# [Action de connexion](#tab/login-action)
```java
package fr.axa.automation.action;

import fr.axa.automation.model.LoginModel;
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
        loginModel.getLogin().sendKeys("test");
        loginModel.getPassword().sendKeys("test");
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

# [Étape de connexion](#tab/login-step)

```java
package fr.axa.automation.teststep;

import fr.axa.automation.action.LoginAction;
import fr.axa.automation.webengine.core.IAction;
import fr.axa.automation.webengine.core.ITestStep;

public class LoginStep implements ITestStep {
  @Override
  public Class<? extends IAction> getAction() {
      return LoginAction.class;   
  }
}
```
***

### Implémentation du mot-clé `searching module`

# [Page du module de recherche](#tab/searching-module-page)

![](../images/search-prospect.png)

# [Action du module de recherche](#tab/searching-module-action)

```java
package fr.axa.automation.action;

import fr.axa.automation.model.ProspectModel;
import fr.axa.automation.webengine.core.AbstractActionWebBase;
import lombok.AccessLevel;
import lombok.experimental.FieldDefaults;

@FieldDefaults(level = AccessLevel.PRIVATE)
public class ProspectAction extends AbstractActionWebBase {
  ProspectModel prospectModel;

  public ProspectAction() {
  }

  @Override
  public void doAction() throws Exception {
    prospectModel = new ProspectModel(getWebDriver());
    prospectModel.getCustomerName().sendKeys("Nicolas");
    prospectModel.getSearchName().click();
    screenShot();
    addInformation("Prospect step succeed");
  }

  @Override
  public boolean doCheckpoint() throws Exception {
    return true;
  }
}
```

# [Étape du module de recherche](#tab/searching-module-step)

```java
package fr.axa.automation.teststep;


import fr.axa.automation.action.ProspectAction;
import fr.axa.automation.webengine.core.IAction;
import fr.axa.automation.webengine.core.ITestStep;

public class ProspectStep implements ITestStep {
    @Override
    public Class<? extends IAction> getAction() {        
        return ProspectAction.class;
    }
}
```
***

## Étape 6 : Définir les cas de test
Le cas de test hérite de "fr.axa.automation.webengine.core.ITestCase" pour disposer des comportements courants des tests Web, tels que : la vérification du WebDriver, l'ouverture du navigateur avant le test et sa fermeture après le test.
Il définit également quels mots-clés seront exécutés les uns après les autres. Selon la modélisation, le cas de test ressemblera à l'extrait de code suivant :

```java
package fr.axa.automation.testcase;

import fr.axa.automation.teststep.LoginStep;
import fr.axa.automation.teststep.ProspectStep;
import fr.axa.automation.webengine.core.ITestCase;
import fr.axa.automation.webengine.core.ITestStep;

import java.util.Arrays;
import java.util.List;

public class FindProspectTestCase implements ITestCase {

    @Override
    public List<? extends ITestStep> getTestStepList() {
        return Arrays.asList(   new LoginStep(),
                                new ProspectStep());
    }
}
```

## Étape 7 : Définir la suite de tests
Une suite de tests définit une liste de cas de test à exécuter.
Un cas de test peut être utilisé plusieurs fois avec des données de test différentes.
Un seul `TestSuite` est autorisé par projet.

Dans cet exemple, nous n'utilisons pas de données de test externalisées ; toutes les données de test sont codées en dur dans le mot-clé d'action.
Dans ce cas, nous fournirons une liste codée en dur de cas de test avec le nom :

```java
package fr.axa.automation.testsuite;

import fr.axa.automation.testcase.FindProspectTestCase;
import fr.axa.automation.webengine.core.AbstractTestSuite;
import fr.axa.automation.webengine.core.ITestCase;

import java.util.AbstractMap;
import java.util.ArrayList;
import java.util.List;

public class TestSuite extends AbstractTestSuite {

    public static final String FIND_PROSPECT_TEST_CASE = "FIND_PROSPECT"; //Test case defined in data.xml

    @Override
    public List<AbstractMap.SimpleEntry<String, ? extends ITestCase>> getTestCaseList() {
        List<AbstractMap.SimpleEntry<String, ? extends ITestCase>> testCaseList = new ArrayList();
        testCaseList.add(new AbstractMap.SimpleEntry<String, ITestCase>(FIND_PROSPECT_TEST_CASE,new FindProspectTestCase()));
        return testCaseList;
    }
}
```

> [!NOTE]
> L'utilisation de données de test codées en dur et d'une liste de cas de test codée en dur est uniquement destinée à la démonstration.
> Dans un projet réel, il est fortement recommandé d'utiliser des variables dans chaque mot-clé et d'exécuter les tests de manière dynamique pilotée par des données externes.
> Veuillez consulter [l'approche de test pilotée par les données](data-driven-cs.md) une fois ce tutoriel terminé.

## Étape 8 : Définir le démarrage de l'application
C'est la classe principale permettant d'exécuter votre solution.
Vous n'avez qu'à copier et coller le code ci-dessous.

```java
package fr.axa.automation;

import fr.axa.automation.webengine.boot.BootProject;
import fr.axa.automation.webengine.logger.LoggerService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.boot.CommandLineRunner;
import org.springframework.boot.WebApplicationType;
import org.springframework.boot.autoconfigure.SpringBootApplication;
import org.springframework.boot.builder.SpringApplicationBuilder;

@SpringBootApplication
public class Application implements CommandLineRunner {

    final LoggerService loggerService;

    final BootProject bootProject;

    @Autowired
    public Application(LoggerService loggerService, BootProject bootProject) {
        this.loggerService = loggerService;
        this.bootProject = bootProject;
    }

    public static void main(String[] args) {
        new SpringApplicationBuilder(Application.class).web(WebApplicationType.NONE).run(args);
    }

    @Override
    public void run(String... args) throws Exception {
        loggerService.info("Temporary directory application: "+System.getProperty("java.io.tmpdir"));
        bootProject.runFromProject(args);
    }
}
```


## Étape 9 : Exécuter la solution
Exécutez la classe Application

Vous pouvez ensuite définir des points d'arrêt dans le code pour déboguer pas à pas.


> [!NOTE]
> Lorsque les données de test sont externalisées, vous pouvez exécuter les cas de test dynamiquement depuis Excel via le complément WebEngine pour Excel.
> Pour plus d'informations sur l'ancien complément Excel, veuillez consulter [Utilisation du complément WebEngine pour Excel](../articles/excel-addin.md)

## Étape 10 : Visualiser les rapports
Après l'exécution, le journal est généré dans le dossier indiqué. Vous pouvez l'ouvrir avec Edge pour voir les détails et même les captures d'écran :

![](../images/java/keyword-driven/result-keyword-driven-test.png)

Lors de l'exécution, vous pouvez ajouter `-showReport` pour ouvrir le rapport HTML après l'exécution des tests.


## Résumé
Comme vous pouvez le voir, cette méthode prend plus de temps pour automatiser le premier cas de test. Mais à long terme, vous disposez d'un projet de test bien structuré et modélisé, plus facile à améliorer et à maintenir. Nous recommandons cette approche pour les scénarios de bout en bout complexes.

MAIS ce n'est pas terminé. Dans ce tutoriel, tout est codé en dur :
* L'URL est codée en dur ; vous souhaiterez peut-être tester dans plusieurs environnements de test
* Les données de test sont codées en dur ; vous souhaiterez peut-être exécuter le cas de test avec d'autres combinaisons de données de test
* La suite de tests est codée en dur ; vous souhaiterez peut-être exécuter un, plusieurs ou tous les cas de test selon les besoins.
* La logique est codée en dur ; vous souhaiterez peut-être modifier une partie de la logique du script selon les données de test.
  Dans l'article suivant [Approche pilotée par les données](data-driven-cs.md), nous convertirons toutes ces parties codées en dur en éléments dynamiques.

> [!NOTE]
> Le projet d'exemple de cet article se trouve dans sample-keyword-driven
