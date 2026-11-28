# Approches de test et tutoriels

Le framework WebEngine prend en charge plusieurs approches de test selon la méthodologie de votre équipe et la complexité du projet.
Cette section présente des tutoriels pas à pas pour chaque approche, avec des exemples de code en C#/.NET et Java.

| Approche | Description |
|---|---|
| **Scripting linéaire** | Scripts de test simples écrits directement dans un framework de tests unitaires (par exemple MsTest, NUnit, JUnit). Idéal pour les tests simples ou exploratoires. |
| **Gherkin / BDD** | Scénarios de test écrits en Gherkin (Given/When/Then) avec SpecFlow (.NET) ou Cucumber (Java). Idéal pour les tests d'acceptation au niveau fonctionnel. |
| **Piloté par mots-clés** | Tests modélisés comme une suite de mots-clés réutilisables (actions), chacun avec ses données de test associées. Idéal pour l'automatisation des tests de bout en bout. |
| **Piloté par les données** | Étend l'approche pilotée par mots-clés avec des données de test externalisées (Excel + XML). Permet d'exécuter le même test avec plusieurs jeux de données sans modifier le code. |
