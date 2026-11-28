# Exporter les données de test

Le complément WebEngine vous permet d'exporter les données de test et les variables d'environnement au format XML, afin qu'elles puissent être utilisées par la solution d'automatisation de tests.

![Export Excel](../images/excel-export.png)

> [!IMPORTANT]
> Les solutions d'automatisation de tests développées avec le framework WebEngine ne lisent pas directement les fichiers Excel.
> Les données de test doivent être exportées au format XML.
> Lorsqu'un test est lancé depuis Excel, le complément écrit les fichiers XML dans le dossier d'export configuré et les transmet à WebRunner.

Dans le groupe **Test data**, vous pouvez :
* **Export Selected** : Exporte les cas de test des colonnes sélectionnées vers un fichier XML de données TestSuite.
* **Export Current Sheet** : Exporte tous les cas de test de la feuille de données active. Par défaut, le fichier XML porte le même nom que la feuille en cours.
* **Export With Filter** : Exporte les cas de test correspondant aux termes à inclure/exclure.
Par exemple, pour exécuter des tests dont le nom contient « E2E », utilisez `E2E` comme filtre :
  ![Filtre d'export Excel](../images/excel-export-filter.png)
* **Export Environment** : Exporte les variables d'environnement de la feuille nommée `ENV` et génère `ENV.xml`.

