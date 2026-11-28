# Utilisation du complément WebEngine pour Excel

> [!NOTE]
> Le complément Excel est désormais développé avec **Excel-DNA** et cible Excel 64 bits sur Windows.
> Il remplace l'ancien complément VSTO tout en conservant le même format de feuille de calcul et le même fichier de paramètres.

Dans de nombreuses entreprises, Excel est largement utilisé pour traiter des données. De nombreuses équipes de test l'utilisent pour gérer les données de test des tests manuels ou automatisés.
Le complément Excel de Web Engine a été conçu pour gérer facilement les données de test et exécuter des tests sur l'ordinateur local.

Le complément peut être utilisé par tous les membres de l'équipe :
* Les testeurs et les Product Owners peuvent définir et maintenir les données de test, lancer des tests automatisés et observer leur exécution.
* Les ingénieurs en automatisation de tests et les développeurs peuvent développer et déboguer la solution de test.

## Vue d'ensemble

![Complément Excel](../images/excel-addin.png)

Le complément Excel vous permet de :

* Exporter les données de test d'Excel vers des fichiers xml.
* Lancer des exécutions de tests.
* Définir les options de génération et d'exécution.
* Générer des extraits de code pour faciliter la maintenance.

> [!IMPORTANT]
> La solution d'automatisation de tests ne consomme PAS le format Excel comme données de test.
> Les données de test et les variables d'environnement sont toujours fournies au format XML, exportées via le complément.

## Installer le complément Excel de WebEngine
La dernière version du complément Excel est disponible sur la page des versions GitHub : [https://github.com/AxaFrance/webengine-dotnet/releases](https://github.com/AxaFrance/webengine-dotnet/releases)

Consultez [Installer le complément](excel-install.md) pour les étapes d'installation du fichier XLL et le prérequis relatif au .NET 8 Desktop Runtime.

## Exemple de fichier de données de test
Vous pouvez télécharger un exemple de fichier de données de test ici : [WebEngine-TestData.xlsx](../files/WebEngine-TestData.xlsx), puis suivre les articles listés dans ce chapitre pour comprendre la structure du fichier de données de test.

Dans ce chapitre, vous trouverez également des détails sur :
* [Exporter les données de test](excel-addin-export.md)
* [Paramètres](excel-addin-settings.md)
* [Lancer un test depuis Excel](excel-addin-launch.md)
* [Outils intégrés](excel-addin-tools.md)



