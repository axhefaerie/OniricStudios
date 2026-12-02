using UnityEngine;
using UnityEngine.UI;

//con esto el bote de propinas se va llenando o vaciando visualmente

public class TipsComponent : MonoBehaviour
{
    public SpriteRenderer jarRenderer;

    // sprites para poner ordenados de mas vacio a menos
    public Sprite[] jarSprites;

    // dinero max para que se ponga la imagen con el bote lleno
    public int maxMoney = 30;

    private void Update()
    {
        if (GameManager.Instance == null) return;

        UpdateJar();
    }

    private void UpdateJar()
    {
        int money = GameManager.Instance.totalMoney;

        float percentage = Mathf.Clamp01((float)money / maxMoney);

        int index = Mathf.RoundToInt(percentage * (jarSprites.Length - 1));

        jarRenderer.sprite = jarSprites[index];
    }
}
