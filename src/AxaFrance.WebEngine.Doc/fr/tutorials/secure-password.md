# Mots de passe sécurisés

Pendant le test, vous pouvez avoir besoin d'un compte de test associé à un mot de passe. Pour protéger votre environnement de test, il est recommandé de sécuriser le mot de passe, c'est-à-dire :
-	N'utilisez pas de mot de passe en clair dans le code
-	Ne stockez pas de mot de passe en clair dans le fichier de données de test
-	Si nécessaire, stockez le mot de passe chiffré dans les données de test, et déchiffrez les données lors de l'utilisation des mots de passe.

WebEngine fournit une solution native pour y parvenir :
-	Une méthode pour chiffrer un mot de passe
-	Une méthode pour définir le mot de passe de manière sécurisée dans un champ de mot de passe

## Chiffrement
Pour le chiffrement, vous pouvez définir `encryption key` dans [appsetting.json](../articles/appsettings.md), puis utiliser l'une des méthodes suivantes pour calculer les données chiffrées :
### Via WebRunner
Si vous disposez d'une clé de chiffrement stockée dans appsettng.json (ce qui n'est pas recommandé dans un stockage partagé), vous pouvez exécuter cette ligne de commande pour obtenir les données chiffrées :
```base
> WebRunner.exe -encrypt helloworld
Encrypted data is: Iw6buAX7oY97dbk/w3gXLA==
```


Pour des raisons de sécurité, il est recommandé de laisser un jeton dans `appsettings.json`, puis de remplacer sa valeur sur la plateforme DevOps, ou de passer le paramètre `-encryptionKey` sur la ligne de commande lors du lancement du test.
```base
> WebRunner.exe -encrypt helloworld -encryptionKey:my128bitkey
Encrypted data is: rTGtyWKevbTjT3RkSAJvYA==
```


### Via `Encrypter.Encrypt(string)`
Si vous n'utilisez pas WebRunner (par exemple, si vous utilisez Gherkin ou l'approche de scripting linéaire), vous pouvez utiliser la méthode <xref:AxaFrance.WebEngine.Encrypter.Encrypt(System.String)> pour calculer les données chiffrées dans le code. Dans ce cas, vous devez placer la clé de chiffrement dans `appsetting.json`

Une fois les données chiffrées, elles peuvent être utilisées dans le code ou dans les données de test.

## Utiliser un mot de passe chiffré
Afin de ne pas exposer les données chiffrées à l'utilisateur, WebEngine ne rend pas la fonction de déchiffrement accessible depuis l'extérieur. Pour placer des données chiffrées dans un champ de mot de passe, vous devez utiliser la méthode :
<xref:AxaFrance.WebEngine.Web.WebElementDescription.SetSecure(System.String)>.

- SetSecure ne fonctionne que sur les champs de type mot de passe. Il prend les données chiffrées, les déchiffre et les saisit à la volée.
- Si le champ n'est pas un champ de mot de passe, SetSecure refuse de fonctionner et lève une exception
- Vous pouvez bien sûr utiliser SetValue() ou SendKeys() pour placer un mot de passe en clair dans le champ de mot de passe.

> [!NOTE]
> Si vous utilisez une clé personnalisée, ne commitez pas `appsettings.json` contenant une clé de chiffrement réelle.
> Utilisez plutôt, dans l'environnement DevOps, la méthode de remplacement de jeton pour renseigner la clé de chiffrement de manière sécurisée. Vous pouvez même utiliser une clé de chiffrement différente pour chaque environnement de test.

## Exemple

```csharp
public void SecurePassword()
{
    WebElementDescription passwordBox = new WebElementDescription(driver) {
        Id = "password"
    };
    WebElementDescription inputBox = new WebElementDescription(driver)
    {
        Id = "inputValue"
    };
    var password = Encrypter.Encrypt("password");
    passwordBox.SetSecure(password); // -> OK
    inputBox.SetSecure(password);    // -> Error. inputBox is not a password box
}
```
