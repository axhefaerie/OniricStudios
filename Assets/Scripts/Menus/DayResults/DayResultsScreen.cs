using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class DayResultsScreen : MonoBehaviour
{
    public TMP_Text dayText;
    public TMP_Text clientsText;
    public TMP_Text tipsText;
    public TMP_Text moneyText;

    public Transform ingredientsContainer;
    public Transform recipesContainer;
    public GameObject unlockIconPrefab;
    public GameObject panelDiario;
    public GameObject panelDesbloqueos;

    public string gameplaySceneName = "Game";
    private bool hasUnlocks;
    private bool passedDay;

    private void Start()
    {
        panelDiario.SetActive(true);
        panelDesbloqueos.SetActive(false);

        GameManager gm = GameManager.Instance;

        passedDay = gm.DidPassDay();

        dayText.text = "DÍA " + gm.currentDay + (passedDay ? " COMPLETADO" : " FALLIDO");
        clientsText.text = gm.clientsServedToday + "";
        tipsText.text = gm.dailyTips + " €";
        moneyText.text = gm.totalMoney + " €";

        DayUnlocks nextDayUnlocks = passedDay ? gm.GetUnlocksForDay(gm.currentDay + 1) : null;
        if (nextDayUnlocks != null)
        {
            FillIcons(ingredientsContainer, nextDayUnlocks.ingredientsToUnlock.ConvertAll(i => i.sprite));
            FillIcons(recipesContainer, nextDayUnlocks.recipesToUnlock.ConvertAll(i => i.recipeSprite));
        }

        // Se comprueba si ese día hay unlocks
        hasUnlocks = nextDayUnlocks != null && ((nextDayUnlocks.ingredientsToUnlock != null && nextDayUnlocks.ingredientsToUnlock.Count > 0) ||
              (nextDayUnlocks.recipesToUnlock != null && nextDayUnlocks.recipesToUnlock.Count > 0));
 
    }

    private void FillIcons(Transform container, List<Sprite> sprites)
    {
        foreach (Transform child in container)
        {
            Destroy(child.gameObject);
        }
        foreach(Sprite sprite in sprites)
        {
            if(sprite == null) continue;
            GameObject icon = Instantiate(unlockIconPrefab, container);
            icon.transform.Find("FloatingImage")
     .GetComponent<UnityEngine.UI.Image>().sprite = sprite;
        }
}

    public void ContinueNextDay()
    {
        GameManager gm = GameManager.Instance;

        if (passedDay)
        {
            gm.AdvanceDay();
        }
        else
        {
            gm.ResetCurrentDay();
        }

        SceneManager.LoadScene(gameplaySceneName);
    }

    public void Conituar()
    {
        if (!hasUnlocks)    // Si no hay desbloqueos ese día, se salta al siguiente sin más 
        { 
            ContinueNextDay(); 
            return; 
        }
        panelDiario.SetActive(false);
        panelDesbloqueos.SetActive(true);
    }
}
