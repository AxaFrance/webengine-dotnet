# Organiser les éléments d'interface avec PageModel

Nous avons déjà abordé l'utilisation des PageModels dans l'article [Tester une application Web](../articles/webengine-web.md).
Cet article vous montre comment l'utiliser dans les activités d'automatisation des tests.

> [!NOTE]
> PageModel s'applique aussi bien aux tests Web qu'aux tests d'applications mobiles.

## Étapes courantes de l'automatisation
Avant d'écrire les scripts de test, nous devons observer l'application testée afin d'analyser les éléments d'interface qui seront utilisés pendant le test.
Selon l'approche de test et la manière dont le scénario de test sera organisé (par exemple en actions en appliquant le test piloté par mots-clés),
nous pouvons placer un ou plusieurs éléments d'interface dans un PageModel.

Les étapes générales sont présentées ci-dessous :
![Étapes du PageModel](../images/page-model-step.png)

* `Step 1` : Identifier les éléments avec lesquels le test interagira.
* `Step 2` : Écrivez une classe héritant de PageModel et utilisant <xref:AxaFrance.WebEngine.Web.WebElementDescription> ou <xref:AxaFrance.WebEngine.MobileApp.AppElementDescription>
* `Step 3` : Instanciez des PageModels dans le script et utilisez les éléments ci-dessus pour effectuer différentes actions.

### Avantages des PageModels et des descriptions d'éléments
1. En séparant l'identification des objets du script de test lui-même, les scripts sont plus faciles à lire et à comprendre.
2. En cas de modifications non fonctionnelles de l'interface, il n'est pas nécessaire de modifier le script de test.
La mise à jour des descriptions des éléments Web suffit.
3. Chaque interaction via WelElement intègre nativement le motif `Retry`.
Il n'est pas nécessaire d'implémenter des attentes et une synchronisation dans la plupart des cas.

Enfin, vous pouvez observer la différence entre un script Selenium natif et un script basé sur WebEngine :
![Comparaison des PageModels](../images/page-model-compare.png)

