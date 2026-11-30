using UnityEngine;
using UnityEngine.EventSystems;

public class SFXComponent : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private string sfxSound;
    [SerializeField] private bool playOnClick = false;

    // Reproduce el efecto de sonido
    public void PlaySfxSound()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySfx(sfxSound);
    }

    // Se ejecuta al hacer click
    public void OnPointerClick(PointerEventData eventData)
    {
        if (playOnClick)
        {
            PlaySfxSound();
        }
    }
}