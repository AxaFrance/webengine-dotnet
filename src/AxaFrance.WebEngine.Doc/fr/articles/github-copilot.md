# Utiliser GitHub Copilot avec le framework WebEngine

Cette documentation explique comment tirer parti de GitHub Copilot pour la complétion de code et l'assistance à la rédaction de scripts d'automatisation de tests avec le framework WebEngine. Elle garantit également que tous les scripts générés sont conformes aux bonnes pratiques de l'automatisation des tests. Nous détaillons ci-dessous la configuration, la structure et les directives permettant d'optimiser la compréhension contextuelle de Copilot pour l'automatisation des tests.

## Ajouter les instructions GitHub à votre dépôt
Dans votre projet d'automatisation de tests, créez un nouveau dossier nommé `.github` à la racine de votre dépôt.
Dans ce dossier, copiez `copilot-instructions.md` depuis le dépôt WebEngine vers votre projet.
Après avoir redémarré Visual Studio ou Visual Studio Code, Copilot utilisera les instructions de ce fichier pour vous aider à rédiger vos scripts d'automatisation de tests.

## Quels sont les changements apportés par ce fichier d'instructions ?
Le fichier instructions.md a été ajouté au projet pour fournir à Copilot un contexte détaillé sur WebEngine. Cela garantit que les suggestions de code sont adaptées au framework et conformes aux bonnes pratiques.

### Points clés du fichier instructions.md
- Contexte : décrit l'utilisation de WebEngine avec Selenium WebDriver pour l'automatisation des tests.
- Approches de test : met l'accent sur les tests Keyword-Driven et BDD, avec une préférence pour la première.
- Bonnes pratiques :
	- Utiliser le motif de conception Page Object Model (POM).
	- Éviter les localisateurs codés en dur ; utiliser ElementDescription ou AppElementDescription.
	- Externaliser les données de test et y accéder via le paramétrage.
	- Tirer parti des fonctions natives de WebEngine autant que possible.
	- Organiser les fichiers du projet dans des dossiers prédéfinis pour une meilleure maintenabilité.

### Exemple de requête
Vous pouvez demander à Copilot de générer des scripts d'automatisation de tests en fournissant une brève description des actions ; vous pouvez même copier-coller le code HTML dans la fenêtre de conversation.
Copilot suivra les directives spécifiées dans le fichier d'instructions pour générer du code conforme aux bonnes pratiques :
- Générer des Page Object Models pour les pages Web et définir les éléments avec ElementDescription.
- Générer des SharedActions pour les actions réutilisables dans les cas de test.
- etc.

Tout le code généré sera placé dans les dossiers appropriés selon la structure de projet définie dans les instructions.

```text
<ProjectFolder>
│
├── PageModels      # Stores all Page Object Model classes
├── Actions         # Contains reusable SharedAction classes
├── TestCases       # Stores all test scenario classes
├── TestData        # Contains test data files (e.g., XML, Excel)
│
└── <OtherFiles>
```

Voici un exemple de requête que nous adressons à Copilot pour générer un script de test, avec le fragment HTML du conteneur collé :

![Copilot Prompt](../images/copilot-prompt.png)

Nous pouvons voir que GitHub Copilot génère le code étape par étape :
1. Il génère d'abord le Page Object Model du conteneur.
2. Puis il génère le SharedAction permettant de cliquer sur le conteneur.
3. Il génère les paramètres de test utilisés dans le SharedAction.

![Copilot output](../images/copilot-output.png)


## Conclusion
Comme nous le voyons, l'utilisation de GitHub Copilot avec le fichier d'instructions fourni améliore nettement l'expérience de développement des scripts d'automatisation de tests dans WebEngine. Elle garantit que le code généré est cohérent, maintenable et conforme aux bonnes pratiques, permettant aux développeurs de se concentrer sur l'écriture de tests efficaces plutôt que sur du code répétitif.

## Étape suivante : laisser l'agent piloter le navigateur lui-même
Les instructions statiques ne font que décrire le framework. Avec les plugins MCP de WebEngine, Copilot (ainsi que Codex, Claude Code et OpenCode) peut observer votre application en direct, interagir avec elle et générer du code à partir de ce qu'il voit réellement. Consultez [Plugins MCP pour les agents de codage](mcp-plugins.md).
