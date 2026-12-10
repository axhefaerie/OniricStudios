using UnityEngine;
using UnityEngine.SceneManagement;

// Este script maneja los botones de los distintos menus
public class GameButtons : MonoBehaviour
{
    [Header("PANELS")]
    public PhoneMenuController phone;
    public GameObject panelLibroRecetas;
    public GameObject menuOpciones;
    public GameObject panelLibroPlantas;
    public GameObject panelCreditos;
    public ConfirmExitPanel confirmExitPanel;

    [Header("SCENE NAMES")]
    public string cookingScene = "CookingScene";
    public string gameScene = "Game";
    public string tutorialScene = "Tutorial";
    public string daySelectionScene = "DaySelection";

    [Header("RECIPIE BOOK")]
    public RecipeBook recipeBook;

    public bool isPaused => phone != null && phone.IsPaused;

    public void startGame_Btn()
    {
        Time.timeScale = 1f;
        GameManager.Instance.ResetCurrentDay();
        SceneManager.LoadScene("Game");
    }

    public void startTutorial_Btn()
    {
        SceneManager.LoadScene(tutorialScene);
    }

    public void startDaySelection_Btn()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(daySelectionScene);
    }

    public void GoBackFromDaySelector()
    {
        SceneManager.LoadScene("TitleScreen");
    }

    public void titleScreen_Btn()
    {
         confirmExitPanel.AskExitToTitle();
    }


    public void GoToTitleScreenCredits()
    {
        SceneManager.LoadScene("TitleScreen");
    }


    /* public void ResumeGame()
     {
         menuPausa.SetActive(false);
         Time.timeScale = 1;
         isPaused = false;
     }

     public void PauseGame()
     {
         menuPausa.SetActive(true);
         Time.timeScale = 0; //Esto pausaria luego el juego (tipo, el tiempo) cuando tengamos algo xd osea pone la velocidad al 0
         isPaused = true;
     }*/

    public void AbrirCreditos()
    {
        panelCreditos.SetActive(true);
    }

    public void CerrarCreditos()
    {
        panelCreditos.SetActive(false);
    }

    public void Options()
    {
        menuOpciones.SetActive(true);
    }

    public void CloseOtions()
    {
        menuOpciones.SetActive(false);
    }
    /*
    public void Contacts()
    {
        menuPausa.SetActive(false);
        menuContactos.SetActive(true);
    }

    public void GoBackMobileFromOptions()
    {
        menuAjustes.SetActive(false);
        menuPausa.SetActive(true);
    }

    public void GoBackMobileFromContacts()
    {
        menuContactos.SetActive(false);
        menuPausa.SetActive(true);
    }*/

    public void AbrirLibroRecetas()
    {
        panelLibroRecetas.SetActive(true);

        recipeBook = panelLibroRecetas.GetComponentInChildren<RecipeBook>(true);

        if (recipeBook == null)
        {
            Debug.LogError("No se encuentra RecipeBook dentro de panelLibroRecetas");
            return;
        }

        recipeBook.OpenBook();
    }

    public void CerrarLibroRecetas()
    {
        panelLibroRecetas.SetActive(false);
        recipeBook.CloseBook();
    }

    public void AbrirLibroPlantas()
    {
        panelLibroPlantas.SetActive(true);

    }

    public void CerrarLibroPlantas()
    {
        panelLibroPlantas.SetActive(false);
    }

    public void GoToCook()
    {
        SceneManager.LoadScene(cookingScene);
    }

    public void GoBackToGame()
    {
        SceneManager.LoadScene(gameScene);
    }

    public void QuitGame()
    {
        confirmExitPanel.AskQuitGame();
    }

}
