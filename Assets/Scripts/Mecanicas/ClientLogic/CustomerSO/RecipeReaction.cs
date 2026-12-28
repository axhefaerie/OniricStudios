using UnityEngine;

[System.Serializable]
public class RecipeReaction
{
    public RecipeComponent recipe;          // la receta que dispara la reacción
    public Sprite happySprite;              // sprite al comerla (sustituye al happy normal)
    public Sprite eatSprite;                //  mientras come
    public Sprite blinkSprite;              // opcional
    public Sprite angrySprite;              // sustituye al angru normal
    public string line;                     // frase opcional al reaccionar
}
