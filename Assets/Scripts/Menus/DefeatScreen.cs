using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DefeatScreen : MonoBehaviour
{
    public TMP_Text titleText;
    public string gameplaySceneName = "Game";
    public string titleSceneName = "TitleScreen";

    private void Start()
    {
        GameManager gm = GameManager.Instance;
        DayUnlocks day = gm.GetUnlocksForDay(gm.currentDay);

        titleText.text = "DÍA " + gm.currentDay + " FALLIDO";
    }

    public void RetryDay()
    {
        GameManager.Instance.ResetCurrentDay();
        SceneManager.LoadScene(gameplaySceneName);
    }

    public void GoToMainMenu()
    {
        GameManager.Instance.ResetCurrentDay();
        SceneManager.LoadScene(titleSceneName);
    }
}
