using UnityEngine;

public class NightOverlay : MonoBehaviour
{
    public GameObject nightOverlay;

    [Header("OSCURECIMIENTO")]
    [Range(0f, 1f)]
    public float maxAlpha = 0.5f;

    private SpriteRenderer spriteRenderer;
    private Color originalColor;

    private void Start()
    {
        spriteRenderer = nightOverlay.GetComponent<SpriteRenderer>();
        originalColor = spriteRenderer.color;

        SetAlpha(0f);
    }

    private void Update()
    {
        if (GameManager.Instance == null) return;

        float duration = GameManager.Instance.dayDuration;
        if (duration <= 0f) return;

        float elapsed = 1f -
            (GameManager.Instance.remainingDayTime / duration);

        float alpha = Mathf.Lerp(0f, maxAlpha, elapsed);

        SetAlpha(alpha);
    }

    private void SetAlpha(float alpha)
    {
        Color color = originalColor;
        color.a = alpha;
        spriteRenderer.color = color;
    }
}