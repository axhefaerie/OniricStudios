using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ConfirmExitPanel : MonoBehaviour
{
    [Header("REFERENCIAS")]
    public GameButtons gameButtons;

    [Header("ESCENAS")]
    public string titleSceneName = "TitleScreen";

    private enum ExitTarget { TitleScreen, QuitGame }
    private ExitTarget target;

    private void Awake()
    {
        if (gameButtons == null)
            gameButtons = FindObjectOfType<GameButtons>(true);
    }

    // Botón Inicio del menú de pausa
    public void AskExitToTitle()
    {
        target = ExitTarget.TitleScreen;
        Show();
    }

    // Botón Salir del menú de pausa
    public void AskQuitGame()
    {
        target = ExitTarget.QuitGame;
        Show();
    }

    private void Show()
    {
        gameObject.SetActive(true);
        transform.SetAsLastSibling();
    }

    // Botón "Sí"
    public void ConfirmYes()
    {
        Time.timeScale = 1f;

        if (gameButtons != null)
            gameButtons.isPaused = false;

        gameObject.SetActive(false);

        if (target == ExitTarget.TitleScreen)
            SceneManager.LoadScene(titleSceneName);
        else
            QuitApplication();
    }

    // Botón "No": solo cierra el panel, la pausa sigue
    public void ConfirmNo()
    {
        gameObject.SetActive(false);
    }

    private void QuitApplication()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}