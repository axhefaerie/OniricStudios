using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class DayResultsScreen : MonoBehaviour
{
    public TMP_Text dayText;
    public TMP_Text clientsText;
    public TMP_Text tipsText;
    public TMP_Text moneyText;

    public string gameplaySceneName = "Game";

    private void Start()
    {
        GameManager gm = GameManager.Instance;

        dayText.text = "DÍA " + gm.currentDay + " COMPLETADO";
        clientsText.text = gm.clientsServedToday + " / " + gm.clientsRequiredPerDay;
        tipsText.text = gm.dailyTips + " €";
        moneyText.text = gm.totalMoney + " €";
    }

    public void ContinueNextDay()
    {
        GameManager.Instance.AdvanceDay();
        SceneManager.LoadScene(gameplaySceneName);
    }
}
