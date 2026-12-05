
using UnityEngine;
using UnityEngine.EventSystems;

public class SFXComponent : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private string sfxSound;
    [SerializeField] private bool playOnClick = false;

    // Reproduce el sonido configurado en el Inspector
    public void PlaySfxSound()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySfx(sfxSound);
    }

    // Reproduce un sonido concreto indicado desde otro script
    public void PlaySfxSound(string sound)
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySfx(sound);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (playOnClick)
            PlaySfxSound();
    }
}
