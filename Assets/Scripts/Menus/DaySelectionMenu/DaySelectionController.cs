using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class DaySelectionController : MonoBehaviour
{
    [Header("BOTONES DE LOS DÍAS")]
    public Button[] dayButtons;

    [Header("MODO INFINITO")]
    public Button infiniteModeButton;

    [Header("ESCENAS")]
    public string gameplaySceneName = "Game";

    private void Start()
    {
        UpdateDayButtons();
    }

    private void UpdateDayButtons()
    {
        for (int i = 0; i < dayButtons.Length; i++)
        {
            int day = i + 1;

            dayButtons[i].interactable =
                GameManager.Instance.IsDayUnlocked(day);
        }

        if (infiniteModeButton != null)
            infiniteModeButton.interactable = GameManager.Instance.infiniteModeUnlocked;
    }

    public void SelectInfiniteMode()
    {
        if (!GameManager.Instance.infiniteModeUnlocked) return; // Bloqueado si no se ha ganao aun

        GameManager.Instance.StartInfiniteMode();
        GameManager.Instance.ResetCurrentDay();
        SceneManager.LoadScene(gameplaySceneName);
    }

    public void SelectDay(int day)
    {
        if (!GameManager.Instance.IsDayUnlocked(day)) return;

        GameManager.Instance.SelectDay(day);
        GameManager.Instance.ResetCurrentDay();
        SceneManager.LoadScene(gameplaySceneName);
    }
}