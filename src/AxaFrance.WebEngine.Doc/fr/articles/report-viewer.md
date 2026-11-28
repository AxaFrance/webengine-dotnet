# Consulter un rapport avec ReportViewer
ReportViewer est une application qui permet de consulter les résultats de test sous forme graphique.

Comme illustré ci-dessous, les cas de test exécutés sont listés sur le côté gauche.
Lorsqu'un cas de test est sélectionné, les étapes détaillées du test, les données de test, la screenshot et autres informations nécessaires s'affichent sur le côté droit.

![Visionneuse de rapports](../images/report-viewer.png)


## Quand le rapport est-il généré ?
Chaque exécution de test via `WebRunner.exe` ou `webrunner.jar` génère un rapport de test dans le répertoire indiqué par le paramètre `-outputDir`.
Lorsque les tests sont lancés avec l'option `-showReport`, la visionneuse de rapports est lancée automatiquement après l'exécution des tests.

> [!IMPORTANT]
> N'utilisez PAS l'option `-showReport` lorsque le test est lancé sur une plateforme DevOps.
> Cela afficherait une application graphique sur le serveur distant, ce qui peut poser des problèmes.



## Consulter un rapport existant
Le rapport généré par le framework WebEngine est au format XML. Pour ouvrir un rapport existant, cliquez sur le bouton `Open a report`

![Ouvrir un rapport dans la visionneuse](../images/report-viewer-open.png)


# Rapport HTML
Si vous ne souhaitez pas utiliser la visionneuse de rapports, il est également possible de générer un rapport HTML.
Le rapport HTML contient des informations sur la structure des tests et les données de test.
Toutefois, en raison de leur complexité, les résultats d'accessibilité et d'utilisation des ressources ne peuvent pas être consultés dans un rapport HTML.
![Visionneuse de rapport HTML](../images/img-report-html.png)

