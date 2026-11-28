# Approche de test pilotée par mots-clés

Le **test piloté par mots-clés**, ou **test basé sur les mots-clés d'action**, est une méthodologie de test qui sépare la documentation des cas de test en différents mots-clés d'action.

Le processus de conception des cas de test est également divisé en 2 étapes distinctes :
- Modélisation du processus de test
- Développement du script de test

## Modélisation du processus de test
Dans cette étape, vous devez analyser le système testé (*SUT*), définir les cas de test possibles et identifier les étapes de test de haut niveau qui peuvent être réutilisées dans différents cas de test.

Associez à chaque étape de test de haut niveau un **mot-clé d'action**, également appelé **mot-clé**. Chaque mot-clé représente une série d'opérations sur le *SUT* ainsi que les opérations nécessaires pour vérifier les résultats. Chaque mot-clé possède ses propres prérequis, sa logique et ses données de test (pour l'action et la vérification), et est implémenté avec du code (script).

Le cas de test complet est finalement représenté par la suite des mots-clés d'action et des données de test associées. Si un mot-clé reste trop complexe à implémenter, vous pouvez également diviser un mot-clé complexe en plusieurs mots-clés moins complexes.


La modélisation du processus de test est importante. Si la plupart des mots-clés sont réutilisables et compréhensibles, cela réduit l'effort nécessaire à la maintenance et à l'évolution de la solution d'automatisation des tests.

## Développement du script de test
Dans l'approche pilotée par mots-clés, le développement du script de test consiste à créer chaque mot-clé d'action pour un cas de test donné :
* Vérifie ses préconditions
* Contrôle le *SUT*
* Vérifie le résultat attendu du mot-clé d'action.
Puis assemblez ces mots-clés pour former un cas de test, avec les données de test associées.

> [!NOTE]
> Comme les mots-clés sont réutilisés dans différents cas de test, les données de test sont souvent paramétrées ou externalisées. Cette approche est généralement associée à une approche de test pilotée par les données.

> [!TIP]
> Lorsque vous implémentez des mots-clés avec WebEngine, vous bénéficiez de la **reprise et de la synchronisation intégrées** sur chaque action sur un élément. Il n'est pas nécessaire d'ajouter des attentes explicites ou des blocs try/catch pour `StaleElementReferenceException` — le framework le gère de manière transparente. Consultez [Bonnes pratiques — Reprise et synchronisation intégrées](../articles/best-practices.md#3-nouvelle-tentative-et-synchronisation-intégrées) pour plus de détails.

## Exécution des tests
L'approche de test pilotée par mots-clés est souvent combinée à l'approche pilotée par les données, car les mots-clés sont conçus pour être réutilisés dans différents scénarios.
Pendant l'exécution des tests, vous devez fournir les données de test du cas de test (ou, pour ainsi dire, les données de test de chaque mot-clé utilisé dans le cas de test).

![Association avec les données de test](../images/kd-asso-tcdata.png)

Les données de test sont souvent externalisées et associées à chaque cas de test.
Les frameworks de test pilotés par mots-clés chargent les données de test du cas de test, puis exécutent chaque mot-clé les uns après les autres.

Dans l'exemple ci-dessus, nous pouvons voir quelles données de test sont nécessaires pour chaque mot-clé et comment les données de test sont fournies pour chaque cas de test.
