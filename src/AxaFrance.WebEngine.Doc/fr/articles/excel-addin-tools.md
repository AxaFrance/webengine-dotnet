# Outils intégrés dans le complément Excel
## Génération de code
Cette fonction génère le code de la liste des paramètres en C# et en Java, à partir des données de la feuille `PARAMS`. Elle vous permet d'utiliser le nom de la propriété plutôt qu'une `string` pour les données de test.
Le code est copié dans le presse-papiers ; collez-le dans votre IDE pour mettre à jour la définition de la classe.

Ainsi, avec le fichier Excel d'exemple de données de test, le code de la classe `ParameterList` est généré comme suit. Vous pouvez coller ce code dans vos données et l'utiliser dans vos scripts de test.
Dans un script de test, vous pouvez appeler `ParameterList.LASTNAME` pour faire référence au nom du paramètre ou `GetParameter(ParameterList.LASTNAME)` pour obtenir sa valeur.

> [!TIP]
> L'utilisation de la classe ParameterList plutôt que de paramètres stockés dans des `string`
> permet d'éviter les erreurs de frappe et contribue à la maintenabilité du projet de test.

# [.NET](#tab/netcore)
```C#
public static class ParameterList {

	///<Summary>Parameter: Le nom de cas de test. Il doit être unique dans chaque test suite (dont une feuille Excel) </Summary>
	public static string TESTCASE {get; } = "TESTCASE";

	///<Summary>Parameter: Workflow of the current test case, decides which script will be used to test current scenario. SIMPLE for basic named based search, ADVANCED for multiple filter based search </Summary>
	public static string WORKFLOW {get; } = "WORKFLOW";

	///<Summary>Parameter: The test Environment. Possible values: DEV, TEST, STAGING </Summary>
	public static string ENVIRONMENT {get; } = "ENVIRONMENT";

	///<Summary>Parameter: Search_a_user </Summary>
	public static string Search_a_user {get; } = "Search_a_user";

	///<Summary>Parameter: Last name of the person, used in SIMPLE MODE </Summary>
	public static string LASTNAME {get; } = "LASTNAME";

	///<Summary>Parameter: First name of the person, used in SIMPLE MODE </Summary>
	public static string FIRSTNAME {get; } = "FIRSTNAME";

	///<Summary>Parameter: Agent Number, used in ADVANCED search mode </Summary>
	public static string AGENT_NO {get; } = "AGENT_NO";

	///<Summary>Parameter: Verifications </Summary>
	public static string Verifications {get; } = "Verifications";

	///<Summary>Parameter: Y/N, if the test script will click on "See Details" and check expected values </Summary>
	public static string SEE_DETAILS {get; } = "SEE_DETAILS";

	///<Summary>Parameter: Verify the company field in search result, empty value = ignore the check. </Summary>
	public static string COMPANY {get; } = "COMPANY";

	///<Summary>Parameter: Verify the email field in search result, empty value = ignore the check. </Summary>
	public static string EMAIL {get; } = "EMAIL";

	///<Summary>Parameter: Verify the phone number in search result. </Summary>
	public static string TELEPHONE {get; } = "TELEPHONE";

	///<Summary>Parameter: Verify the city name in search result. </Summary>
	public static string CITY {get; } = "CITY";

}
```
# [Java](#tab/java)
```java
public class ParameterList {
	/** Parameter: Le nom de cas de test. Il doit être unique dans chaque test suite (dont une feuille Excel) */
	public static final String TESTCASE = "TESTCASE";

	/** Parameter: Workflow of the current test case, decides which script will be used to test current scenario. SIMPLE for basic named based search, ADVANCED for multiple-filter based search */
	public static final String WORKFLOW = "WORKFLOW";

	/** Parameter: The test Environment. Possible values: DEV, TEST, STAGING */
	public static final String ENVIRONMENT = "ENVIRONMENT";

	/** Parameter: Search_a_user */
	public static final String Search_a_user = "Search_a_user";

	/** Parameter: Last name of the person, used in SIMPLE MODE */
	public static final String LASTNAME = "LASTNAME";

	/** Parameter: First name of the person, used in SIMPLE MODE */
	public static final String FIRSTNAME = "FIRSTNAME";

	/** Parameter: Agent Number, used in ADVANCED search mode */
	public static final String AGENT_NO = "AGENT_NO";

	/** Parameter: Verifications */
	public static final String Verifications = "Verifications";

	/** Parameter: Y/N, if the test script will click on "See Details" and check expected values */
	public static final String SEE_DETAILS = "SEE_DETAILS";

	/** Parameter: Verify the company field in search result, empty value = ignore the check. */
	public static final String COMPANY = "COMPANY";

	/** Parameter: Verify the email field in search result, empty value = ignore the check. */
	public static final String EMAIL = "EMAIL";

	/** Parameter: Verify the phone number in search result. */
	public static final String TELEPHONE = "TELEPHONE";

	/** Parameter: Verify the city name in search result. */
	public static final String CITY = "CITY";

}
```
***

## Vérification des données de test
L'outil de vérification des données de test compare les paramètres de données de test utilisés dans votre classeur actuel avec ceux de la feuille PARAM.

Si vous utilisez un paramètre non référencé, ou un paramètre enregistré dans la feuille PARAM mais absent de vos données de test, l'outil vous avertit de cette incohérence.

Cet outil est utile lorsque vous avez plusieurs feuilles et que vous devez ajouter, supprimer ou renommer des paramètres au fil de l'évolution des tests automatisés.

## Synchronisation des données de test
L'outil de synchronisation des données de test (ou fusion de données) est similaire à la vérification des données de test, mais ajoute automatiquement les paramètres manquants à votre feuille de données actuelle.

Il est utile lorsque vous avez ajouté des paramètres dans la feuille PARAM et que vous souhaitez les ajouter à la feuille de données de test.
