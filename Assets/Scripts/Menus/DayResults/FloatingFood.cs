
using UnityEngine;

public class FloatingFood : MonoBehaviour
{
    public float amplitude = 8f;
    public float speed = 2f;

    private Vector3 startPosition;
    private float offset;

    private void Start()
    {
        startPosition = transform.localPosition;
        offset = Random.Range(0f, 6.28f);
    }

    private void Update()
    {
        float y = Mathf.Sin(Time.time * speed + offset) * amplitude;

        transform.localPosition = startPosition + new Vector3(0f, y, 0f);
    }
}
