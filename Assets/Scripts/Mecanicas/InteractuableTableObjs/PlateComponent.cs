using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static ClientComponent;
using static IngredientComponent;

// Esta clase maneja la lógica del plato donde se van añadiendo los ingredientes y tal. 
// Maneja la lógica de comprobar que los ingredientes sean una receta (para cambiar su sprite)
// Tirar la comida y que se restaure el sprite del plato y la lista de ingredientes
// Dar el plato al cliente
// Añadir un ingrediente
public class PlateComponent : MonoBehaviour
{
    public RecipeBookComponent recipeBook;      // Libro de recetas
    public Transform ingredientParent;          // Lugar donde van a colocarse los sprites de los ingredientes

    public Sprite susSprite;   // sprite de "receta pocha" / quemada
    public Sprite burntSprite; // sprite de cenizas

    public List<IngredientComponent> ingredients = new List<IngredientComponent>();     // Ingredientes del plato
    private RecipeComponent currentRecipe;          // Receta actual
    private ClientComponent client;                // Cliente al que se le va a entregar el plato

    public int baseSortingOrder = 7;    // orden del plato en reposo
    public int ingredientOffset = 2;        // ingredientes por encima del plaot

    private bool hasBeenBaked = false;//para saber si un plato ha sido cocinado ya

    private bool isBeingDelivered = false;

    private TrayComponent tray;

    // Propiedades lectura
    public bool HasBeenBaked => hasBeenBaked;
    public bool IsBeingDelivered => isBeingDelivered;
    public RecipeComponent CurrentRecipe => currentRecipe;

    private void Awake()
    {
        tray = GetComponentInParent<TrayComponent>();
    }

    private void Start()
    {
        if (GameManager.Instance != null)
        {
            ingredients = new List<IngredientComponent>(GameManager.Instance.plateIngredients);
            transform.localScale = Vector3.one;
            if (GameManager.Instance.isBaked)
            {
                hasBeenBaked = true;
                currentRecipe = GameManager.Instance.bakedRecipe;
                if (GameManager.Instance.bakedSprite != null)
                    ShowSprite(GameManager.Instance.bakedSprite);
                else if (GameManager.Instance.bakedRecipe != null)
                    ShowSprite(GameManager.Instance.bakedRecipe.recipeSprite);
                else
                    ShowSprite(burntSprite);

                HidePlateSprite();
            }
            else
            {
                hasBeenBaked = false;
                RebuildPlate();   // mostrar ingredientes apilados
            }
            if (tray != null) tray.RefreshSortingOrder();
        }
    }

    // Añade un ingrediente al plato (se llama desde DragAndDrop)
    public bool AddIngredient(IngredientComponent ingredient)
    {
        // Si el plato está cocinado NO se pueden añadir más ingredientes
        if (hasBeenBaked) { return false; }
        if (GameManager.Instance != null && GameManager.Instance.isBaked) { return false; }
        if (ingredient.type == IngredientType.Flower) { return false; } // ya el plaotno acepta flores

        // No permite añadir más de una base ni una flor
        if (ingredient.type == IngredientType.Base)
        {
            if (ingredients.Exists(i => i.type == ingredient.type))//Si ya existe ese tipo de ingrediente, devuelve false y no deja  añadirlo al platp
                return false;
        }

        ingredients.Add(ingredient);// Se añade el ingrediente al plato
        RebuildPlate();// Se actualiza visualmente el plato

        GameManager.Instance.SavePlate(ingredients, false, null);   // Guarda en el Manager lo que se ha añadido por si se cambia de escena

        return true; // Se devuelve true si se ha añadido
    }

    // Este método permite actualizar visualmente el plato al añadir un ingrediente
    private void RebuildPlate()
    {
        // YA NO COMPROBAMOS RECETA
        // Primero, comprueba si los ingredientes del plato actual forman una receta llamando al método FindRecipe
        //currentRecipe = recipeBook.FindRecipe(ingredients);

        // CAMBIO: eliminamos solamente los sprites anteriores
        // Antes llamábamos a ClearPlate(), pero ese método también
        // vaciaba la lista ingredientes y se perdía la receta o algo asi
        // entonces ahora se guardan los ingredientes para darselos despues ak cliente
        for (int i = ingredientParent.childCount - 1; i >= 0; i--)// borramos las IMAGENES de los ingredientes, son borrar los ingredientes de la lista, osea borramos lo visual solo
        {
            Destroy(ingredientParent.GetChild(i).gameObject);
        }
             
        foreach (var ing in ingredients) // Se recorre toda la lista de ingredientes
        {
            Sprite spriteToShow = ing.sprite;

            if (ing.type == IngredientComponent.IngredientType.Sauce && ing.plateSprite != null)
            {
                spriteToShow = ing.plateSprite;
            }

            ShowSprite(spriteToShow); // Se llama al método para que los renderice
        }
        // Se pone los ingredientes por encima (para la pantalla del horno
        ApplySortingOrder();
        if (tray != null) tray.RefreshSortingOrder();   // Si hay bandeja, ella manda en el horno /(como no hay bandeja en el horno pues hay que separar)
    }

    // Este método se llama al hornear el plato para cambiar el sprite y que salga la recepta que se haya seguido
    public bool Bake()
    {
        // Si el plato está vacío no se puede cocinar
        if (ingredients.Count == 0) return false;

        // Se busca si los ingredientes actuales forman una receta
        currentRecipe = recipeBook.FindRecipe(ingredients);

        if (currentRecipe == null)
        {
            hasBeenBaked = true;
            GameManager.Instance.isBurnt = false;

            // Borrar ingredientes y mostrar el sprite "pocho"
            for (int i = ingredientParent.childCount - 1; i >= 0; i--)
                Destroy(ingredientParent.GetChild(i).gameObject);

            ShowSprite(susSprite);

            GameManager.Instance.bakedSprite = susSprite;
            GameManager.Instance.SavePlate(ingredients, true, null);

            return false;
        }
        GameManager.Instance.isBurnt = false;
        // Borrar sprites de ingredientes
        for (int i = ingredientParent.childCount - 1; i >= 0; i--)
            Destroy(ingredientParent.GetChild(i).gameObject);

        ShowSprite(currentRecipe.recipeSprite);

        GameManager.Instance.bakedSprite = currentRecipe.recipeSprite;
        GameManager.Instance.SavePlate(ingredients, true, currentRecipe);

        return true;
    }

    // Añade el sprite del ingrediente en el plato
    private void ShowSprite (Sprite sprite, float scale = 0.9f)
    {
        // Primero, crea un gameObject vacío para añadirle el sprite correspondiente
        GameObject go = new GameObject("sprite");               // Instancia un objeto con el sprite del ingrediente dentro del plato
        go.transform.SetParent(ingredientParent, false);        // Lo crea en la posición del plato
        var sr = go.AddComponent<SpriteRenderer>();             // Le añade al nuevo GameObject un SpriteRenderer
        sr.sprite = sprite;                             // Le asigna el sprite del ingrediente/receta                         

        // El último añadido se dibuja por delante de todos
        int index = ingredientParent.childCount - 1; // Para que aparezca siempre por encima del sprite del plato
        sr.sortingOrder = baseSortingOrder + ingredientOffset + index;

        // Segundo, lo ajustar visualmente
        go.transform.localPosition = new Vector3(0, 0.2f, -ingredients.Count * 0.1f);       // Lo ajusta un poco hacia arriba del plato
                                                                                            // Escala base del plato, consistente en todas las escenas
        float parentScale = ingredientParent.lossyScale.x;
        float worldScale = scale / Mathf.Max(parentScale, 0.0001f);
        go.transform.localScale = new Vector3(worldScale, worldScale, worldScale);
    }

    public RecipeComponent ResolveRecipe()
    {
        currentRecipe = recipeBook.FindRecipe(ingredients);
        return currentRecipe;
    }

    // Pone losi ngredientes por encima del plato
    private void ApplySortingOrder()
    {
        var plateSr = GetComponent<SpriteRenderer>();
        if (plateSr != null) plateSr.sortingOrder = baseSortingOrder;

        if (ingredientParent == null) return;

        for (int i = 0; i < ingredientParent.childCount; i++)
        {
            var sr = ingredientParent.GetChild(i).GetComponent<SpriteRenderer>();
            if (sr != null) sr.sortingOrder = baseSortingOrder + ingredientOffset + i;
        }
    }

    // Método que descarta el plato al tirarlo a la basura 
    public void ThrowAway()
    {
        ClearPlate();
        GameManager.Instance.plateIngredients.Clear();
        GameManager.Instance.isBaked = false;
        GameManager.Instance.bakedRecipe = null;
        GameManager.Instance.bakedSprite = null;
        hasBeenBaked = false;
    }

    // Metodo para limpiar el plato y el GameManager (se vacía y se limpian TODAS las variables)
    public void ClearPlateAndGameManager()
    {
        ClearPlate();                                    // vacía la lista local y sprites
        GameManager.Instance.plateIngredients.Clear();
        GameManager.Instance.isBaked = false;
        GameManager.Instance.bakedRecipe = null;
        GameManager.Instance.bakedSprite = null;
        GameManager.Instance.isBurnt = false;            // si usas el booleano
        currentRecipe = null;
        hasBeenBaked = false;
    }

    // Método que resetea el plato
    private void ClearPlate()
    {
        ingredients.Clear();    // Se vacía la lista

        // Eliminar las imágenes de los ingredientes
        for (int i = ingredientParent.childCount - 1; i >= 0; i--)
        {
            Destroy(ingredientParent.GetChild(i).gameObject);
        }

        // Reiniciar la receta actual
        currentRecipe = null;
        hasBeenBaked = false;
        RebuildPlate();
        ShowPlateSprite();   // el plato vuelve a aparecer al limpiarlo
    }

    public bool HasValidRecipe()//comprobar que la receta es valida
    {
        return ResolveRecipe() != null;
    }

    // Este método se llama cuando se falla en el minijuego, sale un sprite con cenizas en el plato
    public void Burn()
    {
        hasBeenBaked = true;
        GameManager.Instance.isBurnt = true;

        for (int i = ingredientParent.childCount - 1; i >= 0; i--)
            Destroy(ingredientParent.GetChild(i).gameObject);

        ShowSprite(burntSprite);

        // El plato quemado NO puede volver a cocinarse: vaciar ingredientes y marcar cocinado
        ingredients.Clear();
        GameManager.Instance.plateIngredients.Clear();
        GameManager.Instance.SavePlate(ingredients, true, null);
    }

    // Oculta el plato al cocinarlo para que solo salga la receta
    public void HidePlateSprite()
    {
        var sr = GetComponent<SpriteRenderer>();
        if (sr != null) sr.enabled = false;
    }

    // Vuelve a mostrar el sprite del plato
    public void ShowPlateSprite()
    {
        var sr = GetComponent<SpriteRenderer>();
        if (sr != null) sr.enabled = true;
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
