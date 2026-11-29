using UnityEngine;

// Este script hace que se ejecute una breve vibración al cambiar de sprites de los personajes
public class SpriteShake : MonoBehaviour
{
    public float duration = 0.18f;
    public float magnitude = 0.06f;
    public float frequency = 40f;

    private Vector3 basePos;
    private float timer = -1f;

    private void Awake() 
    { 
        basePos = transform.localPosition; 
    }

    public void Shake() 
    { 
        timer = 0f; 
    }

    private void Update()
    {
        if (timer < 0f) return;

        timer += Time.deltaTime;
        if (timer >= duration)
        {
            transform.localPosition = basePos;
            timer = -1f;
            return;
        }

        float damper = 1f - (timer / duration);
        float offset = Mathf.Sin(timer * frequency) * magnitude * damper;
        transform.localPosition = basePos + new Vector3(offset, 0f, 0f);
    }
}
