using UnityEngine;
using UnityEngine.InputSystem.LowLevel;


// Esta clase permite arrastrar los ingredientes al plato para ir añadiendolos
public class DragIngredient : Draggable
{
    public IngredientComponent ingredientData;  // Info del ScriptableObject
    public GameObject lockedCover;
    public GameObject lockedContainer;

    protected override void Start()
    {
        base.Start();           // Se ejecuta el método Start de Draggable (por si acaso)

        bool unlocked = GameManager.Instance == null || GameManager.Instance.IsIngredientUnlocked(ingredientData);

        GetComponent<SpriteRenderer>().enabled = unlocked;
        GetComponent<Collider2D>().enabled = unlocked;

        if (lockedCover != null)
            lockedCover.SetActive(!unlocked);

        if (lockedContainer != null)
            lockedContainer.SetActive(unlocked);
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
