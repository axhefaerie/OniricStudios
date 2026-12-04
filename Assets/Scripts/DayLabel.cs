using TMPro;
using UnityEngine;

// Esta clase maneja el indicador del día en el juego para que el jugador sepa en que día está
public class DayLabel : MonoBehaviour
{
    public TextMeshProUGUI txtDia;
    public string formato = "DÍA {0}";

    private int lastDay = -1;

    private void Update()
    {
        if (GameManager.Instance == null || txtDia == null) return;

        int day = GameManager.Instance.currentDay;
        if (day == lastDay) return;   // solo escribe cuando cambia

        lastDay = day;
        txtDia.text = string.Format(formato, day);
    }
}
