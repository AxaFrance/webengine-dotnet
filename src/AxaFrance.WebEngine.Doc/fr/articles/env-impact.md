# Mesurer l'impact environnemental au cours du parcours utilisateur

Avec le framework WebEngine, vous pouvez facilement tracer l'utilisation des ressources et les communications réseau entre votre application Web et le serveur Web. Cette fonctionnalité est utile pour mesurer l'impact environnemental de votre application et son évolution au fil du temps.

Sous le capot, le framework WebEngine utilise la fonctionnalité bidirectionnelle (Bi-Directional) de Selenium pour intercepter les informations sur les communications réseau et l'utilisation des ressources. Toutefois, lorsque vous utilisez le framework WebEngine, vous n'avez pas à vous soucier des détails techniques : il vous suffit d'activer la fonctionnalité et d'utiliser l'API fournie pour obtenir les informations dont vous avez besoin.


## Comment activer le suivi de l'utilisation des ressources ?
### Avec l'approche Gherkin
Avec Gherkin, vous devez activer la surveillance du trafic AVANT la première action sur l'application cible et arrêter la surveillance après la dernière action.

> [!NOTE]
> Les pages Web peuvent mettre du temps à charger les documents HTML et les ressources (telles que les images et les scripts) demandées par le HTML et les XHR.
> Veuillez attendre la fin de toutes les interactions utilisateur avant d'arrêter la surveillance du trafic,
> sinon, le rapport de surveillance pourrait contenir des éléments manquants.

Pour démarrer la surveillance, vous devez exécuter le code suivant

```csharp
var usageReport = BrowserFactory.StartMonitoring(driver);
```
Après toutes les interactions utilisateur, utilisez le code suivant pour arrêter la surveillance
```csharp
usageReport.StopMonitoring();
```

#### Joindre le résultat de la surveillance au rapport de test
En supposant que vous disposiez d'une instance de TestCaseReport nommée `tcReport`, le code suivant la joindra au rapport de test.
```csharp
tcReport.Attach(usageReport, "ResourceUsage");
```


### Avec l'approche keyword-driven
Le suivi de l'utilisation des ressources est activé au niveau du cas de test. L'indicateur est défini au niveau de <xref:AxaFrance.WebEngine.Web.TestCaseWeb.MeasureResourceUsage>. Lorsque l'indicateur est activé avant l'exécution du test, le framework démarre un intercepteur réseau et enregistre dans le rapport les informations sur tout le trafic entrant et sortant.

Pour activer la fonctionnalité, deux méthodes s'offrent à vous :

  * Définissez la propriété `MeasureResourceUsage` de <xref:AxaFrance.WebEngine.Web.TestCaseWeb> sur true dans votre code.
    
```csharp
public class MyTestCase : TestCaseWeb
{
    public MyTestCase() {            
        // Define Test steps 
        TestSteps = new TestStep[] {
            new TestStep{ Action = nameof(Login)},
            new TestStep{ Action = nameof(SearchProspect)},
            new TestStep{ Action = nameof(Underwriting)},
        };

        // ** Activate resource usage tracing **
        MeasureResourceUsage = true;
    }
}
```

  * Fournissez un paramètre de test nommé `ResourceUsage` et définissez-le sur True dans vos données de test.
Par exemple, vous pouvez fournir le paramètre via les données de test Excel sur les cas de test que vous souhaitez activer. 
![Resource Usage](../images/resource-usage.png)


## Comment les résultats sont-ils affichés ?

Lorsque le suivi de l'utilisation des ressources est activé, le framework enregistre les données brutes correspondantes dans le rapport. Le rapport sera analysé et visualisé dans Report Viewer :

![Resource Usage Report](../images/resource-usage-report.png)

Le rapport affichera les informations suivantes :

  * En haut à gauche, la taille des réponses (en octets) classées par type : police, script, CSS et le document HTML lui-même.
  * En haut à droite, le nombre de réponses classées par code HTTP : 200, 404, 500, etc., ce qui permet d'éliminer facilement les liens morts (404) dans votre application.
  * En bas, la liste détaillée de chaque requête HTTP initiée par le navigateur ou par XHR, fournissant des précisions pour vous aider à optimiser.
