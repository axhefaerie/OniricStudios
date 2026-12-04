using UnityEngine;

public class DayClockArrow : MonoBehaviour
{
    public RectTransform aguja;

    public float anguloInicio = 90f;
    public float anguloFin = -90f;

    private void Update()
    {
        if (GameManager.Instance == null || aguja == null) return;

        float duration = GameManager.Instance.dayDuration;
        if (duration <= 0f) return;

        float progreso = 1f - Mathf.Clamp01(
            GameManager.Instance.remainingDayTime / duration);

        float angulo = Mathf.Lerp(anguloInicio, anguloFin, progreso);
        aguja.localRotation = Quaternion.Euler(0f, 0f, angulo);
    }
}
