
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

// Esta clase permite arrastrar los ingredientes al plato para ir añadiendolos
public class DragIngredient : Draggable
{
    public IngredientComponent ingredientData;
    public GameObject lockedCover;
    public GameObject lockedContainer;

    private SFXComponent sfx;

    protected override void Start()
    {
        base.Start();

        // Obtenemos el componente de sonido del ingrediente
        sfx = GetComponent<SFXComponent>();

        bool unlocked = GameManager.Instance == null || GameManager.Instance.IsIngredientUnlocked(ingredientData);

        GetComponent<SpriteRenderer>().enabled = unlocked;
        GetComponent<Collider2D>().enabled = unlocked;

        if (lockedCover != null)
            lockedCover.SetActive(!unlocked);

        if (lockedContainer != null)
            lockedContainer.SetActive(unlocked);
    }

    // Método que se ejecuta cuando se suelta el ingrediente
    protected override void OnDrop()
    {
        Vector3 p = GetMouseWorldPosAtZ(-0.1f);
        Collider2D[] hits = Physics2D.OverlapPointAll(p, Physics2D.AllLayers);

        foreach (var h in hits)
        {
            if (ingredientData.type == IngredientComponent.IngredientType.Flower)
            {
                var vase = h.GetComponentInParent<VaseComponent>();

                if (vase != null && vase.AddFlower(ingredientData))
                {
                    if (sfx != null)
                        sfx.PlaySfxSound();

                    ReturnToOrigin();
                    return;
                }
            }
            else
            {
                var plate = h.GetComponentInParent<PlateComponent>();

                if (plate != null && plate.AddIngredient(ingredientData))
                {
                    if (sfx != null)
                        sfx.PlaySfxSound();

                    ReturnToOrigin();
                    return; 
                }
            }
        }

        ReturnToOrigin();
    }
}
