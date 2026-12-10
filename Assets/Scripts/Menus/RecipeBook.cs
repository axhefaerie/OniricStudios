using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class RecipeBook : MonoBehaviour
{
    [Header("ELEMENTOS LIBRO")]
    public RecipeBookComponent recipeBook; // Referencia al libro de recetas
    //public Image recipeName; // NOmbre de la receta
    //public Image recipeImage; // Imagen receta
    public TMP_Text recipeDescription; // Descripcion receta
    //public Image recipeIngredientsImage;
    public Image recipeData; // Datos receta 

    public GameObject recipeContent;
    //public Transform ingredientsContainer; // Contenedor donde va a mostrarse
    //public GameObject ingredientPrefab; // Prefab del nombre y el sprite de cada ingrediente
    public Animator bookAnimator; // Animator del libro

    [Header("BOTONES")]
    public Button nextButton;
    public Button previousButton;

    private int currentPage = 0;
    private List<RecipeComponent> availableRecipes = new List<RecipeComponent>(); // Recetas desbloqueadas

    public bool bookOpened = false;
    public float animationDelay = 0.5f; // Tiempo que tarda el texto en mostrarse tras abrirse el libro
    private bool opening = false;

    void Awake()
    {
        if (bookAnimator == null)
            bookAnimator = GetComponentInChildren<Animator>(true);

        if (recipeContent == null)
            recipeContent = gameObject;

        currentPage = 0;
        bookOpened = false;
        opening = false;

        recipeContent.SetActive(false);
        ClearRecipeContent();

        bookAnimator.Play("Cerrado", 0, 0f);
        bookAnimator.Update(0f);
    }
    void Start()
    {
        /*currentPage = 0;
        bookOpened = false;
        opening = false;

        RefreshAvailableRecipes();

        recipeContent.SetActive(false);
        ClearRecipeContent();

        bookAnimator.Play("Cerrado", 0, 0f);

        UpdateButtons();*/
    }

    public void RefreshAvailableRecipes()
    {
        availableRecipes.Clear();

        if (recipeBook == null) return;

        foreach (RecipeComponent recipe in recipeBook.recipes)
        {
            if (recipe == null) continue;

            if (GameManager.Instance == null ||
                GameManager.Instance.IsRecipeUnlocked(recipe))
            {
                availableRecipes.Add(recipe);
            }
        }

        if (currentPage > availableRecipes.Count)
            currentPage = availableRecipes.Count;
    }

    public void NextPage() // Para pasar a la siguiente pag
    {
        if (opening) { return; }

        if (!bookOpened)
        {
            if (availableRecipes.Count > 0)
                OpenBook();

            return;
        }

        if (currentPage >= availableRecipes.Count) return;

        currentPage++;

        ShowRecipe();
        SavePage();

        bookAnimator.SetTrigger("NextPage");

        UpdateButtons();
    }

    // Corrutina para mostrar el texto
    IEnumerator ShowRecipeAfterDelay()
    {
        yield return new WaitForSeconds(animationDelay);
        currentPage = 1;
        ShowRecipe();
    }

    public void PreviousPage() // Para ir a la anterior pag
    {
        if (opening || !bookOpened) return;

        if (currentPage > 1)
        {
            currentPage--;

            bookAnimator.SetTrigger("PreviousPage");

            ShowRecipe();
            SavePage();   // Se guarda la pagina actual para que persista entre escenas
        }
        else if (currentPage == 1)
        {
            currentPage = 0;
            bookOpened = false;

            if (GameManager.Instance != null)
                GameManager.Instance.recipeBookWasOpened = false;

            recipeContent.SetActive(false);

            bookAnimator.Play("CerrarLibro", 0, 0f);

            SavePage();
        }

        UpdateButtons();
    }

    private void SavePage()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.recipeBookPage = currentPage;
        }
    }

    public void ResetBook()
    {
        currentPage = 0;
        bookOpened = false;
        opening = false;

        StopAllCoroutines();

        // Ocultar el contenido
        recipeContent.SetActive(false);

        // Borrar los ingredientes de la última receta
        /*
        foreach (Transform child in ingredientsContainer)
        {
            Destroy(child.gameObject);
        }
        */

        // Borrar el texto y la imagen anteriores
        recipeData.sprite = null;
        //recipeName.sprite = null;
        //recipeImage.sprite = null;
        recipeDescription.text = "";

        //recipeIngredientsImage.sprite = null;

        // Reiniciar completamente la animación
        bookAnimator.Rebind();
        bookAnimator.Update(0f);
        bookAnimator.Play("Cerrado", 0, 0f);
        bookAnimator.Update(0f);

        SavePage();

        UpdateButtons();
    }

    public void OpenBook()
    {
        if (bookOpened || opening) return;          // ya estaba abierto: no repetir animación

        RefreshAvailableRecipes();

        if (availableRecipes.Count == 0) return;

        bookOpened = true;
        opening = true;

        GameManager.Instance.recipeBookWasOpened = true;

        recipeContent.SetActive(false);  // nada de contenido hasta que acabe la animación

        UpdateButtons();

        bookAnimator.Play("AbrirLibro", 0, 0f);   // ← 0f, desde el principio
        
        StartCoroutine(ShowFirstPageAfterDelay());
    }

    public void CloseBook()
    {
        bookOpened = false;
        SavePage();
    }

    void ShowRecipe()
    {
        recipeContent.SetActive(currentPage > 0);

        if (currentPage == 0) return;

        if (currentPage > availableRecipes.Count) return;

        RecipeComponent recipe = availableRecipes[currentPage - 1];

        recipeData.sprite = recipe.recipeData;
        //recipeName.sprite = recipe.recipeName;
        //recipeImage.sprite = recipe.bookSprite;
        recipeDescription.text = recipe.recipeCharacteristics;

        //recipeIngredientsImage.sprite = recipe.ingredientsSprite;
        //recipeIngredientsImage.preserveAspect = true;

        /*
        foreach (Transform child in ingredientsContainer)
        {
            Destroy(child.gameObject);
        }

        AddIngredient(recipe.baseIngredient);

        foreach (IngredientComponent ingredient in recipe.sauceIngredients)
        {
            AddIngredient(ingredient);
        }

        foreach (IngredientComponent ingredient in recipe.toppingIngredients)
        {
            AddIngredient(ingredient);
        }
        */
        //AddIngredient(recipe.flowerIngredient);
    }

    /*
    void AddIngredient(IngredientComponent ingredient)
    {
        if (ingredient == null) return;

        GameObject newIngredient = Instantiate(
            ingredientPrefab,
            ingredientsContainer
        );

        newIngredient.GetComponent<IngredientEntry>()
            .SetIngredient(ingredient);
    }
    */

    private IEnumerator ShowFirstPageAfterDelay()
    {
        yield return new WaitForSeconds(animationDelay);

        if (availableRecipes.Count == 0)
        {
            currentPage = 0;
            recipeContent.SetActive(false);
            opening = false;
            UpdateButtons(); // SavePage();
            yield break;
        }

        int savedPage = GameManager.Instance != null ? GameManager.Instance.recipeBookPage : 0;

        currentPage = (GameManager.Instance != null && GameManager.Instance.recipeBookPage > 0)
                      ? GameManager.Instance.recipeBookPage
                      : 1;
        ShowRecipe();
        SavePage();

        opening = false;

        UpdateButtons();
    }

    private void UpdateButtons()
    {
        if (previousButton != null)
        {
            previousButton.interactable = bookOpened && !opening;
        }

        if (nextButton != null)
        {
            nextButton.interactable = !opening && availableRecipes.Count > 0 && (!bookOpened || currentPage < availableRecipes.Count);
        }
    }

    private void ClearRecipeContent()
    {
        recipeData.sprite = null;
        //recipeName.sprite = null;
        //recipeImage.sprite = null;
        recipeDescription.text = "";
        //recipeIngredientsImage.sprite = null;
    }
}
