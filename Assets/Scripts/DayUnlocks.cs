using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "DayUnlocks", menuName = "Scriptable Objects/DayUnlocks")]
public class DayUnlocks : ScriptableObject
{
    public int dayNumber;
    public int tipsRequired = 0;

    public List<IngredientComponent> ingredientsToUnlock = new List<IngredientComponent>();
    public List<RecipeComponent> recipesToUnlock = new List<RecipeComponent>();

}