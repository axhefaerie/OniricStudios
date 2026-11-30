using UnityEngine;
using UnityEngine.InputSystem.LowLevel;


// Esta clase permite arrastrar los ingredientes al plato para ir añadiendolos
public class DragIngredient : Draggable
{
    public IngredientComponent ingredientData;  // Info del ScriptableObject
 
    protected override void Start()
    {
        base.Start();           // Se ejecuta el método Start de Draggable (por si acaso)
        GetComponent<SpriteRenderer>().sprite = ingredientData.sprite;     // Coge el sprite del ScriptableObject (del ingrediente)
    }

    // Método que se ejecuta cuando se suelta el ratón al estar moviendo un ingrediente
    protected override void OnDrop()
    {

        Vector3 p = GetMouseWorldPosAtZ(-0.1f);   // Z del plato y del jarrón
        Collider2D[] hits = Physics2D.OverlapPointAll(p, Physics2D.AllLayers);
        foreach (var h in hits)
        {
            if (ingredientData.type == IngredientComponent.IngredientType.Flower)
            {
                var vase = h.GetComponentInParent<VaseComponent>();
                if (vase != null && vase.AddFlower(ingredientData)) { ReturnToOrigin(); return; }
            }
            else
            {
                var plate = h.GetComponentInParent<PlateComponent>();
                if (plate != null && plate.AddIngredient(ingredientData)) { ReturnToOrigin(); return; }
            }
        }
        ReturnToOrigin();
    }
}
