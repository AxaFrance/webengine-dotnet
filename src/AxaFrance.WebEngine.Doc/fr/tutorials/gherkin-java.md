# Écrire des cas de test - Approche Gherkin (Java / Spring boot)
Dans cet article, nous verrons comment écrire des cas de test avec l'approche Gherkin.
L'approche Gherkin est souvent utilisée pour tester des fonctionnalités dans le développement piloté par le comportement (Behavior-Driven Development, par exemple les critères d'acceptation d'une user story) et dans un environnement Agile. Les cas de test sont représentés par des scénarios de test écrits en langage Gherkin, et chaque phrase est implémentée par du code-behind. Vous pouvez réutiliser la même phrase dans tout le projet de test ; le code-behind peut donc également être réutilisé.

Avec cette méthode, les testeurs (ou les utilisateurs métier) et les ingénieurs d'automatisation peuvent travailler ensemble : les uns peuvent maintenir le référentiel de scénarios de test en Gherkin et les autres les implémentations d'automatisation. Lorsqu'un scénario n'est pas encore automatisé, il peut toujours servir à une exécution manuelle.

> [!NOTE]
> L'approche Gherkin est idéale pour les tests de fonctionnalités combinés au BDD (Behavior-Driven Development).
>
> Mais elle peut ne pas convenir aux tests de bout en bout complexes. Pour ces cas, les scénarios Gherkin peuvent être trop longs et le code-behind de chaque phrase peut être difficile à maintenir.
> Pour les tests de bout en bout complexes, vous pouvez envisager l'approche de test pilotée par mots-clés/pilotée par les données.


### Étape 1 : Prérequis pour l'approche Gherkin

JDK 8, maven et lombok

### Étape 2 : Créer un simple projet maven
Ouvrez pom.xml et collez le code ci-dessous

```xml
<?xml version="1.0" encoding="UTF-8"?>
<project xmlns="http://maven.apache.org/POM/4.0.0" xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance" xsi:schemaLocation="http://maven.apache.org/POM/4.0.0 http://maven.apache.org/xsd/maven-4.0.0.xsd">

  <modelVersion>4.0.0</modelVersion>

  <groupId>fr.axa.automation.webengine</groupId>
  <artifactId>sample-gherkin-webengine-java</artifactId>
  <version>1.0.0-SNAPSHOT</version>
  <packaging>jar</packaging>
  <name>sample-gherkin-webengine-java</name>

  <properties>
    <maven-compiler-plugin.version>3.10.1</maven-compiler-plugin.version>
    <maven-surefire-plugin.version>3.0.0-M7</maven-surefire-plugin.version>
    <webengine-boot-gherkin.version>2.2.0</webengine-boot-gherkin.version>
  </properties>

  <dependencies>

    <dependency>
      <groupId>fr.axa.automation.webengine</groupId>
      <artifactId>webengine-boot-gherkin</artifactId>
      <version>${webengine-boot-gherkin.version}</version>
    </dependency>

  </dependencies>

  <build>
    <plugins>
      <plugin>
        <groupId>org.apache.maven.plugins</groupId>
        <artifactId>maven-compiler-plugin</artifactId>
        <version>${maven-compiler-plugin.version}</version>
      </plugin>

      <plugin>
        <groupId>org.apache.maven.plugins</groupId>
        <artifactId>maven-surefire-plugin</artifactId>
        <version>${maven-surefire-plugin.version}</version>
      </plugin>

    </plugins>
  </build>
</project>
```

Pour information, nous utilisons junit 5 avec le framework

### Étape 3 : Structure du projet
![](../images/java/gherkin/gherkin-project-structure.png)

* Dans le dossier `Features`, les scénarios de test écrits en langage Gherkin et enregistrés dans des fichiers `.features`.
* Dans `step`, l'implémentation de ces scénarios par le code.
* Dans `model`, le page model.
* CucumberRunnerTest : Runner pour exécuter les tests
  


### Étape 4 : Observer le SUT et identifier les éléments d'interface
Observons le système testé via les outils de développement fournis par le navigateur. Dans notre tutoriel, nous manipulerons 3 éléments ; afin de profiter des avantages du framework, nous placerons ces 3 éléments dans un `PageModel`.

![Step 3 UI Elements](../images/ls-step3-uielements.png)

C'est exactement la même étape que celle abordée dans l'approche de script linéaire. Veuillez consulter
[Observer le SUT et identifier les éléments d'interface](linear-script-cs.md#étape-3--observer-le-sut-et-identifier-les-éléments-dinterface) pour plus d'informations.

### Étape 5 : Écrire les scénarios de test (.feature)
Créez un fichier Feature nommé `sample-flow.feature`, placez-le dans le dossier `features`
Collez le code ci-dessous :

```feature
Feature: Sample training

  Scenario: first-scenario
    Given I visit the test page
    When I choose the language with text "Français"
    And I want to buy a coffee
    And I click on the first next button
    Then I go to the next page
```

Il n'y a aucune limite à la manière d'écrire un scénario avec les mots-clés given-when-then. Mais en général, on utilise `Given` pour spécifier les préconditions, `When` pour spécifier les actions et `Then` pour spécifier les résultats attendus.
Suivre la même convention de nommage dans toutes les équipes permet de garantir une bonne compréhension des scénarios par toutes les parties prenantes.

### Étape 6 : Générer les étapes de test à partir des features
Une fois le feature écrit, placez le curseur sur une étape de votre fichier .feature et appuyez sur Alt + Enter.

![](../images/java/gherkin/generate-java-class-from-feature.png)

Nommez la classe Java : SampleFlowStep.java
![](../images/java/gherkin/java-class-feature-name.png)

Cela générera automatiquement le code correspondant à chaque phrase :

```java
package fr.axa.automation.feature.step;

import io.cucumber.java.en.And;
import io.cucumber.java.en.Given;
import io.cucumber.java.en.Then;
import io.cucumber.java.en.When;

public class SampleFlowStep {
@Given("I visit the test page")
public void iVisitTheTestPage() {
}

    @When("I choose the language with text {string}")
    public void iChooseTheLanguageWithText(String arg0) {
    }

    @And("I want to buy a coffee")
    public void iWantToBuyACoffee() {
    }

    @And("I click on the first next button")
    public void iClickOnTheFirstNextButton() {
    }

    @Then("I go to the next page")
    public void iGoToTheNextPage() {
    }
}
```


### Étape 5 : Compléter le code pour utiliser le page model et la browser factory

Créez le page model :

```java
package fr.axa.automation.feature.model;

import fr.axa.automation.webengine.core.AbstractPageModel;
import fr.axa.automation.webengine.core.WebElementDescription;
import lombok.AccessLevel;
import lombok.Getter;
import lombok.experimental.FieldDefaults;
import org.openqa.selenium.WebDriver;


@FieldDefaults(level = AccessLevel.PUBLIC)
public class FirstPageModel extends AbstractPageModel {

    @Getter
    WebElementDescription language = WebElementDescription.builder().tagName("select").id("language").build();

    @Getter
    WebElementDescription coffeeRadio = WebElementDescription.builder().tagName("input").id("coffee").build();

    @Getter
    WebElementDescription teaRadio = WebElementDescription.builder().tagName("input").id("tea").build();

    @Getter
    WebElementDescription waterRadio = WebElementDescription.builder().tagName("input").id("water").build();

    @Getter
    WebElementDescription nextStep = WebElementDescription.builder().tagName("button").xPath(".//button[contains(text(),\"Next (3-second-delay)\")]").build();

    public FirstPageModel(WebDriver webDriver) throws Exception {
        populateDriver(webDriver);
    }
}
```

Complétez la classe SampleFlowStep

```java
package fr.axa.automation.feature.step;

import fr.axa.automation.feature.model.FirstPageModel;
import fr.axa.automation.webengine.helper.WebdriverHelper;
import fr.axa.automation.webengine.step.AbstractStep;
import io.cucumber.java.en.And;
import io.cucumber.java.en.Given;
import io.cucumber.java.en.Then;
import lombok.AccessLevel;
import lombok.Getter;
import lombok.experimental.FieldDefaults;
import org.openqa.selenium.WebDriver;

@Getter
@FieldDefaults(level = AccessLevel.PROTECTED)
public class SampleFlowStep extends AbstractStep {

    WebDriver driver;
    FirstPageModel firstPageModel;

    public SampleFlowStep() throws Exception {
        driver = WebdriverHelper.initializeDriver();
        firstPageModel = new FirstPageModel(driver);
    }

    @Given("^I visit the test page$")
    public void visitTheTestPage() throws InterruptedException {
        addInformation("Open WebEngine test page");
        driver.get("http://webengine-test.azurewebsites.net/Step1.html");
    }

    @And("^I choose the language with text \"([^\"]*)\"$")
    public void chooseTheLanguage(String language) throws Exception {
        addInformation("Choose the language");
        getFirstPageModel().getLanguage().selectByText(language);
    }

    @And("^I want to buy a coffee$")
    public void seePopUpAndEnterText() throws Exception {
        getFirstPageModel().getCoffeeRadio().click();
    }

    @And("^I click on the first next button$")
    public void clickFirstButtonOKInThePopup() throws Exception {
        getFirstPageModel().getNextStep().click();
    }

    @Then("^I go to the next page$")
    public void goToTheNextPage() {
        addInformation("Success");
        getDriver().close();
    }
}
```

### Étape 7 : Créer la classe runner
``` java
package fr.axa.automation.feature;

import org.junit.platform.suite.api.ConfigurationParameter;
import org.junit.platform.suite.api.ConfigurationParameters;
import org.junit.platform.suite.api.IncludeEngines;
import org.junit.platform.suite.api.SelectClasspathResource;
import org.junit.platform.suite.api.Suite;

import static io.cucumber.junit.platform.engine.Constants.GLUE_PROPERTY_NAME;
import static io.cucumber.junit.platform.engine.Constants.PLUGIN_PROPERTY_NAME;

@Suite
@IncludeEngines("cucumber")
@SelectClasspathResource("features")
@ConfigurationParameters({
                            @ConfigurationParameter(key = GLUE_PROPERTY_NAME, value = "fr.axa.automation.feature.step"),
                            @ConfigurationParameter(key = PLUGIN_PROPERTY_NAME, value = "pretty, html:target/report-gherkin/report.html, fr.axa.automation.webengine.listener.WebengineReportListener, json:target/cucumber-report/cucumber.json")
                        })
public class CucumberRunnerTest {

}
```

### Étape 6 : Exécuter le cas de test
Exécuter :
![](../images/java/gherkin/run-test-cases.png)

Résultat :
![](../images/java/gherkin/result-test-case.png)

> [!NOTE]
> Le code source de cet exercice se trouve dans notre dépôt GitHub.
> Nom du projet : sample-gerkhin-webengine
> https://github.com/AxaFrance/webengine-java/sample-gerkhin-webengine
