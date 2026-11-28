# Fichier de configuration des tests

Pour simplifier les arguments de la ligne de commande, certains paramètres peuvent être spécifiés dans un fichier de configuration `application.yml`. 
Si un paramètre est fourni des deux côtés, la valeur fournie en ligne de commande sera prise en compte.

```yaml
webengineConfiguration:
  name: myproject-automation
  platformName: WINDOWS
  browserName: CHROME
  browserOptionList:
    - --incognito
    - --remote-allow-origins=*
  appiumConfiguration:
    gridConnection: https://hub-cloud.browserstack.com/wd/hub
    userName: XXXXXXX
    password: XXXXXXX
    localTesting:
      activate: false
      arguments:
        force: true
        forcelocal: true
        binarypath: C:\\BrowserStack\\BrowserStackLocal.exe
        localIdentifier: XXXX-YYYY
    capabilities:
      desiredCapabilitiesMap:
        geoLocation: FR
        deviceName: Samsung Galaxy S20 Ultra
        osVersion: 10.0
        projectName: myproject-automation
        buildName: myproject-automation-mobile
        sessionName: Samsung
        local: true
        networkLogs: true
        localIdentifier: XXXX-YYYY
applicationConfiguration:
  values:
    key-1: value-1
    key-2: value-2
    key-3: value-3
```

## Options générales
* `name` : le nom du projet d'automatisation.
* `platformName` : WINDOWS, ANDROID OU IOS 
* `browserName` : CHROMIUM_EDGE, CHROME, FIREFOX, SAFARI.
* `browserOptionList` : liste d'options du navigateur
* `appiumConfiguration` : propriétés de configuration pour BrowserStack. Consultez la documentation de BrowserStack
* `localTesting.activate` : active ou non les tests locaux
* `Capabilities` : fournit les capacités ou options Appium nécessaires à des besoins particuliers.

> [!NOTE]
> La modification des capacités peut affecter le comportement des tests Web Mobile et App Mobile ; n'utilisez cette option qu'en cas de nécessité.
