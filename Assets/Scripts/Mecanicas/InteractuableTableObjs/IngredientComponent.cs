using UnityEngine;

// Esta clase maneja las propeidades de los ingredientes
[CreateAssetMenu(fileName = "IngredientComponent", menuName = "Scriptable Objects/IngredientComponent")]
public class IngredientComponent : ScriptableObject
{
    [Header("DATA")]
    public int id;              // Identificador para comprobar la receta   
    public string name;         // Nombre del ingrediente
    public IngredientType type;     // Indicador del tipo de ingrediente 
    public bool cooked = false;         // Bool que indica si un ingrediente ha sido cocinado
    public string bookName;  // Nombre de plantas que apareceen el libro

    [Header("SPRITES")]
    public Sprite sprite;       // Sprite de cada ingrediente
    public Sprite plateSprite;  // Sprite que aparece en el plato
    public Sprite bookSprite;   // Sprite que aparece en el libro
    public Sprite nameSprite;

    [TextArea(3, 6)]
    public string flowerDescription;

    // Enumerador de los distintos tipos de ingrediente
    public enum IngredientType
    {
        Base,
        Sauce,
        Topping,
        Flower
    }

    // Constructor
    public IngredientComponent(int _id, string _name, IngredientType _type, bool _cooked)
    {
        id = _id;
        name = _name;
        type = _type;
        cooked = _cooked;
    }
}
