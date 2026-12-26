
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

        if (GameManager.Instance != null && GameManager.Instance.headDelivered)
        {
            MissionManager mission = FindObjectOfType<MissionManager>();

            if (mission != null && ingredientData == mission.headIngredient)
            {
                gameObject.SetActive(false);
                return;
            }
        }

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

        bool placed = false;

        foreach (var h in hits)
        {
            var client = h.GetComponentInParent<ClientComponent>();

            if (client != null && client.TryReactToIngredient(ingredientData))
            {
                if (sfx != null)
                    sfx.PlaySfxSound();

                MissionManager mission = FindObjectOfType<MissionManager>();

                if (mission != null && ingredientData == mission.headIngredient && client.CustomerType == mission.firstMissionCustomer)
                {
                    mission.OnHeadDelivered();
                    Destroy(gameObject);
                    placed = true;
                    break;
                }

                placed = true;
                break;
            }

            if (ingredientData.type == IngredientComponent.IngredientType.Flower)
            {
                var vase = h.GetComponentInParent<VaseComponent>();
                if (vase != null && vase.AddFlower(ingredientData))
                {
                    if (sfx != null)
                        sfx.PlaySfxSound();

                    placed = true;
                    break;
                }
            }
            else
            {
                var plate = h.GetComponentInParent<PlateComponent>();

                if (plate != null && plate.AddIngredient(ingredientData))
                {
                    if (sfx != null)
                        sfx.PlaySfxSound();

                    placed = true;
                    break;
                }
            }
        }

        ReturnToOrigin();

        // Restaura la bandeja en cualquier caso
        var tray = FindTrayFromHits(hits);
        if (tray != null) tray.RefreshSortingOrder();
    }

    private TrayComponent FindTrayFromHits(Collider2D[] hits)
    {
        foreach (var h in hits)
        {
            var tray = h.GetComponentInParent<TrayComponent>();
            if (tray != null) return tray;
        }
        return null;
    }
}
