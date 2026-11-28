# Installer le complément WebEngine pour Excel

Le complément est un fichier `.xll` Excel-DNA. Il n'utilise ni VSTO, ni d'enregistrement COM, ni d'installateur.

## Prérequis

- **Excel 64 bits** (Excel 2013 ou version ultérieure). Le complément cible uniquement Office 64 bits.
- **.NET 8 Desktop Runtime (x64)** : [télécharger](https://dotnet.microsoft.com/download/dotnet/8.0).

## Installation

1. Téléchargez `AxaFrance.WebEngine.ExcelAddin-AddIn64-packed.xll` depuis la [page des versions GitHub](https://github.com/AxaFrance/webengine-dotnet/releases).

> [!TIP]
> Les versions de développement sont également publiées par le workflow GitHub Actions **Build Excel add-in**.
> Ouvrez la dernière exécution réussie et téléchargez l'artefact `webengine-excel-addin-x64-*`.
2. Si le fichier a été téléchargé depuis Internet, faites un clic droit dessus, ouvrez **Propriétés**, puis sélectionnez **Débloquer**.
3. Dans Excel, ouvrez **Fichier > Options > Compléments**.
4. En bas, sélectionnez **Compléments Excel** dans la liste **Gérer**, puis cliquez sur **Atteindre...**.
5. Cliquez sur **Parcourir...**, sélectionnez le fichier `.xll`, puis confirmez.
6. L'onglet **WebEngine** apparaît dans le ruban.

## Vérifier l'installation

Saisissez la formule suivante dans une cellule quelconque :

```text
=WEBENGINE_ADDIN_VERSION()
```

Elle renvoie la version du complément installé. Si la formule n'est pas reconnue, vérifiez les prérequis et assurez-vous que le complément est activé dans la boîte de dialogue des compléments Excel.

## Déploiement en entreprise

Pour les environnements gérés :

- Signez le fichier XLL avec le certificat de signature de code de votre organisation.
- Distribuez-le avec votre outil de déploiement logiciel habituel (Intune, SCCM, wrapper MSI, etc.).
- Ajoutez le chemin du fichier XLL à la liste des compléments Excel de l'utilisateur, ou laissez les utilisateurs l'ajouter une fois via les options d'Excel.

## Dépannage

| Symptôme | Cause / correction |
|---|---|
| L'onglet WebEngine n'apparaît pas | Le fichier XLL est désactivé dans **Fichier > Options > Compléments > Gérer : Éléments désactivés**. Réactivez-le. |
| « Ce fichier est bloqué » | Débloquez le fichier XLL dans ses propriétés. |
| Erreur du runtime .NET au démarrage d'Excel | Installez le .NET 8 Desktop Runtime (x64). |
| Le complément ne se charge pas | Vérifiez qu'Excel est en 64 bits ; le fichier XLL 32 bits n'est pas fourni. |
