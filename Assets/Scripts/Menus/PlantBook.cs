using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class PlantBook : MonoBehaviour
{
    [Header("CONTENIDO")]
    public TMP_Text plantName;
    public Image plantImage;
    public TMP_Text plantDescription;

    public GameObject plantContent;
    public Animator bookAnimator; // Animator del libro

    private int currentPage = 0;
    private List<IngredientComponent> availablePlants = new List<IngredientComponent>();

    [Header("MOSTRAR INFORMACIÓN")]
    public float hideDelay = 0.3f;
    public float animationDelay = 0.4f;
    private Coroutine showPlantCoroutine;

    private void Start()
    {
        RefreshAvailablePlants();

        currentPage = 1;
        ShowPlant();
    }

    public void RefreshAvailablePlants()
    {
        availablePlants.Clear();

        if (GameManager.Instance == null) return;

        foreach (IngredientComponent ingredient in GameManager.Instance.unlockedIngredients)
        {
            if (ingredient != null &&
                ingredient.type == IngredientComponent.IngredientType.Flower)
            {
                availablePlants.Add(ingredient);
            }
        }

        if (currentPage > availablePlants.Count)
            currentPage = availablePlants.Count;
    }

    public void NextPage()
    {
        if (currentPage >= availablePlants.Count) return;

        currentPage++;

        bookAnimator.SetTrigger("NextPage");

        ShowPlantAfterDelay(); 
        SavePage();
    }

    public void PreviousPage()
    {
        if (currentPage <= 1) return;

        currentPage--;

        bookAnimator.SetTrigger("PreviousPage");

        ShowPlantAfterDelay();
        SavePage();
    }

    private void ShowPlant()
    {
        if (availablePlants.Count == 0)
        {
            plantContent.SetActive(false);
            return;
        }

        plantContent.SetActive(true);

        IngredientComponent plant = availablePlants[currentPage - 1];

        plantName.text = plant.bookName;
        plantImage.sprite = plant.bookSprite;
        plantImage.preserveAspect = true;
        plantDescription.text = plant.flowerDescription;
    }

    private void SavePage()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.plantBookPage = currentPage;
    }

    public void ResetBook()
    {
        currentPage = 1;
        RefreshAvailablePlants();
        ShowPlant();
        SavePage();
    }

    private void ShowPlantAfterDelay()
    {
        if (showPlantCoroutine != null)
            StopCoroutine(showPlantCoroutine);

        showPlantCoroutine = StartCoroutine(ShowPlantCoroutine());
    }

    private IEnumerator ShowPlantCoroutine()
    {
        yield return new WaitForSeconds(hideDelay);

        plantContent.SetActive(false);

        yield return new WaitForSeconds(animationDelay);

        ShowPlant();

        showPlantCoroutine = null;
    }
}
