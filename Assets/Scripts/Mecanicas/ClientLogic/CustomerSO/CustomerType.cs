using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "CustomerType", menuName = "Scriptable Objects/CustomerType")]
public class CustomerType : ScriptableObject
{
    public string customerName;

    [Header("Sprites")]
    public Sprite sprite;       // aspecto normal
    public Sprite blinkSprite; // sprite de cliente con ojos cerados
    public Sprite eatSprite; // sprite de cliente comiendo
    public Sprite happySprite;           // si se entrega bien
    public Sprite angrySprite;   // si se entrega mal

    [Header("Ficha de contacto")]
    public Sprite iconMobileSprite;     // icono del movil
    public string age;
    public string height;             // altura del personaje
    [TextArea(2, 5)]
    public string description;     // descripción del personaje
    public RecipeComponent favoriteRecipe;
    public bool isSpecial;  // true si es especia

    [Header("Recetas que le hacen enfadarse")]
    public List<RecipeComponent> recipesThatAnger;

    [Header("Diálogos por receta que le enfada")]
    public List<string> angryRecipeLines;

    [Header("Reacción a ingredientes")] // Pa la cabeza
    public IngredientComponent reactionIngredient;
    public Sprite reactionSprite;

    [Header("Reacción a recetas")]
    public List<RecipeReaction> recipeReactions;

    [Header("Sprites después de la reacción")]
    public Sprite reactionBlinkSprite;
    public Sprite reactionEatSprite;
    public Sprite reactionHappySprite;
    public Sprite reactionAngrySprite;

    [Header("Propinas")]
    [Range(0f, 1f)]
    public float probabilityNoTip = 0f;
    public Vector3 spawnPosition;
    public bool givesFixedTip = false;
    public int fixedTip = 1;        // Propina de Silarid

    public bool stealsAllMoney = false;//silard roba la propina
    public int minSteal = 5;
    public int maxSteal = 15;

    // PEDIDOS: junta lo que pide el cliente con la receta (así se puede seleccionar lo que dicen los especiales al pedir)
    [Header("Pedidos")]
    public List<Preference> preferences;
    public IngredientComponent assignedFlower;      // La flor que pide

    [Header("Diálogo")]
    // Diálogos que puede decir cada personaje al hacer varias acciones
    public List<string> enterLines;      // al aparecer
    public List<string> correctLines;    // plato correcto
    public List<string> wrongLines;      // plato incorrecto
    public List<string> timeoutLines;    // se acaba el tiempo
    public List<string> wrongDeliveryLines; // Si se equivoca 3 veces

    public string GetRandomLine(List<string> lines)
    {
        if (lines == null || lines.Count == 0) return "";
        return lines[Random.Range(0, lines.Count)];
    }

    public RecipeReaction GetReactionFor(RecipeComponent recipe)
    {
        if (recipe == null || recipeReactions == null) return null;
        foreach (RecipeReaction r in recipeReactions)
        {
            if (r != null && r.recipe == recipe) return r;
        }           
        return null;
    }
}