using UnityEngine;

// EL CLIENTE PIDE UN PLATO Y UNA FLOR :)
public class ClientComponent : MonoBehaviour
{
    public RecipeRandomizer recipeRandomizer;
    public CustomerSpawner spawner;
    public GameObject specialSparks;
    private RecipeReaction activeReaction;

    public bool WasAngeredByRecipe { get; private set; }

    public SpriteRenderer sr;
    //private Sprite normalSprite;
    private ClientBlink blink;
    private SpriteShake shake;

    private CustomerType Type => recipeRandomizer != null ? recipeRandomizer.customerType : null;

    public CustomerType CustomerType => Type;

    private bool IsTransformed =>
        Type != null &&
        GameManager.Instance != null &&
        GameManager.Instance.IsCustomerTransformed(Type);

    public Sprite GetNormalSprite()
    {
        if (Type == null) return null;
        return IsTransformed && Type.reactionSprite != null
            ? Type.reactionSprite : Type.sprite;
    }

    public Sprite GetBlinkSprite()
    {
        if (Type == null) return null;
        return IsTransformed && Type.reactionBlinkSprite != null
            ? Type.reactionBlinkSprite : Type.blinkSprite;
    }

    private Sprite GetEatSprite()
    {
        if (Type == null) return null;
        if (activeReaction != null && activeReaction.eatSprite != null)
        {
            return activeReaction.eatSprite;
        }           
        return IsTransformed && Type.reactionEatSprite != null
            ? Type.reactionEatSprite : Type.eatSprite;
    }

    private Sprite GetHappySprite()
    {
        if (Type == null) return null;
        if (activeReaction != null && activeReaction.happySprite != null)
        {
            return activeReaction.happySprite;
        } 
        return IsTransformed && Type.reactionHappySprite != null
            ? Type.reactionHappySprite : Type.happySprite;
    }

    private Sprite GetAngrySprite()
    {
        if (Type == null) return null;
        if (activeReaction != null && activeReaction.angrySprite != null)
        {
            return activeReaction.angrySprite;
        }
        return IsTransformed && Type.reactionAngrySprite != null
            ? Type.reactionAngrySprite : Type.angrySprite;
    }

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

        UpdateBlinkSprites();

        if (sr != null && GetNormalSprite() != null)
            sr.sprite = GetNormalSprite();
    }

    private void UpdateBlinkSprites()
    {
        if (blink != null)
            blink.SetSprites(GetNormalSprite(), GetBlinkSprite());
    }

    public bool ReceivePlate(RecipeComponent deliveredRecipe, IngredientComponent deliveredFlower)
    {
        WasAngeredByRecipe = false;

        // Comprobamos que existe una receta entregada
        if (deliveredRecipe == null)
            return false;

        CustomerType type = recipeRandomizer != null ? recipeRandomizer.customerType : null;

        // Comprobar si esta receta hace enfadar al cliente
        if (type != null &&
            type.recipesThatAnger != null &&
            type.recipesThatAnger.Contains(deliveredRecipe))
        {
            WasAngeredByRecipe = true;

            if (spawner != null)
                spawner.OnCustomerAngeredByRecipe();

            return false;
        }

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

        if (eating)
        {
            Sprite eatSprite = GetEatSprite();

            if (eatSprite != null)
            {
                if (blink != null) blink.SetPaused(true); // Se para el pestañeo para que no haya cambios a ese sprite
                sr.sprite = eatSprite; // Se cambia al sprite compiendo
            }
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
            else //if (type.sprite != null)
            {
                sr.sprite = GetNormalSprite();    // Se pone el sprite normal
            }
            // Se aplica la vibración
            if (shake != null) { shake.Shake(); }
        }
    }

    public void ShowReaction(RecipeReaction reaction)
    {
        if (sr == null || Type == null) return;

        activeReaction = reaction;

        Sprite happy = GetHappySprite();
        if (happy == null) return;

        if (blink != null) blink.SetPaused(true);
        sr.sprite = happy;

        if (shake != null) shake.Shake();
    }

    // Este método cambia al sprite feliz tras entregar el pedido correcto
    public void ShowHappy()
    {
        if (sr == null || Type == null) { return; }

        Sprite happySprite = GetHappySprite();
        if (happySprite == null) return;

        //var type = recipeRandomizer != null ? recipeRandomizer.customerType : null;
        //if (type == null || type.happySprite == null) { return; }

        if (blink != null) { blink.SetPaused(true); }
        sr.sprite = happySprite;

        if (shake != null) { shake.Shake(); }     
    }

    public void ShowAngry()
    {
        if (sr == null || Type == null) { return; }

        Sprite angrySprite = GetAngrySprite();
        if (angrySprite == null) return;

        //var type = recipeRandomizer != null ? recipeRandomizer.customerType : null;
        //if (type == null || type.angrySprite == null) { return; }

        if (blink != null) { blink.SetPaused(true); }
        sr.sprite = angrySprite;

        if (shake != null) { shake.Shake(); }
    }

    // Vuelve al sprite normal y reactiva el blink
    public void RestoreNormalSprite()
    {
        if (sr == null || Type == null) { return; }
        activeReaction = null;
        UpdateBlinkSprites();

        //var type = recipeRandomizer != null ? recipeRandomizer.customerType : null;

        if (blink != null)
        {
            blink.SetPaused(false);
            blink.ForceOpen();
            //if(type != null && type.sprite != null) { sr.sprite = type.sprite; }
        }
        else // (type != null && type.sprite != null)
        {
            sr.sprite = GetNormalSprite(); //type.sprite;
        }

        if (shake != null) { shake.Shake(); }
    }

    public bool TryReactToIngredient(IngredientComponent ingredient)
    {
        if (Type == null || ingredient == null || GameManager.Instance == null)
            return false;

        if (Type.reactionIngredient == null ||
            Type.reactionIngredient != ingredient ||
            Type.reactionSprite == null)
            return false;

        GameManager.Instance.TransformCustomer(Type);

        UpdateBlinkSprites();

        if (blink != null)
        {
            blink.SetPaused(false);
            blink.ForceOpen();
        }
        else if (sr != null)
        {
            sr.sprite = GetNormalSprite();
        }

        return true;
    }
}

