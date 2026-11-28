# Lancer une exécution de test
Vous pouvez lancer un test directement depuis Excel, une fois les [paramètres](excel-addin-settings.md) configurés. Pour lancer un test, suivez les instructions ci-dessous :

## 1. Sélectionner les tests à exécuter
Sélectionnez une ou plusieurs colonnes de cas de test (colonne C ou suivante) dans la feuille de données de test active.
Vous pouvez sélectionner n'importe quelle plage à l'intérieur de ces colonnes ; le complément utilise les colonnes sélectionnées pour déterminer les cas de test à exporter.
La sélection de toute la feuille est prise en charge, mais plus lente, car chaque colonne est inspectée.

![Sélection pour le lancement dans Excel](../images/excel-launch-select.png)

## 2. Cliquer sur « Launch Test »
Cliquez ensuite sur le bouton `Launch Test` disponible dans l'onglet du complément WebEngine :
![Clic sur Exécuter dans le complément Excel](../images/excel-addin-clickrun.png)

## 3. Choisir le navigateur et profiter de l'exécution
Dans la boîte de dialogue `Run selected test`, vous pouvez voir la liste des cas de test sélectionnés à exécuter.
Selon vos besoins, choisissez un navigateur de bureau ou une plateforme mobile.

![Boîte de dialogue d'exécution du complément Excel](../images/excel-addin-rundialog.png)

### Navigateurs de bureau
Le framework WebEngine prend en charge ces 4 navigateurs de bureau :
* Internet Explorer `deprecated`
* Mozilla Firefox
* Google Chrome
* Microsoft Edge (basé sur Chromium)

### Appareils mobiles
Vous pouvez également lancer directement des tests d'applications Web ou natives sur mobile.
* Appareil Android (pour les applications Android, fournies sous forme de paquet APK)
* Appareil iOS (pour les applications iOS, fournies sous forme de paquet IPA)
* Google Chrome Mobile (pour tester les applications Web sur un appareil Android)
* Safari (pour tester les applications Web sur un appareil iOS)

Pour lancer des tests sur des appareils mobiles, vous devez spécifier les paramètres suivants :
* `Device`, utilisé aussi bien pour les tests Web mobile que pour les tests d'application mobile, afin de sélectionner un appareil dans un cloud d'appareils compatible Selenium Grid ou un serveur Appium local selon les paramètres.
* `App Package`, utilisé uniquement pour les tests d'application mobile, indique le chemin du paquet APK ou IPA à téléverser et installer sur l'appareil de test.
