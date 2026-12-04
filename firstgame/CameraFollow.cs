using UnityEngine;
public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0f, 0f, -10f);
    [SerializeField] private float smoothSpeed = 0.15f;

    private Vector3 velocity = Vector3.zero;

    private void LastUpdate()
    {
        if (target == null)
            return;
        Vector3 desiredPosition = target.position + offset;

        transform.position = Vector3.SmoothDamp(
        transform.position,
        desiredPosition,
        ref velocity,
        smoothSpeed
        );
    }
}
