using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;
    public BoxCollider2D limit;
    public float smoothSpeed = 5f;
    public Vector3 offset;

    private float camHalfHeight;
    private float camHalfWidth;

    void Start()
    {
        Camera cam = GetComponent<Camera>();
        camHalfHeight = cam.orthographicSize;
        camHalfWidth = camHalfHeight * cam.aspect;
    }

    void LateUpdate()
    {
        Vector3 desiredPosition = player.position + offset;

        float minX = limit.bounds.min.x + camHalfWidth;
        float maxX = limit.bounds.max.x - camHalfWidth;
        float minY = limit.bounds.min.y + camHalfHeight;
        float maxY = limit.bounds.max.y - camHalfHeight;

        float clampedX = Mathf.Clamp(desiredPosition.x, minX, maxX);
        float clampedY = Mathf.Clamp(desiredPosition.y, minY, maxY);

        Vector3 smoothedPosition = Vector3.Lerp(transform.position, new Vector3(clampedX, clampedY, transform.position.z), smoothSpeed * Time.deltaTime);

        transform.position = smoothedPosition;
    }
}
