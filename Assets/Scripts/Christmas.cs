using UnityEngine;
using System.Collections.Generic;

public class Christmas : MonoBehaviour
{
    public int christmasDay = 5;
    public GameObject christmasDecorations;

    public List<RecipeComponent> christmasRecipes = new List<RecipeComponent>();

    private void Start()
    {
        // Activar decoraciones si es el dia de navidad
        bool isChristmas = GameManager.Instance.currentDay == christmasDay;
        christmasDecorations.SetActive(isChristmas);
    }
}
