using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using static RecipeBookComponent;

//LA idea de esto es que el cliente pida una receta aleatoria de la lista de recetas disponibles, y
//luego el jugador tenga que entregar esa receta al cliente. 
//Tambien que en el tesxtbox de al lado salga el nombre de la receta que el cliente pide,
//y que si el jugador entrega la receta correcta, el cliente se vaya feliz, y si no, se vaya enfadao.

public class RecipeRandomizer : MonoBehaviour
{
    public RecipeBookComponent recipeBook;
    public GameObject balloon;
    public TextMeshProUGUI recipeText;
    public TextMeshProUGUI clientName;

    public CustomerType customerType;

    // Flores que pueden pedir los clientes
    public List<IngredientComponent> availableFlowers = new List<IngredientComponent>();

    // PEDIDO ACTUAL:
    public RecipeComponent requestedRecipe;
    public IngredientComponent requestedFlower;

    private bool orderCompleted = false;
    public bool OrderCompleted => orderCompleted;

    public string orderText;       // Guarda el texto de pedido

    // DIA DE NAVIDAD
    private bool isChristmas;
    private List<RecipeComponent> christmasRecipes;

    private void Start()
    {
        if (customerType != null && clientName != null) { clientName.text = customerType.customerName; }

        // Es navidad?
        Christmas christmas = FindObjectOfType<Christmas>();

        if (christmas != null && GameManager.Instance != null)
        {
            isChristmas = GameManager.Instance.currentDay == christmas.christmasDay;
            christmasRecipes = christmas.christmasRecipes;
        }

        if (requestedRecipe != null && !string.IsNullOrEmpty(orderText) && IsRecipeAllowedToday(requestedRecipe)) 
        { 
            DisplayOrder(); 
            return; 
        }

        if (GameManager.Instance != null && GameManager.Instance.requestedRecipe != null &&
            IsRecipeAllowedToday(GameManager.Instance.requestedRecipe))
        {
            // Carga los datos del pedido entre escenas para que no se pierdan
            RestoreOrder( GameManager.Instance.requestedRecipe, GameManager.Instance.requestedFlower, GameManager.Instance.orderText);
        }
        else
        {
            // Si es un cliente nuevo, genera una receta aleatoria
            GenerateRandomRecipe();
        }
    }

    // Restaura un pedido guardado (receta, flor y texto) y lo muestra
    public void RestoreOrder(RecipeComponent recipe, IngredientComponent flower, string text)
    {
        requestedRecipe = recipe;
        requestedFlower = flower;

        // Si por lo que sea el texto llegó vacío, se reconstruye
        orderText = !string.IsNullOrEmpty(text) ? text : BuildOrderText(recipe, flower);

        orderCompleted = false;
        DisplayOrder();
    }

    // Escoge una receta aleatoria del libro de recetas
    public void GenerateRandomRecipe()
    {
        if (customerType == null)  return; 

        if (customerType.preferences == null || customerType.preferences.Count == 0) return; 

        if (availableFlowers == null || availableFlowers.Count == 0) return;

        // Elegir UNA preferencia al azar (normal y especial usan lo mismo) (comrobra q esta desbloqeuada)
        //Preference chosen = customerType.preferences[Random.Range(0, customerType.preferences.Count)];
        List<Preference> availablePreferences = new List<Preference>();

        foreach (Preference preference in customerType.preferences)
        {
            if (preference.preferenceRecipe == null) continue;

            if (GameManager.Instance != null && !GameManager.Instance.IsRecipeUnlocked(preference.preferenceRecipe))
                continue;

            bool isChristmasRecipe = christmasRecipes != null && christmasRecipes.Contains(preference.preferenceRecipe);

            if (!IsRecipeAllowedToday(preference.preferenceRecipe))
                continue;


            availablePreferences.Add(preference);
        }

        if (availablePreferences.Count == 0) return;

        Preference chosen = availablePreferences[Random.Range(0, availablePreferences.Count)];
        requestedRecipe = chosen.preferenceRecipe;

        // Elegir la flor atribuida a cada cliente
        if (customerType.assignedFlower != null){ requestedFlower = customerType.assignedFlower; }
        else { requestedFlower = null; }   // este cliente no pide flor (p. ej. Santiago)

        // Construir el texto del pedido
        if (customerType.isSpecial) { orderText = chosen.preferenceText; }   // Los especiales solo dicen su preferencia
        else { orderText = chosen.preferenceText + requestedRecipe.name; }   // Los normales dicen el nombre de la receta

        // Añadir la flor si el cliente tiene una asignada
        if (requestedFlower != null) { orderText += " y " + requestedFlower.name; }
            
        // Se guarda la selección en el GameManager para que persista entre escenas
        if (GameManager.Instance != null)
        {
            GameManager.Instance.requestedRecipe = requestedRecipe;
            GameManager.Instance.requestedFlower = requestedFlower;
            GameManager.Instance.orderText = orderText;
        }

        // Mostrar el pedido
        DisplayOrder();
        orderCompleted = false;
    }

    private bool IsRecipeAllowedToday(RecipeComponent recipe)
    {
        if (recipe == null)
            return false;

        bool isChristmasRecipe = christmasRecipes != null && christmasRecipes.Contains(recipe);

        if (isChristmas)
            return isChristmasRecipe;

        return true;
    }

    private string BuildOrderText(RecipeComponent recipe, IngredientComponent flower, Preference chosen = null)
    {
        if (recipe == null) return "";

        string text;

        if (customerType != null && customerType.isSpecial)
        {
            text = chosen != null ? chosen.preferenceText : "";
        }
        else
        {
            string prefix = chosen != null ? chosen.preferenceText : "";
            text = prefix + recipe.name;
        }

        if (flower != null) { text += " y " + flower.name; }

        return text;
    }

    private void DisplayOrder()
    {
        if (recipeText != null) {recipeText.text = orderText; }
      //  if (balloon != null) {balloon.SetActive(true); }
}

    // Comprueba la receta entregada
    public bool CheckRecipe(RecipeComponent deliveredRecipe, IngredientComponent deliveredFlower)
    {
        if (orderCompleted) return false;

        bool correctRecipe = deliveredRecipe.name == requestedRecipe.name;

        // Se comprueba si hay flor (hay clientes que no tienen flor atribuida)
        bool correctFlower = (requestedFlower == null) ? deliveredFlower == null : (deliveredFlower != null && deliveredFlower == requestedFlower);

        // Si es correcto, se marca como true pero no el cliente no dice nada de momento
        if (correctRecipe && correctFlower)
        {
            orderCompleted = true;
            return true;
        }
        // Equivocado: muestra "mal" y luego vuelve al pedido
        if (recipeText != null)
        {
            recipeText.text = customerType.GetRandomLine(customerType.wrongLines);
            StartCoroutine(RestoreOrderText());
        }

        return false;
    }

    // Al mostrar el texto correcto hayq ue esperar varios segundos, por eso se separa
    public void ShowCorrectOrder()
    {
        if (recipeText != null)
            recipeText.text = customerType.GetRandomLine(customerType.correctLines);
    }

    public void OnWrongPlate()
    {
        if (recipeText != null)
        {
            recipeText.text = customerType.GetRandomLine(customerType.wrongLines);
            StartCoroutine(RestoreOrderText());
        }
    }

    public void ShowWrongTooMany()
    {
        StopAllCoroutines();   // cancela RestoreOrderText

        if (recipeText != null && customerType != null &&
            customerType.wrongDeliveryLines != null &&
            customerType.wrongDeliveryLines.Count > 0)
        {
            recipeText.text = customerType.wrongDeliveryLines[Random.Range(0, customerType.wrongDeliveryLines.Count)];
        }
        else if (recipeText != null)
        {
            recipeText.text = "Que tardón... Me piro";
        }
    }

    // Indica si el cliente ha pedido flor
    public bool WantsFlower()
    {
        return requestedFlower != null;
    }

    public void CancelRestore()
    {
        StopAllCoroutines();   // cancela RestoreOrderText
    }

    private IEnumerator RestoreOrderText()
    {
        yield return new WaitForSeconds(2f);   // 2 segundos mostrando "mal"

        if (string.IsNullOrEmpty(orderText)) { yield break; }

        if (!orderCompleted && recipeText != null)
            recipeText.text = orderText;
    }

    public void ShowAngryRecipe()
    {
        StopAllCoroutines();

        if (recipeText != null && customerType != null &&
            customerType.angryRecipeLines != null &&
            customerType.angryRecipeLines.Count > 0)
        {
            recipeText.text = customerType.GetRandomLine(customerType.angryRecipeLines);
        }
        else if (recipeText != null)
        {
            recipeText.text = "¡Qué asco!";
        }
    }
}
