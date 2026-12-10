using UnityEngine;
using System.Collections.Generic;
using System.Collections;

// Este método contiene la lógica de la bandeja
// AHORA YA NO ES SOLO PLATO, ES BANDEJA QUE SE LLEVA AL CLIENTE
// CONTIENE EL PLATO (RECETA) Y JARRÓN (FLOR)
public class TrayComponent : MonoBehaviour
{
    // Elementos de la bandeja
    public PlateComponent plate;
    public VaseComponent vase;

    // Mover la bandeja a la encimera
    public Transform counterPoint;      // punto de la encimera donde se queda el plato
    public float counterScale = 0.75f;
    public float eatingDuration = 2f;
    private Vector3 trayHomePos;
    private DragTray dragTray;

    // Variables para cambiar orden del sprite y qeu se vea por encima
    private SpriteRenderer[] trayRenderers;
    private Dictionary<SpriteRenderer, int> originalOrders = new Dictionary<SpriteRenderer, int>();
    private bool ordersRaised = false;
    public int baseSortingOrder = 5;
    public int raisedSortingOrder = 15;

    // Bool de si se ha entregado
    private bool isBeingDelivered = false;
    // Propiedad de lectura
    public bool IsBeingDelivered => isBeingDelivered;
    public bool IsRaised => ordersRaised;

    private void Awake()
    {
        dragTray = GetComponent<DragTray>();
        ApplySortingOrder(baseSortingOrder);
    }

    private void Start()
    {
        trayHomePos = transform.position;       // Se asigna la posición de la bandeja al inicio
    }

    // SE PASAN AQUI MÉTODOS DEL PLATE COMPONENT
    // Método que se llama al entregar el plato y qu7e comprueba si la receta está bien o mal con la que pide el cliente
    // Entrega el plato al cliente y devuelve si ha sido correcto o incorrecto el pedido
    public bool Delivery(ClientComponent client)
    {
        if (client == null) { return false; }
        if (client.spawner != null && client.spawner.IsChangingCustomer) { return false; }
        if (plate == null || plate.IsBeingDelivered) { return false; }

        // Si está quemado
        if (GameManager.Instance != null && GameManager.Instance.isBurnt)
        {
            FailDelivery(client);
            ClearAll();
            return false;
        }

        // Si los ingredietnes no forman receta valida es malo
        RecipeComponent delivered = plate.ResolveRecipe();
        if (delivered == null)
        {
            FailDelivery(client);
            ClearAll();
            return false;
        }

        // Buscar la flor añadida al plato
        IngredientComponent currentFlower = vase != null ? vase.Flower : null;

        //if (currentFlower == null && client.recipeRandomizer.WantsFlower())
        //{
           // FailDelivery(client);
            //ClearAll();
            //return false;
       // }

        // Comprobar receta y flor
        bool correct = client.ReceivePlate(delivered, currentFlower);

        // Si la receta hace enfadar al cliente, se marcha directamente
        if (client.WasAngeredByRecipe)
        {
            ClearAll();
            return false;
        }

        // Si el pedido es incorrecto, se tira directamente
        if (!correct)
        {
            FailDelivery(client);
            ClearAll();
            return false;
        }

        // Si el pedido es correcto, se mueve a la encimera
        MoveToCounter();        // Se mueve aa la encimera

        // Solo ocultar el plato si hay algo cocinado/receta que mostrar encima
        if (plate != null && plate.HasBeenBaked)
        {
            plate.HidePlateSprite();
        }

        var col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;
        isBeingDelivered = true;
        StartCoroutine(HideAfterEating());      // Se empieza la corrutina de 'comer'
        return true;
    }

    private void FailDelivery(ClientComponent client)
    {
        if (client.spawner != null) client.spawner.OnCustomerWrongDelivery();
    }

    public void ThrowAway()
    {
        if (plate != null) plate.ThrowAway();
        if (vase != null) vase.Clear();
        ClearAll();
    }

    public void ClearAll()
    {
        if (plate != null) plate.ClearPlateAndGameManager();
        if (vase != null) vase.Clear();
    }

    // Método que mueve el plato con la receta a la encimera para que el cliete se lo 'coma'
    public void MoveToCounter()
    {
        if (counterPoint == null) return;
        transform.position = counterPoint.position;
        transform.localScale = Vector3.one * counterScale;
        RaiseSortingOrder();
    }

    // Cuando termina de 'comer' desaparece el plato de la encimera
    private IEnumerator HideAfterEating()
    {
        yield return new WaitForSeconds(eatingDuration);

        // Se limpia el plato después de que se lo coma
        ClearAll();
        transform.position = trayHomePos;
        transform.localScale = Vector3.one;
        plate.ShowPlateSprite();  // Se vuelve a mostrar el plato en suposición original (vacio)
        RestoreSortingOrder();

        var col = GetComponent<Collider2D>();
        if (col != null) col.enabled = true;

        isBeingDelivered = false;
        ordersRaised = false;
        ApplySortingOrder(baseSortingOrder);
    }

    // LÓGICA PARA CAMBIAR EL SORTING ORDER DEL TRAY AL ENTREGAR PARA QUE SE VEA TODO BIEN VISUALMENTE
    // Los ingredientes de por si tienen mayor sorting order para que pasen por encima de la bandeja al colocarlos
    // Cuando el jugador pilla la bandeja para entregar, esta pasa a mayor sorting order para que no se vean los ingredientes de la encimera por encima
    // Guarda los órdenes reales al inicio
    public void ApplySortingOrder(int trayOrder)
    {
        // Bandeja
        var traySr = GetComponent<SpriteRenderer>();
        if (traySr != null) traySr.sortingOrder = trayOrder;

        // Plato
        var plateSr = plate != null ? plate.GetComponent<SpriteRenderer>() : null;
        if (plateSr != null) plateSr.sortingOrder = trayOrder + 1;

        // Ingredientes del plato
        if (plate != null && plate.ingredientParent != null)
        {
            for (int i = 0; i < plate.ingredientParent.childCount; i++)
            {
                var sr = plate.ingredientParent.GetChild(i).GetComponent<SpriteRenderer>();
                if (sr != null) sr.sortingOrder = trayOrder + 2 + i;
            }
        }

        // Jarrón
        var vaseSr = vase != null ? vase.GetComponent<SpriteRenderer>() : null;
        if (vaseSr != null) vaseSr.sortingOrder = trayOrder + 1;

        // Flor
        if (vase != null && vase.flowerParent != null)
        {
            for (int i = 0; i < vase.flowerParent.childCount; i++)
            {
                var sr = vase.flowerParent.GetChild(i).GetComponent<SpriteRenderer>();
                if (sr != null) sr.sortingOrder = trayOrder + 2 + i;
            }
        }
    }

    // Pone la bandeja y su contenido mas alto en el sorting order para que se vea bien
    public void RaiseSortingOrder()
    {
        ordersRaised = true;
        ApplySortingOrder(raisedSortingOrder);
    }

    // Devuelve su sorting order a su original
    public void RestoreSortingOrder()
    {
        if (isBeingDelivered) return;
        if (!ordersRaised) return;
        ordersRaised = false;
        ApplySortingOrder(baseSortingOrder);
    }

    public void RefreshSortingOrder()
    {
        ApplySortingOrder(ordersRaised ? raisedSortingOrder : baseSortingOrder);
    }

    // Llamado cuando el plato o el jarrón reciben el click
    public void BeginDragFromChild() 
    {
        RaiseSortingOrder();
        if (dragTray != null) { dragTray.StartDrag(); }
    }
    public void DragFromChild() { if (dragTray != null) dragTray.DragToMouse(); }
    public void EndDragFromChild() 
    { 
        if (dragTray != null) { dragTray.EndDrag(); }
        RestoreSortingOrder();
    }
}