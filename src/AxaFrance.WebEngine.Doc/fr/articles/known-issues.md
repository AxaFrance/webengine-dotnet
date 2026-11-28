# Problèmes connus et contournements possibles

Cette page récapitule certains problèmes connus qui ne peuvent pas être résolus au niveau du framework, ou pour lesquels vous devez peut-être modifier les paramètres système afin d'exécuter des tests automatisés.

## GetAttribute, GetInnerHtml, GetOuterHtml, Value renvoient `null`
Ce problème est dû à un bug du driver Chrome antérieur à la version 92.0. Pour tester votre application, vous pouvez mettre à jour Chrome installé sur votre appareil afin d'utiliser une version récente du driver Chrome. 

## IsVisibleInViewPort lève une exception
Ce problème peut survenir sur les anciens appareils mobiles équipés d'une ancienne version de navigateur, comme Chrome 69. Pour déterminer si un élément se trouve dans la zone d'affichage (viewport), le framework utilise la fonction JavaScript `getBoundingClientRect()`, qui n'est pas disponible dans les anciennes versions de navigateurs (comme Chrome 69 installé avec Android 9.0).

## Le glisser-déposer ne fonctionne pas sur les navigateurs mobiles
Ce problème est connu : les appareils mobiles n'ayant pas de souris, l'opération de glisser est souvent initiée par un appui long.


## Edge affiche une fenêtre de connexion lors de l'initialisation de WebDriver
![Connexion forcée à Edge](../images/forced-signin-edge.png)

Ce problème survient lorsque votre administrateur d'entreprise impose la connexion des utilisateurs lors de l'utilisation du navigateur Edge basé sur Chromium. Vous pouvez demander à l'administrateur d'exclure vos machines de test de la connexion obligatoire en modifiant les GPO (stratégies de groupe) ou le registre Windows de vos machines de test :

* Clé : `HKEY_LOCAL_MACHINE\SOFTWARE\Policies\Microsoft\Edge`
* Valeur : `BrowserSignin`, Type : `DWORD`
* Données :
    * `Disabled` = 0
    * `Enabled` = (supprimer la valeur)
    * `Force` = 2

Supprimer la valeur ou modifier les données à 0 désactive la connexion forcée
