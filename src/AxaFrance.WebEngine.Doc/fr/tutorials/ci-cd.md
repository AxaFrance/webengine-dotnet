# Intégrer vos tests dans un environnement DevOps

Lorsque votre équipe travaille selon une méthodologie Agile, l'automatisation des tests est essentielle et bénéfique. Dans cet article, nous verrons comment intégrer votre solution d'automatisation des tests dans un environnement DevOps.

## Procédures d'intégration DevOps
Les schémas suivants décrivent la manière dont nous testons les applications mobiles chez AXA. Les schémas relatifs aux applications Web sont très similaires.

![Devops Mobile](../images/devops-mobile.png)

L'équipe de développement utilise un dépôt Git pour collaborer sur le code, une plateforme DevOps pour compiler les solutions, exécuter les tests unitaires et générer les paquets d'application.

L'équipe de test utilise également un dépôt Git pour gérer le versionnement des scripts de test et une plateforme DevOps pour exécuter les tests sur les appareils (ou navigateurs) sélectionnés, puis intègre le rapport de test dans le système de gestion des tests.

La procédure est déclenchée à chaque fois qu'un paquet d'application est généré avec succès.

### Définir le pipeline de test
Prenons Azure DevOps comme exemple : voici à quoi ressemble un pipeline de test Android :

![Pipeline Definition](../images/pipeline-definition.png)

Le pipeline est déclenché lorsqu'un paquet Android est généré par un autre pipeline de build (lui-même déclenché par une Pull Request ou un Merge). Il récupère ensuite le paquet (nommé `_Android`) et une version spécifique du script de test (nommée `_test`).

Le pipeline lancera plusieurs étapes en parallèle. À chaque étape, la même suite de tests est exécutée sur les appareils sélectionnés, c'est-à-dire :
  * Téléverser le paquet vers le fournisseur de cloud d'appareils
  * Exécuter le script de test sur l'appareil sélectionné
  * Générer les résultats de test
  * Et intégrer les résultats de test au système de gestion des tests


  ### Conclusion
  Grâce à l'intégration avec la plateforme DevOps, les tests automatisés sont lancés automatiquement sur les appareils sélectionnés à chaque fois qu'un développeur effectue une Pull Request ou un Merge. Le retour d'information sur la qualité logicielle est très rapide.

  Sur d'autres plateformes DevOps telles que GitHub Actions ou Jenkins, l'implémentation peut varier, mais le principe reste le même.
