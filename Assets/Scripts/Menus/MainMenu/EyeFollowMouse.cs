
using UnityEngine;

public class EyeFollowMouse : MonoBehaviour
{
    public float maxDistance = 0.15f;
    public float followSpeed = 10f;

    private Vector3 initialPosition;
    private Camera mainCamera;

    private void Start()
    {
        initialPosition = transform.localPosition;
        mainCamera = Camera.main;
    }

    private void Update()
    {
        Vector3 mousePosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = transform.position.z;

        Vector3 direction = mousePosition - transform.position;
        direction = Vector3.ClampMagnitude(direction, maxDistance);

        Vector3 targetPosition = initialPosition + transform.parent.InverseTransformDirection(direction);

        transform.localPosition = Vector3.Lerp(
            transform.localPosition,
            targetPosition,
            followSpeed * Time.deltaTime
        );
    }
}
