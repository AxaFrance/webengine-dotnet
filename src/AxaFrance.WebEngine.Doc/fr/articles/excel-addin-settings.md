# Paramètres

## Boîte de dialogue des paramètres
Avant de lancer des tests depuis le complément WebEngine pour Excel, configurez le complément et votre solution d'automatisation de tests.

Ouvrez l'onglet **WebEngine** et cliquez sur **Settings**.

![Paramètres Excel](../images/excel-settings.png)

## Paramètres

* `Export folder` : Dossier dans lequel `ENV.xml` et les fichiers XML de données de test sont écrits.
* `WebRunner folder` : Dossier contenant `WebRunner.exe` (pour les projets de test .NET) ou `WebRunner.jar` (pour les projets de test Java).
* `Test assembly` : Projet de test compilé (`.dll`) ou archive de test Java (`.jar`).
* `Default browser` : Navigateur présélectionné lors de l'ouverture de la boîte de dialogue de lancement.
* `Excluded tabs` : Feuilles de calcul ignorées par les commandes d'export (séparées par des points-virgules). La valeur par défaut est `NOTE;DATA_TABLE;PARAMS;ENV`.

> [!NOTE]
> WebEngine sélectionne automatiquement le lanceur :
> Pour un projet de test .NET, il lance `WebRunner.exe` ; pour un projet de test Java, il lance
> `WebRunner.jar` avec le JRE fourni lorsqu'il est disponible.

Les paramètres sont stockés dans `%APPDATA%\AxaFrance.WebEngine\excelSetting.xml`, au même emplacement que celui utilisé par l'ancien complément VSTO.
Ils sont réutilisés au prochain démarrage d'Excel.

Si vous travaillez avec une autre solution d'automatisation de tests, mettez à jour les chemins et l'assembly de test.
