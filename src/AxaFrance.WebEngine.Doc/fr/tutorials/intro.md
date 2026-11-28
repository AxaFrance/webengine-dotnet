# Tutoriels et exemples
Dans cette série de documentation, nous verrons comment développer des solutions d'automatisation de tests avec le framework WebEngine, et comment ce framework peut vous aider à construire ces solutions plus facilement et plus rapidement.

## Selenium WebDriver
Le framework AxaFrance WebEngine repose sur Selenium WebDriver. Dans ce document, nous partons du principe que vous connaissez déjà les concepts de base de Selenium suivants :

* Stratégies de localisation : utiliser le nom de classe, le sélecteur CSS, l'Id, le Name, le XPath ou d'autres localisateurs pour identifier un ou plusieurs éléments spécifiques dans le DOM.
* Recherche d'éléments Web : via les fonctions FindElement (by id, by name, by xpath, etc.)
* Interactions : comme cliquer sur un bouton, remplir une zone de texte, sélectionner une option dans un groupe de boutons radio...

> [!NOTE]
> Dans ces tutoriels, nous ne traiterons pas les concepts de base de Selenium et Selenium WebDriver. Pour ces sujets, veuillez consulter la [documentation de Selenium](https://www.selenium.dev/documentation/)
>
> Pour les concepts liés au mobile, veuillez consulter la [documentation d'Appium](https://appium.io/docs/en/about-appium/intro/)

## Concepts de base
Comprenez les concepts de base concernant :
* [Comment identifier les éléments d'interface d'une application Web](web-elements.md)
* [Comment identifier les éléments d'interface d'une application mobile](app-elements.md)
* [Comment organiser les éléments d'interface dans un page model](page-model.md)
* Comment initialiser le Web Driver pour les [tests Web](web-driver.md) et les [tests d'applications mobiles](appium-driver.md)
* [Gérer les mots de passe sensibles dans les données de test](secure-password.md)
* [Utiliser le serveur MCP pour l'automatisation de navigateur assistée par l'IA](../articles/github-copilot.md)

## Approches de test et projets d'exemple

Vous ne savez pas quelle approche choisir ? Voici un guide rapide :

| Approche | Idéal pour | Réutilisabilité | Données de test |
|---|---|---|---|
| **Script linéaire** | Scripts rapides, tests de style unitaire | Faible | Codées en dur |
| **Gherkin / BDD** | Tests d'acceptation de fonctionnalités dans les équipes BDD | Moyenne | Dans le scénario |
| **Piloté par mots-clés** | Tests de bout en bout complexes | Élevée | Facultatives |
| **Mots-clés + piloté par les données** | Grandes suites de régression, multi-environnements | La plus élevée | Excel / externes |

> [!TIP]
> Pour la plupart des projets de test professionnels de bout en bout, la combinaison **Piloté par mots-clés + piloté par les données** est recommandée. Elle offre la plus grande réutilisabilité et le coût de maintenance à long terme le plus faible.

* [Introduction à la méthode de test pilotée par mots-clés](keyworddriven.md)
* Solutions de contournement en utilisant différentes approches comme suit

|Approche de test | Exemple .NET | Exemple Java|
|---------------|-------------|------------|
| Approche de script linéaire | [Script linéaire .NET](linear-script-cs.md) | [Script linéaire JAVA](linear-script-java.md) |
| Approche structurée (Gherkin) | [Specflow](gherkin-cs.md) | [JUnit](gherkin-java.md) |
| Approche pilotée par mots-clés | [Piloté par mots-clés](keyword-driven-cs.md) | [Piloté par mots-clés](keyword-driven-java.md) |
| Approche pilotée par les données | [Piloté par les données](data-driven-cs.md) | [Piloté par les données](data-driven-java.md) |

## Pour aller plus loin

Une fois que vous disposez d'un projet d'automatisation de tests fonctionnel, explorez ces sujets pour rendre votre solution prête pour la production :

* [Configuration des tests (appsettings.json)](../articles/appsettings.md) — options de navigateur, connexion au grid, clé de chiffrement
* [Intégration avec les pipelines CI/CD](ci-cd.md) — exécutez vos tests automatiquement à chaque build
* [Bonnes pratiques intégrées](../articles/best-practices.md) — aperçu de toutes les pratiques implémentées par le framework pour vous
* [Intégration de GitHub Copilot](../articles/github-copilot.md) — laissez l'IA générer des PageModels et des Actions conformes aux conventions WebEngine


