# Lancer des tests avec Web Runner
`WebRunner` est le composant permettant d'exécuter des tests automatisés et de produire des rapports XML détaillés.
Selon le langage de programmation utilisé pour créer la solution d'automatisation des tests, la ligne de commande diffère légèrement.
Toutefois, tous les comportements et arguments restent identiques.

> [!WARNING]
> Les espaces ne sont pas acceptés comme valeurs de paramètres. Les paramètres contenant des espaces doivent être entourés de guillemets doubles.

# [.NET](#tab/netcore)
```batch
webrunner "-a:<testproject>" [-data:<testdata>] [-env:<env_ariable>] [-browser:<browser-type>] [optional_arguments]
```
# [Java](#tab/java)
```batch
java -jar MyProject.jar [-data:<testdata>] [-env:<env_ariable>] [-browser:<browser-type>] [optional_arguments]
```
***

## Prérequis
Pour exécuter des tests créés avec le framework WebEngine, vous devez fournir une solution d'automatisation de tests compilée et spécifier le type de navigateur.

### Paramètres requis
* `-a:<testproject>` : *(uniquement .NET)* Le nom de fichier ou le chemin complet de la bibliothèque DLL du projet de test compilé.
* `-browser:<browser-type>` : Le navigateur ou la plateforme sur lequel exécuter les tests. Consultez [Types de navigateurs](#-browserbrowser) pour les valeurs prises en charge.

### Tests pilotés par les données
Si votre solution utilise une approche Data-Driven, vous pouvez fournir les fichiers suivants :
* `-data:<testdata>` : Données de test à utiliser pour l'exécution pilotée par les données, au format XML. Si ce paramètre n'est pas fourni, les tests s'exécuteront sans données de test.
* `-env:<env_variable>` : Variables d'environnement au format XML, permettant de stocker les données de test liées à l'environnement, telles que les URL, les noms d'hôte ou les identifiants.


### Exemples
#### Exécuter des tests sur des navigateurs de bureau
La ligne de commande suivante lance la solution dans le navigateur `Firefox` et génère les rapports de test dans `C:\Temp`

# [.NET](#tab/netcore)
```batch
WebRunner.exe "-a:MyProject.dll" "-data:Data.xml" "-env:Staging.xml" "-browser:Firefox" "-outputDir:C:\Temp"
```

# [Java](#tab/java)
```batch
java -jar MyProject.jar "-data:Data.xml" "-env:Staging.xml" "-browser:Firefox" "-outputDir:C:\Temp"
```
***


#### Exécuter un test d'application Web sur un émulateur Android
La ligne de commande suivante lance le même test sur un appareil `Android` émulé (nécessite Android Emulator + un serveur Appium en local) avec le navigateur `Chrome`.

# [.NET](#tab/netcore)
```batch
WebRunner.exe "-a:MyProject.dll" "-data:Data.xml" "-env:Env.xml" "-platform:Android" "-browser:Chrome" "-device:Emulator" "-outputDir:C:\Temp"
```

# [Java](#tab/java)
```batch
java -jar MyProject.jar "-data:Data.xml" "-env:Env.xml" "-platform:Android" "-browser:Chrome" "-device:Emulator" "-outputDir:C:\Temp"
```
***

#### Exécuter un test d'application sur un Device Cloud compatible Selenium
La ligne de commande suivante installe le paquet de l'application, puis lance le test sur un `iPhone 12`, via le device cloud fourni.
```batch
WebRunner.exe "-a:AppProject.dll" "-data:Data.xml" "-env:Staging.xml" "-platform:iOS" "-browser:IOSNative" "-device:iPhone 12" "-grid:http://seleniumgrid.com/wd/hub" "-appId:C:\app_under_test.ipa"
```

#### Chiffrer les données sensibles
Pour chiffrer des données sensibles (telles que les mots de passe) destinées aux fichiers de données de test :
```batch
WebRunner.exe "-encrypt" "MySecretPassword" "-encryptionKey:MyEncryptionKey"
```


## Paramètres facultatifs

> [!NOTE]
> Certains paramètres peuvent être fournis dans le fichier de configuration `appsettings.json` pour C# et `application-properties.yml` pour JAVA.

> Veuillez consulter [Configuration des tests C#](appsettings.md) pour C#

> Veuillez consulter [Configuration des tests JAVA](appsettings-java.md) pour Java

### Paramètres courants

#### -browser:\<browser>
**Obligatoire.** Spécifie le navigateur ou la plateforme sur lequel exécuter le test. Valeurs prises en charge :
- **Navigateurs de bureau :**
  - `Chrome` - Google Chrome
  - `Firefox` - Mozilla Firefox
  - `Edge` ou `ChromiumEdge` - Microsoft Edge (basé sur Chromium)
- **Navigateurs mobiles (nécessite Appium ou Selenium Grid) :**
  - `Safari` - navigateur iOS Safari (appareils iOS ou MacOS)
  - `Chrome` - Google Chrome sur les appareils Android
- **Applications natives mobiles :**
  - `IOSNative` - application native iOS
  - `AndroidNative` - application native Android

> [!NOTE]
> Internet Explorer n'est plus pris en charge. Utiliser `IE` ou `InternetExplorer` comme valeur de navigateur provoquera une erreur.

Consultez : <xref:AxaFrance.WebEngine.BrowserType> pour plus de détails.

#### -platform:\<platform>
Spécifie la plateforme d'exécution des tests. Valeurs prises en charge :
- `Windows` (par défaut) — tests sur navigateur de bureau
- `Android` — appareils Android (navigateur ou application native)
- `iOS` — appareils iOS (navigateur ou application native)

Consultez : <xref:AxaFrance.WebEngine.Platform> pour plus de détails.

#### -outputDir:\<outputFolder>
Spécifie le dossier dans lequel stocker les résultats de l'exécution des tests et les rapports de test. Ce paramètre peut également être défini dans `appsettings.json` pour C# et `application.yml` pour Java.

#### -u
Enregistre les rapports dans un dossier unique suffixé par la date et l'heure (format : `yyyyMMdd_hhmmss`). Lorsque cet indicateur est présent, chaque exécution de test créera un dossier distinct horodaté, évitant ainsi l'écrasement des rapports.

#### -m
Spécifie le mode de débogage manuel. Utilisez ce mode pour déboguer les scénarios de test en local. Lorsqu'un test échoue, l'exécution s'interrompt pour une intervention manuelle avant la phase de nettoyage.

#### -h ou -hide
*(Windows uniquement)* Masque la fenêtre de console pendant l'exécution des tests.

#### -junit:\<junit-report-path>
En plus du rapport XML par défaut, génère un rapport de test conforme à JUnit 2.6. Utile pour publier les résultats de test sur les plateformes d'intégration continue.

#### -html:\<html-report-path>
En plus du rapport XML par défaut, génère un rapport de test HTML. Le rapport sera généré dans le dossier indiqué. Le rapport HTML contient des fichiers CSS, JavaScript et des captures d'écran (screenshot). Si vous souhaitez partager le rapport, vous devez copier le dossier entier.

#### -showReport
Lance `Report Viewer` après l'exécution des tests pour afficher les résultats.

#### -encryptionKey:\<key>
Spécifie la clé de chiffrement à utiliser lors du déchiffrement des données sensibles dans les fichiers de données de test. À utiliser avec la commande `-encrypt` pour chiffrer les valeurs sensibles.

### Paramètres pour les tests mobiles
Pour exécuter des tests sur des appareils mobiles, définissez `-platform` sur `Android` ou `iOS` et utilisez les arguments supplémentaires suivants :

#### -appId:\<application-path>
**Obligatoire pour les applications natives mobiles.** Spécifie le chemin vers le paquet de l'application à tester :
- Pour Android : fichier `.apk` ou `.aab`
- Pour iOS : fichier `.ipa` ou `.app`

Ce paramètre est obligatoire lors de l'utilisation de `-browser:AndroidNative` ou `-browser:IOSNative`.

#### -grid:\<gridUrl>
Indique l'URL du Selenium Grid à utiliser pour se connecter à un device cloud. La valeur par défaut est `http://localhost:4723/wd/hub` pour un serveur Appium local.
Si vous utilisez un device cloud hébergé, veuillez consulter la documentation de votre fournisseur de services.

> [!NOTE]
> Lorsque l'argument `-grid` est fourni, l'option `GridForDesktop` est automatiquement définie sur `true`, activant Selenium Grid à la fois pour les tests mobiles et de bureau.

#### -desktopGrid
Active l'utilisation de Selenium Grid pour les tests Web de bureau. Lorsque cette option est définie, les tests sur navigateur de bureau s'exécutent également via le Selenium Grid spécifié.

#### -username:\<username>
Spécifie le nom d'utilisateur pour l'authentification au Selenium Grid. Requis par certains fournisseurs d'appareils dans le cloud.

#### -password:\<password>
Spécifie le mot de passe pour l'authentification au Selenium Grid. Requis par certains fournisseurs d'appareils dans le cloud.

> [!TIP]
> Utilisez la commande `-encrypt` pour chiffrer votre mot de passe avant de le stocker dans les fichiers de configuration.

#### -device:\<deviceName>
Spécifie le nom de l'appareil pour la sélection. Exemples : `iPhone Xs`, `Huawei P30`, `Emulator`. Consultez la documentation de votre fournisseur cloud pour connaître les noms d'appareils disponibles.

#### -osVersion:\<version>
Spécifie la version du système d'exploitation pour la sélection de l'appareil. Exemples : `14.1`, `9.0`. Consultez la documentation de votre fournisseur cloud pour connaître les versions de système d'exploitation disponibles.

### Commandes spéciales

#### -encrypt
Chiffre une valeur de chaîne pour un stockage sécurisé dans les fichiers de données de test. Ce doit être le premier argument.

**Syntaxe :**
```batch
WebRunner.exe "-encrypt" "<data-to-encrypt>" "-encryptionKey:<your-key>"
```

**Exemple :**
```batch
WebRunner.exe "-encrypt" "MyPassword123" "-encryptionKey:MySecretKey"
```

La valeur chiffrée sera affichée dans la console et pourra être utilisée dans vos fichiers de données de test.

### Où trouver le package WebRunner ?
Le package WebRunner est installé via un package NuGet (.NET) ou Maven (Java).
Après la compilation de votre projet d'automatisation de tests, il se trouve dans le dossier de sortie du projet.
