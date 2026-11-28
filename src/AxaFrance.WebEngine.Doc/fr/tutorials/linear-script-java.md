# Approche de scripting linéaire (Java)
Dans cet article, nous vous montrerons comment écrire des cas de test en utilisant l'approche de scripting linéaire.
L'approche de scripting linéaire est l'approche la plus utilisée dans les tests unitaires et pour les scénarios de test simples.
Dans cette approche, les cas de test sont traduits directement en scripts de test. Cette méthode est rapide pour écrire des cas de test simples, mais ne garantit pas la réutilisation des fonctionnalités et de parties du script de test entre différents projets de test.

Ce tutoriel est basé sur JUnit 5. Si vous utilisez TestNG ou une autre bibliothèque, la solution sera similaire.

> [!NOTE]
> L'approche de scripting linéaire est facile et rapide à implémenter.
>
> L'approche de scripting linéaire ne garantit ni la modélisation ni la réutilisation. Évitez cette approche pour les tests de bout en bout, car elle peut devenir trop complexe à faire évoluer et à maintenir.

## Composants du framework requis
* `webengine-web` : pour les applications Web exécutées sur ordinateurs de bureau et appareils mobiles.

Les autres composants du framework WebEngine ne sont pas utilisés.

## Étapes pour construire une solution d'automatisation des tests avec le scripting linéaire

### Étape 1 : Prérequis pour l'approche linéaire

JDK 8, maven et lombok

### Étape 2 : Créer un projet de test

Créez un projet maven simple.

Ouvrez pom.xml et collez le code ci-dessous

```xml
<?xml version="1.0" encoding="UTF-8"?>
<project xmlns="http://maven.apache.org/POM/4.0.0" xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance" xsi:schemaLocation="http://maven.apache.org/POM/4.0.0 http://maven.apache.org/xsd/maven-4.0.0.xsd">

    <modelVersion>4.0.0</modelVersion>

    <groupId>fr.axa.automation</groupId>
    <artifactId>sample-test-linear</artifactId>
    <version>1.0.0-SNAPSHOT</version>
    <packaging>jar</packaging>
    <name>sample-test-linear</name>

    <properties>
        <project.build.sourceEncoding>UTF-8</project.build.sourceEncoding>
    </properties>

    <dependencies>
        <dependency>
            <groupId>fr.axa.automation.webengine</groupId>
            <artifactId>webengine-web</artifactId>
            <version>2.2.0</version>
        </dependency>
    </dependencies>

    <build>
        <plugins>
            <plugin>
                <groupId>org.apache.maven.plugins</groupId>
                <artifactId>maven-compiler-plugin</artifactId>
                <version>3.10.1</version>
                <configuration>
                    <source>8</source>
                    <target>8</target>
                </configuration>
            </plugin>

            <plugin>
                <groupId>org.apache.maven.plugins</groupId>
                <artifactId>maven-surefire-plugin</artifactId>
                <version>3.0.0-M7</version>
                <configuration>
                    <useSystemClassLoader>false</useSystemClassLoader>
                </configuration>
            </plugin>

            <plugin>
                <groupId>org.jacoco</groupId>
                <artifactId>jacoco-maven-plugin</artifactId>
                <version>0.8.6</version>
            </plugin>

        </plugins>
        <pluginManagement>
            <plugins />
        </pluginManagement>
    </build>
</project>
```
Vous pouvez maintenant construire votre projet avec la commande « mvn clean install -U ».

Notre système testé est l'application : http://webengine-test.azurewebsites.net/Step1.html

### Étape 3 : Écrire les fonctions Setup et Teardown
Dans cette étape, nous écrirons les fonctions `Setup` et `Teardown` pour initialiser l'environnement de test avant chaque cas de test et nettoyer les résultats après chaque cas de test.

* Setup : Initialise l'objet WebDriver.
* Teardown : Ferme le driver et le navigateur.

Pour cela, insérez le code suivant dans `SampleTest.java`
```java
public class SampleTest {

    private Optional<WebDriver> optionalWebdriver;

    @BeforeEach // setup()
    public void setup() throws Exception {
        optionalWebdriver =  BrowserFactory.getWebDriver("Windows", "Chrome", Arrays.asList("--remote-allow-origins=*"));
    }

    @AfterEach
    void tearDown() {
        WebDriver driver = optionalWebdriver.get();
        driver.quit();
    }
    
}

```

### Étape 4 : Observer le SUT et identifier les éléments d'interface

Observez le système testé à l'aide des outils de développement fournis par le navigateur. Dans ce tutoriel, nous allons manipuler 3 éléments. Pour tirer parti des avantages du framework, nous placerons ces 3 éléments dans un `PageModel`.

![Étape 3 : Éléments d'interface](../images/ls-step3-uielements.png)

Lors de l'identification d'un élément d'interface, nous pouvons combiner plusieurs localisateurs afin de garantir qu'ils ne sélectionnent que l'élément souhaité :

* La liste déroulante « Choose Language » peut être identifiée par `TagName = "select"` et `id="language"`.
* Le groupe de boutons radio « Choose to buy » peut être identifié par `name="fav_language"`, qui correspond aux 3 boutons radio du même groupe.
* Le bouton « Next » peut être identifié par `TagName="button"` et `onclick attribute="testSleep()"`

Le PageModel de cette page Web peut être codé comme dans l'extrait suivant :
[!code-csharp[Main](../../Samples.LinearScripting/MyPageModel.cs "Page Model")]


### Étape 5 : Écrire le script de test.
Nous sommes maintenant prêts à écrire le script de test automatisé pour cette page Web :
* Initialiser l'objet PageModel
* Utiliser le PageModel pour interagir avec les éléments d'interface

Au lieu d'utiliser les commandes Selenium natives, il est recommandé d'utiliser les actions implémentées dans `WebElementDescription`. Le script sera plus facile à lire, à comprendre et à maintenir, car la plupart des actions sont protégées contre les modifications de la page Web, telles qu'un rechargement de page ou un JavaScript asynchrone. Sans ce motif, le script peut rencontrer `NoSuchElementException` et `StaleElementReferenceException`.

Avec le PageModel, vous pouvez remplir la fonction TestMethod1 avec l'extrait de code suivant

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


```java
public class SampleTest {

    private Optional<WebDriver> optionalWebdriver;

    @BeforeEach
    public void setup() throws Exception {
        optionalWebdriver =  BrowserFactory.getWebDriver("Windows", "Chrome", Arrays.asList("--remote-allow-origins=*"));
    }

    @AfterEach
    void tearDown() {
        WebDriver driver = optionalWebdriver.get();
        driver.quit();
    }

    @Test
    public void linearApproachWithPageModel() throws Exception {
        String baseUrl = "https://axafrance.github.io/webengine-dotnet/demo/Step1.html";
        if(optionalWebdriver.isPresent()){
            WebDriver driver = optionalWebdriver.get();
            driver.get(baseUrl);
            Page page = new Page(driver);
            page.getLanguage().selectByText("Français");
            page.getCoffeeRadio().click();
            page.getNextStep().click();
            Assertions.assertTrue(page.getPageStep2().exists());
        }
    }
}

```

### Étape 6 : Exécuter les tests
Pour exécuter le cas de test, cliquez sur le bouton de lecture :
![](../images/java/linear/run-linear-test.png)

Ci-dessous, le résultat
![Exécuter le test](../images/java/linear/linear-result.png)


### Étape 7 : Améliorer les cas de test
Vous pouvez maintenant poursuivre l'automatisation de ce scénario jusqu'à son terme en :
* Ajoutant de nouveaux éléments d'interface dans le `PageModel`
* Manipulant ces éléments d'interface
* Récupérant les informations de ces éléments d'interface afin de les comparer aux valeurs attendues

> [!NOTE]
> Le code source de cet exercice se trouve dans notre dépôt GitHub.
> Nom du projet : sample-test-linear
> https://github.com/AxaFrance/webengine-java/sample-test-linear

