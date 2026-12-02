using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class RecipeBook : MonoBehaviour
{
    public RecipeBookComponent recipeBook; // Referencia al libro de recetas
    public Image recipeName; // NOmbre de la receta
    public Image recipeImage; // Imagen receta
    public TMP_Text recipeDescription; // Descripcion receta
    public Image recipeIngredientsImage;

    public GameObject recipeContent;
    //public Transform ingredientsContainer; // Contenedor donde va a mostrarse
    //public GameObject ingredientPrefab; // Prefab del nombre y el sprite de cada ingrediente
    public Animator bookAnimator; // Animator del libro

    private int currentPage = 0;
    private List<RecipeComponent> availableRecipes = new List<RecipeComponent>(); // Recetas desbloqueadas

    public bool bookOpened = false;
    public float animationDelay = 0.5f; // Tiempo que tarda el texto en mostrarse tras abrirse el libro
    private bool opening = false;

    void Awake()
    {
        if (bookAnimator == null) bookAnimator = GetComponentInChildren<Animator>(true);
        if (recipeContent == null) recipeContent = gameObject;
      //  if (recipeName == null) recipeName = FindChildImage("RecipeName");
    }
    void Start()
    {
        currentPage = 0;
        bookOpened = false;

        RefreshAvailableRecipes();
        OpenBook();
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
        if (currentPage < recipeBook.recipes.Count)
        {
            if (!bookOpened) // Animacion de abrir libro
            {
                OpenBook();
            }
            else
            {
                currentPage++;
                ShowRecipe();
                SavePage();
            }
            //SavePage();     // Se guarda la pagina actual para que persista entre escenas
        }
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
        if (currentPage > 0)
        {
            currentPage--;

            if (currentPage == 0) // Animacion cerrar libro
            {
                bookAnimator.Play("CerrarLibro", 0, 0f);
                bookOpened = false;
            }
           
            ShowRecipe();       // Se muestra la receta
            SavePage();     // Se guarda la pagina actual para que persista entre escenas
        }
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
        recipeName.sprite = null;
        recipeImage.sprite = null;
        recipeDescription.text = "";

        recipeIngredientsImage.sprite = null;

        // Reiniciar completamente la animación
        bookAnimator.Rebind();
        bookAnimator.Update(0f);
        bookAnimator.Play("Cerrado", 0, 0f);
        bookAnimator.Update(0f);

        SavePage();
    }

    public void OpenBook()
    {
        if (bookOpened) return;          // ya estaba abierto: no repetir animación

        RefreshAvailableRecipes();

        bookOpened = true;
        opening = true;

        recipeContent.SetActive(false);  // nada de contenido hasta que acabe la animación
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

        recipeName.sprite = recipe.recipeName;
        recipeImage.sprite = recipe.bookSprite;
        recipeDescription.text = recipe.recipeCharacteristics;

        recipeIngredientsImage.sprite = recipe.ingredientsSprite;
        recipeIngredientsImage.preserveAspect = true;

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
            SavePage();
            yield break;
        }

        int savedPage = GameManager.Instance != null ? GameManager.Instance.recipeBookPage : 0;

        currentPage = (GameManager.Instance != null && GameManager.Instance.recipeBookPage > 0)
                      ? GameManager.Instance.recipeBookPage
                      : 1;
        ShowRecipe();
        SavePage();

        opening = false;
    }
}
