using UnityEngine;

// EL CLIENTE PIDE UN PLATO Y UNA FLOR :)
public class ClientComponent : MonoBehaviour
{
    public RecipeRandomizer recipeRandomizer;
    public CustomerSpawner spawner;
    public GameObject specialSparks;

    public SpriteRenderer sr;
    private Sprite normalSprite;
    private ClientBlink blink;
    private SpriteShake shake;

    private void Awake()
    {
        blink = GetComponent<ClientBlink>();
        shake = GetComponent<SpriteShake>();
    }

    private void Start()
    {
        if (spawner == null) { spawner = FindObjectOfType<CustomerSpawner>(); }
        
        if (specialSparks != null)
        {
            bool isSpecial = recipeRandomizer != null &&
                             recipeRandomizer.customerType != null &&
                             recipeRandomizer.customerType.isSpecial;

            specialSparks.SetActive(isSpecial);
        }
    }

    public bool ReceivePlate(RecipeComponent deliveredRecipe, IngredientComponent deliveredFlower)
    {
        // Comprobamos que existe una receta entregada
        if (deliveredRecipe == null)
            return false;
        
        // Comprobamos que hay una flor SOLO si el cliente la pide
        if (deliveredFlower == null && recipeRandomizer != null && recipeRandomizer.WantsFlower())
            return false;

        // Comprobamos que existe una receta pedida
        if (recipeRandomizer == null || recipeRandomizer.requestedRecipe == null)
            return false;

        // Comprueba el pedido y cambia el texto del bocadillo
        bool correctOrder = recipeRandomizer.CheckRecipe(deliveredRecipe, deliveredFlower);

        if (correctOrder)
        {
            if (spawner != null)
            {
                spawner.OnCustomerServed();
            }

            return true;
        }
        else
        {
            return false;
        }
    }

    // Este método cambia al sprite de Comer del CustomerType
    public void SetEating(bool eating)
    {
        if (sr == null) { return; }

        var type = recipeRandomizer != null ? recipeRandomizer.customerType : null;
        if (type == null) { return; }

        if (eating && type.eatSprite != null)
        {
            // Se para el pestañeo para que no haya cambios a ese sprite
            if (blink != null) { blink.SetPaused(true); }
            sr.sprite = type.eatSprite; // Se cambia al sprite compiendo
            if (shake != null) { shake.Shake(); }
        }
        else
        {
            if (blink != null)  // Si blink está asignado
            {
                // Se reactiva el blink
                blink.SetPaused(false);
                // Se llama a este metodo para que se active directamente y se sobreponga
                blink.ForceOpen();
            }
            else if (type.sprite != null)
            {
                sr.sprite = type.sprite;    // Se pone el sprite normal
            }
            // Se aplica la vibración
            if (shake != null) { shake.Shake(); }
        }
    }

    // Este método cambia al sprite feliz tras entregar el pedido correcto
    public void ShowHappy()
    {
        if (sr == null) { return; }
        var type = recipeRandomizer != null ? recipeRandomizer.customerType : null;
        if (type == null || type.happySprite == null) { return; }

        if (blink != null) { blink.SetPaused(true); }
        sr.sprite = type.happySprite;
        if (shake != null) { shake.Shake(); }

        
    }

    public void ShowAngry()
    {
        if (sr == null) { return; }
        var type = recipeRandomizer != null ? recipeRandomizer.customerType : null;
        if (type == null || type.angrySprite == null) { return; }

        if (blink != null) { blink.SetPaused(true); }
        sr.sprite = type.angrySprite;
        if (shake != null) { shake.Shake(); }
    }

    // Vuelve al sprite normal y reactiva el blink
    public void RestoreNormalSprite()
    {
        if (sr == null) { return; }
        var type = recipeRandomizer != null ? recipeRandomizer.customerType : null;

        if (blink != null)
        {
            blink.SetPaused(false);
            blink.ForceOpen();
            if(type != null && type.sprite != null) { sr.sprite = type.sprite; }
        }
        else if (type != null && type.sprite != null)
        {
            sr.sprite = type.sprite;
        }

        if (shake != null) { shake.Shake(); }
    }
}

