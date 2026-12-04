using UnityEngine;

public class DayClock : MonoBehaviour
{
    public SpriteRenderer clockRenderer;
    public Sprite[] clockSprites;

    private int currentSprite = -1;

    private void Update()
    {
        if (GameManager.Instance == null || clockRenderer == null ||
            clockSprites == null || clockSprites.Length == 0)
            return;

        UpdateClock();
    }

    private void UpdateClock()
    {
        float duration = GameManager.Instance.dayDuration;

        if (duration <= 0f) return;

        float remaining = GameManager.Instance.remainingDayTime;
        float percentage = Mathf.Clamp01(remaining / duration);

        // Los sprites van ordenados de lleno a vacío
        int spriteIndex = Mathf.RoundToInt(
            (1f - percentage) * (clockSprites.Length - 1)
        );

        if (spriteIndex != currentSprite)
        {
            clockRenderer.sprite = clockSprites[spriteIndex];
            currentSprite = spriteIndex;
        }
    }
}