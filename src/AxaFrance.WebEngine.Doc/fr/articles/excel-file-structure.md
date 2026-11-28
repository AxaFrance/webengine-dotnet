# Structure du fichier Excel
Cet article explique la structure du classeur Excel avec lequel le complément WebEngine peut travailler.

## Structure du fichier
Un classeur de données de test contient au moins 3 feuilles, comme indiqué ci-dessous.
Vous pouvez télécharger le fichier Excel d'exemple et vous en servir comme point de départ pour le vôtre.

### PARAMS
Référence tous les paramètres de test qui peuvent être utilisés dans la solution d'automatisation.
Les commentaires associés à un paramètre peuvent être utilisés lors de la génération de code, afin que les ingénieurs en automatisation comprennent chaque paramètre lorsqu'il est utilisé dans le script.

La feuille Excel doit être nommée `PARAMS`. Les noms de paramètres doivent être des identifiants de code valides et **ne peuvent pas** contenir d'espace.

Par exemple : voici les paramètres d'un système de recherche de personnes dans une entreprise.
![Structure Excel - Paramètres](../images/excel-structure-params.png)

### ENV
Permet de stocker les paramètres techniques liés à l'environnement de test, tels que l'URL de l'application, les mots de passe ou les données de test dépendantes de l'environnement.

La feuille Excel doit être nommée `ENV`

![Structure Excel - Environnement](../images/excel-structure-env.png)

L'exemple ci-dessus illustre l'utilisation de données de test dépendantes de l'environnement, telles que `URL` et `AGENTID`, qui peuvent être sélectionnées en fonction de l'environnement de test indiqué dans les données de test.

### Données de test
Le fichier peut contenir une ou plusieurs feuilles de données de test. En général, chaque feuille représente une suite de tests ou des tests partageant le même objectif.

![Structure Excel - Données de test](../images/excel-structure-testdata.png)
