using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;



public class GameButtons : MonoBehaviour
{
    [Header("PANELS")]
    public GameObject menuPausa;
    public GameObject menuContactos;
    public GameObject menuAjustes;
    public GameObject panelLibroRecetas;
    public GameObject panelLibroPlantas;
    public GameObject panelCreditos;

    [Header("SCENE NAMES")]
    public string cookingScene = "CookingScene";
    public string gameScene = "Game";
    public string tutorialScene = "Tutorial";
    public string daySelectionScene = "DaySelection";

    [Header("RECIPIE BOOK")]
    public RecipeBook recipeBook;

    public bool isPaused = false;

    
    public void startGame_Btn()
    { 
        SceneManager.LoadScene("Game");
    }

    public void startTutorial_Btn()
    {
        SceneManager.LoadScene(tutorialScene);
    }

    public void startDaySelection_Btn()
    {
        SceneManager.LoadScene(daySelectionScene);
    }

    public void titleScreen_Btn()
    {
        SceneManager.LoadScene("TitleScreen");
    }

    public void ResumeGame()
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
    }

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
        menuPausa.SetActive(false);
        menuAjustes.SetActive(true);
    }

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
    }

    public void AbrirLibroRecetas()
    {
        panelLibroRecetas.SetActive(true);

        if (recipeBook == null || !recipeBook.gameObject.activeInHierarchy)
        { 
            recipeBook = panelLibroRecetas.GetComponentInChildren<RecipeBook>(true); 
        }

        if (recipeBook == null)
        {
            return;
        }

        //recipeBook.bookOpened = true;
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
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
    }

}
