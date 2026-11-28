# Écrire des cas de test - Approche Gherkin (C#/.NET)
Dans cet article, nous verrons comment écrire des cas de test avec l'approche Gherkin.
L'approche Gherkin est souvent utilisée pour tester des fonctionnalités dans le développement piloté par le comportement (Behavior-Driven Development, par exemple les critères d'acceptation d'une user story) et dans un environnement Agile. Les cas de test sont représentés par des scénarios de test écrits en langage Gherkin, et chaque phrase est implémentée par du code-behind. Vous pouvez réutiliser la même phrase dans tout le projet de test ; le code-behind peut donc également être réutilisé.

Avec cette méthode, les testeurs (ou les utilisateurs métier) et les ingénieurs d'automatisation peuvent travailler ensemble : les uns peuvent maintenir le référentiel de scénarios de test en Gherkin et les autres les implémentations d'automatisation. Lorsqu'un scénario n'est pas encore automatisé, il peut toujours servir à une exécution manuelle.

> [!NOTE]
> L'approche Gherkin est idéale pour les tests de fonctionnalités combinés au BDD (Behavior-Driven Development).
> 
> Mais elle peut ne pas convenir aux tests de bout en bout complexes. Pour ces cas, les scénarios Gherkin peuvent être trop longs et le code-behind de chaque phrase peut être difficile à maintenir.
> Pour les tests de bout en bout complexes, vous pouvez envisager l'approche de test pilotée par mots-clés/pilotée par les données.


## Prérequis pour l'approche Gherkin
Si vous utilisez Visual Studio comme environnement de développement, vous devez installer l'extension `SpecFlow` pour créer des projets de test.

![Install SpecFlow](../images/ga-install-SpecFlow.png)

### Étape 1 : Créer un projet SpecFlow
Pour initialiser un projet de test avec Gherkin, créez un projet SpecFlow :

![Create Project](../images/ga-create-project.png)

SpecFlow s'appuie sur le framework de tests unitaires ; l'expérience d'exécution sera donc très similaire. Une fois le projet SpecFlow créé, il initialise la structure suivante :

![Project Structure](../images/ga-project-structure.png)

* Dans le dossier `Features`, les scénarios de test écrits en langage Gherkin et enregistrés dans des fichiers `.features`.
* Dans `StepDefinitions`, l'implémentation de ces scénarios par le code.
Supprimons les fichiers des dossiers Features et StepDefinitions ; nous créerons nos scénarios plus tard.


### Étape 2 : Observer le SUT et identifier les éléments d'interface
Observons le système testé via les outils de développement fournis par le navigateur. Dans notre tutoriel, nous manipulerons 3 éléments ; afin de profiter des avantages du framework, nous placerons ces 3 éléments dans un `PageModel`.

![Step 3 UI Elements](../images/ls-step3-uielements.png)

C'est exactement la même étape que celle abordée dans l'approche de script linéaire. Veuillez consulter
[Observer le SUT et identifier les éléments d'interface](linear-script-cs.md#étape-3--observer-le-sut-et-identifier-les-éléments-dinterface) pour plus d'informations.

### Étape 3 : Écrire les scénarios de test (.feature)
Créez un fichier Feature SpecFlow nommé `DrinkMachine.feature` et placez-le dans le dossier `Features`

![Create Feature](../images/ga-create-feature.png)

Créons notre premier scénario Gherkin pour commander du thé.
[!code-gherkin[Main](../../Samples.Gherkin/Features/DrinkMachine.feature "DrinkMachine")]

Il n'y a aucune limite à la manière d'écrire un scénario avec les mots-clés given-when-then. Mais en général, on utilise `Given` pour spécifier les préconditions, `When` pour spécifier les actions et `Then` pour spécifier les résultats attendus. Suivre la même convention de nommage dans toutes les équipes permet de garantir une bonne compréhension des scénarios par toutes les parties prenantes.

### Étape 4 : Générer les étapes de test à partir des features
Une fois le feature écrit, générez (`Build`) le projet afin que le complément SpecFlow génère le code nécessaire.
Ensuite, dans le fichier feature, cliquez avec le bouton droit sur le scénario et sélectionnez `define steps`

![Generate Steps](../images/ga-generate-steps.png)

Cela générera automatiquement le code correspondant à chaque phrase :

![Generate step Dialog](../images/ga-generatestep-dialog.png)

Nous pouvons voir que les `Variables` du scénario sont automatiquement reconnues. (Si ce n'est pas le cas, vous devrez ajuster l'expression régulière au-dessus de la fonction et les arguments de la fonction.)
Générez à nouveau le projet de test ; vous pouvez voir que les variables du test sont surlignées. Cela signifie que nous pouvons réutiliser la même phrase et modifier les données de test dans d'autres scénarios sans avoir à réécrire le code-behind.

![Scenario Binded](../images/ga-scenario-binded.png)

Nous sommes maintenant prêts à écrire les scripts de test.

### Étape 5 : Implémentation
À partir d'ici, nous devons utiliser les fonctionnalités fournies par WebEngine pour implémenter les tests automatisés. Nous ouvrirons ici le code `DrinkMachineStepDefinitions` généré à l'étape 4.

Vérifiez que les packages NuGet WebEngine suivants sont installés dans le projet de test :
* `AxaFrance.WebEngine` : pour les structures de données de base
* `AxaFrance.WebEngine.Web` : pour les applications Web exécutées sur ordinateur de bureau et appareils mobiles
* `AxaFrance.WebEngine.MobileApp` : requis uniquement si vous testez des applications mobiles natives ou hybrides


Dans ce tutoriel, l'implémentation sera la suivante :
* Dans l'étape *Turn on drink machine*, nous initialisons Selenium WebDriver via <xref:AxaFrance.WebEngine.Web.BrowserFactory> et naviguons vers l'application.
* Dans l'étape *select language and order*, nous manipulons le SUT via le page model
* Dans l'étape *then*, nous utilisons `Assertion` pour vérifier le résultat attendu
* Enfin, une fonction *Cleanup* associée au tag `AfterSceario` ferme le navigateur et Selenium WebDriver

Extraits de code :
[!code-csharp[Main](../../Samples.Gherkin/StepDefinitions/DrinkMachineStepDefinitions.cs "DrinkMachineStepDefinition.cs")]

### Étape 6 : Exécuter le cas de test
Générez votre projet de test et allez dans *Test* -> *Test Explorer* : le scénario est listé dans Test Explorer et vous pouvez désormais déboguer et exécuter ce test automatisé.

![Run Test](../images/ga-run-test.png)
