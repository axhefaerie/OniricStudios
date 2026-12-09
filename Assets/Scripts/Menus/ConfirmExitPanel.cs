using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ConfirmExitPanel : MonoBehaviour
{
    public PhoneMenuController phone;
    public string titleSceneName = "TitleScreen";

    public Animator animator;
    public string appearState = "Panel_Appear";
    public float appearTime = 0.35f;

    public GameObject contentRoot;   // el texto y los botones Sí/No

    private enum ExitTarget { TitleScreen, QuitGame }
    private ExitTarget target;

    private bool busy = false;

    private void Awake()
    {
        if (phone == null)
            phone = FindObjectOfType<PhoneMenuController>(true);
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
        if (busy) return;
        busy = true;

        gameObject.SetActive(true);
        transform.SetAsLastSibling();

        contentRoot.SetActive(false);
        animator.Play(appearState, 0, 0f);

        StartCoroutine(ShowRoutine());
    }

    private IEnumerator ShowRoutine()
    {
        yield return null;
        animator.Play(appearState, 0, 0f);
        yield return new WaitForSecondsRealtime(appearTime);
       contentRoot.SetActive(true);

        busy = false;
    }

    // Botón "Sí"
    public void ConfirmYes()
    {
        Time.timeScale = 1f;

        phone.ForceUnpause();

        gameObject.SetActive(false);

        if (target == ExitTarget.TitleScreen)
        {
            SceneManager.LoadScene(titleSceneName);
        }          
        else
        { 
            QuitApplication(); 
        }
            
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