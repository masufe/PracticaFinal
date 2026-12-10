using UnityEngine;

// Cámara que sigue al jugador sin salirse de los límites del nivel.
public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float smoothTime = 0.12f;

    [Header("Límites del centro de la cámara")]
    public float minX = 0f;
    public float maxX = 100f;
    public float minY = 7f;
    public float maxY = 7f;

    private Vector3 velocity;

    void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        Vector3 desired = new Vector3(
            Mathf.Clamp(target.position.x, minX, maxX),
            Mathf.Clamp(target.position.y, minY, maxY),
            transform.position.z);

        transform.position = Vector3.SmoothDamp(transform.position, desired, ref velocity, smoothTime);
    }
}
