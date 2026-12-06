
using System.Collections;
using TMPro;
using UnityEngine;

public class TipPopup : MonoBehaviour
{
    public TMP_Text texto;
    public float duracion = 1f;
    public float altura = 0.5f;

    public void MostrarPropina(int cantidad)
    {
        StopAllCoroutines();
        StartCoroutine(AnimarPropina(cantidad));
    }

    IEnumerator AnimarPropina(int cantidad)
    {
        texto.text = "+" + cantidad + "pabo";
        texto.gameObject.SetActive(true);

        Color colorInicial = texto.color;
        Vector3 posicionInicial = texto.transform.localPosition;

        float tiempo = 0f;

        while (tiempo < duracion)
        {
            tiempo += Time.deltaTime;
            float progreso = tiempo / duracion;

            texto.transform.localPosition =
                posicionInicial + Vector3.up * altura * progreso;

            texto.color = new Color(
                colorInicial.r,
                colorInicial.g,
                colorInicial.b,
                1f - progreso
            );

            yield return null;
        }

        texto.gameObject.SetActive(false);
        texto.transform.localPosition = posicionInicial;
        texto.color = colorInicial;
    }
}
