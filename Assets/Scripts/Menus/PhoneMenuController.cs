using UnityEngine;
using System.Collections;

public class PhoneMenuController : MonoBehaviour
{
    public GameObject menuPausa;
    public GameObject panelAzulPausa;
    public Animator phoneAnimator;
    public string openState = "AbrirTelefono";
    public CanvasGroup movilPausaGrupo;

    public GameObject menuAjustes;
    public Animator ajustesAnimator;
    public string ajustesOpenState = "AbrirOpciones";

    public GameObject menuContactos;
    public Animator contactosAnimator;
    public string contactosOpenState = "AbrirContactos";

    public ConfirmExitPanel confirmExitPanel;

    public GameObject contenidoPausa;    // ContenidoBotones del móvil de pausa
    public GameObject contenidoAjustes;   // botones del menú de ajustes
    public GameObject contenidoContactos; // botones del menú de contactos
    
    public float phoneOpenTime = 1f;
    public float phoneCloseTime = 1f;
    public float appOpenTime = 1f;

    private bool busy = false;
    public bool IsPaused { get; private set; }

    private void MostrarMovil(bool visible)
    {
        if (movilPausaGrupo == null) return;
        movilPausaGrupo.alpha = visible ? 1f : 0f;
        movilPausaGrupo.blocksRaycasts = visible;
        movilPausaGrupo.interactable = visible;
    }

    // Se abre el menú de pausa (el movil)
    public void PauseGame()
    {
        if (busy || IsPaused) return;
        StartCoroutine(OpenPauseRoutine());
    }

    // Se hace una corrutina para que aparezca primero la animación de apertura y luego ya el movil
    private IEnumerator OpenPauseRoutine()
    {
        busy = true;
        IsPaused = true;

        // Aparece el móvil (con el fondo azul ya puesto desde antes)
        menuPausa.SetActive(true);
        panelAzulPausa.SetActive(true);
        MostrarMovil(true);
        contenidoPausa.SetActive(false);

        yield return null;

        phoneAnimator.Play(openState, 0, 0f);

        // Se espera a que se termine la animación
        yield return new WaitForSecondsRealtime(phoneOpenTime);

        contenidoPausa.SetActive(true);

        // La pausa real, después de la animación
        Time.timeScale = 0f;
        busy = false;
    }

    // Se cierra el menú de pausa
    public void ResumeGame()
    {
        if (busy || !IsPaused) return;
        StartCoroutine(ClosePauseRoutine());
    }

    // Lo mismo que con abrir, pero se ocultan todos los paneles por si acaso
    private IEnumerator ClosePauseRoutine()
    {
        busy = true;

        // Ocultamos los paneles antes de cerrar el móvil
        menuPausa.SetActive(false);
        panelAzulPausa.SetActive(false);
        menuAjustes.SetActive(false);
        menuContactos.SetActive(false);

        // Se reactiva el juego al terminar
        Time.timeScale = 1f;
        IsPaused = false;
        busy = false;

        yield break;
    }

    public void OpenOptions()
    {
        if (busy) return;
        StartCoroutine(OpenAppRoutine(menuAjustes, ajustesAnimator, ajustesOpenState, contenidoAjustes));
    }

    public void OpenContacts()
    {
        if (busy) return;
        StartCoroutine(OpenAppRoutine(menuContactos, contactosAnimator, contactosOpenState, contenidoContactos));
    }

    private IEnumerator OpenAppRoutine(GameObject appMenu, Animator appAnim, string stateName, GameObject contenido)
    {
        busy = true;

        MostrarMovil(false);

        contenidoPausa.SetActive(false);
        panelAzulPausa.SetActive(false);

        appMenu.SetActive(true);
        contenido.SetActive(false);
        yield return null;

        // Si el panel de la app tiene su propio Animator, lo disparamos        
        appAnim.Play(stateName, 0, 0f);

        yield return new WaitForSecondsRealtime(appOpenTime);
       
        contenido.SetActive(true);

        busy = false;
    }

    public void BackToPause()
    {
        if (busy) return;
        StartCoroutine(BackToPauseRoutine());
    }

    private IEnumerator BackToPauseRoutine()
    {
        busy = true;

        menuAjustes.SetActive(false);
        menuContactos.SetActive(false);

        panelAzulPausa.SetActive(true);
        MostrarMovil(true);
        contenidoPausa.SetActive(true);

        busy = false;
        yield break;
    }

    public void ForceUnpause()
    {
        StopAllCoroutines();
        busy = false;
        IsPaused = false;
        Time.timeScale = 1f;

        menuPausa.SetActive(false);
        menuAjustes.SetActive(false);
        menuContactos.SetActive(false);
    }
}
