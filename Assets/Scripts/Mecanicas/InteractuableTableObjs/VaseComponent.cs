using UnityEngine;

// Clase que contiene la lógica del jarrón
// AHORA SE SEPARA DEL PLATO: LA FLOR VA APARTE
public class VaseComponent : MonoBehaviour
{
    public Transform flowerParent;      // Donde se coloca la flor
    public float flowerScale = 0.9f;    // Escala

    private IngredientComponent flower;     // LA flor

    private TrayComponent tray;

    // Propiedades de lectura
    public IngredientComponent Flower => flower;
    public bool HasFlower => flower != null;

    private void Awake()
    {
        tray = GetComponentInParent<TrayComponent>();
    }


    private void Start()
    {
        if (GameManager.Instance != null && GameManager.Instance.vaseFlower != null)
        {
            flower = GameManager.Instance.vaseFlower;
            Rebuild();
        }
        if (tray != null) tray.RefreshSortingOrder();
    }

    // Añade la flor al jarrón si no hay previamente una puesta, devuelve si se ha podido añadir o no
    public bool AddFlower(IngredientComponent ing)
    {
        if (ing == null || ing.type != IngredientComponent.IngredientType.Flower) { return false; }    // Si es otro tipo de ingrediente, no se hace nada
        if (flower == ing) { return false; }  // si es la misma flor, no se hace nada

        flower = ing;
        Rebuild();          // Se reconstruye visuyalmente

        if (GameManager.Instance != null) { GameManager.Instance.vaseFlower = ing; }

        return true;
    }

    // Se reconstruyevisualmente el jarronm par que aparezfca la flor
    private void Rebuild()
    {
        for (int i = flowerParent.childCount - 1; i >= 0; i--)
        { 
            Destroy(flowerParent.GetChild(i).gameObject);
        }

        if (flower == null) return;

        GameObject go = new GameObject("flower");
        go.transform.SetParent(flowerParent, false);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = flower.sprite;
      //  sr.sortingOrder = 3;

        float parentScale = flowerParent.lossyScale.x;
        float worldScale = flowerScale / Mathf.Max(parentScale, 0.0001f);
        go.transform.localScale = Vector3.one * worldScale;
    }

    // Se limpia la flor
    public void Clear()
    {
        flower = null;
        if (GameManager.Instance != null) { GameManager.Instance.vaseFlower = null; }
        Rebuild();
    }

    private void OnMouseDown()
    {
        if (tray != null) tray.BeginDragFromChild();
    }

    private void OnMouseDrag()
    {
        if (tray != null) tray.DragFromChild();
    }

    private void OnMouseUp()
    {
        if (tray != null) tray.EndDragFromChild();
    }
}
