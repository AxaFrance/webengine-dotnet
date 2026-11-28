# Fichier de configuration des tests

Pour simplifier les arguments de la ligne de commande, certains paramètres peuvent être spécifiés dans un fichier de configuration `appsettings.json`. 
Si un paramètre est fourni des deux côtés, la valeur fournie en ligne de commande sera prise en compte.

```json
{
  "LogDir": null,
  "GridConnection": "http://localhost:4723/wd/hub",
  "GridForDesktop": false,
  "UseAppiumForWebMobile": false,
  "Username": "",
  "Password": "",
  "PackageUploadTargetUrl": "https://yourcloudprovider.com/apploader/upload",
  "AllowInsecureCertificate": false,
  "PackageName": "my.company.myapplication",
  "EncryptionKey": null,
  "OsVersion": null,
  "BrowserVersion": null,
  "Capabilities": {
    "additionalCapability1": "value1",
    "additionalCapability2": "value2"
  },
  "chromeOptions": [ "incognito" ],
  "firefoxOptions": [],
  "edgeOptions": [ "inprivate", "start-maximized" ],
  "safariOptions": []
}
```

## Options générales
* `LogDir` : le répertoire dans lequel stocker le rapport de test. Si la valeur est null, le dossier temporaire par défaut sera utilisé.
* `GridConnection` : l'URL du Selenium Grid ou du serveur Appium utilisée pour les tests mobiles ou les tests de bureau distants.
* `GridForDesktop` : les tests Web de bureau classiques s'exécutent localement et ignorent Selenium Grid. Définissez `true` pour acheminer également les tests sur navigateur de bureau via le Selenium Grid. Les tests mobiles ne sont pas affectés par cette valeur.
* `UseAppiumForWebMobile` : lorsqu'elle est définie sur `true`, force le framework à utiliser Appium pour les tests sur navigateur Web mobile (par exemple Chrome sur Android, Safari sur iOS) au lieu d'une connexion Selenium Grid pure. Utile lorsque votre fournisseur de grid exige Appium pour le Web mobile.
* `Username` : le nom d'utilisateur pour l'authentification au Selenium Grid.
* `Password` : le mot de passe pour l'authentification au Selenium Grid.
* `PackageUploadTargetUrl` : le point de terminaison URL utilisé pour téléverser le paquet de l'application (`.apk` ou `.ipa`).
* `PackageName` : le nom du paquet de l'application testée (généralement au format *com.company.product*).
* `EncryptionKey` : une clé personnalisée utilisée pour chiffrer et déchiffrer les valeurs sensibles (telles que les mots de passe) dans les fichiers de données de test. Si la valeur est `null`, WebEngine utilise une clé intégrée par défaut. Pour des raisons de sécurité, évitez de stocker une véritable clé dans un fichier de configuration partagé — utilisez plutôt le remplacement de jetons sur votre plateforme DevOps.
* `AllowInsecureCertificate` : lorsque la valeur est `true`, le navigateur acceptera les certificats SSL auto-signés ou non approuvés. Utile pour les environnements de test qui ne disposent pas d'un certificat de confiance.
* `BrowserVersion` : fixe la version du navigateur lors de la connexion à un Selenium Grid qui l'exige.
* `Capabilities` : capacités supplémentaires envoyées à Appium ou au Selenium Grid pour des besoins de configuration particuliers.

## Options pour les navigateurs
* `chromeOptions`, `firefoxOptions`, `edgeOptions` et `safariOptions` : options de lancement par défaut pour chaque navigateur. Lorsque `BrowserFactory.GetDriver` est appelé, les options du navigateur sélectionné sont appliquées automatiquement. Par exemple, avec la configuration ci-dessus, Chrome s'ouvrira en mode `incognito` et Edge en mode `inprivate` avec la fenêtre maximisée.
* Chrome accepte également les entrées `binarylocation=<path>` et `userpreference=<json>` dans `chromeOptions` pour sélectionner le binaire du navigateur ou définir les préférences du profil.
* Firefox utilise par défaut un profil temporaire isolé. Ajoutez `profile=<path>` à `firefoxOptions` pour réutiliser un profil Firefox spécifique.

> [!NOTE]
> La modification des capacités peut affecter le comportement des tests Web Mobile et App Mobile. N'utilisez cette option qu'en cas de nécessité.
