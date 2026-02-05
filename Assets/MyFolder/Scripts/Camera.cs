using UnityEngine;

public class CameraFollows : MonoBehaviour
{
    [Header("Target")]
    public Transform target; 
    public Vector3 offset = new Vector3(0, 5, -7);

    [Header("Follow Settings")]
    public float smoothSpeed = 5f;

    [Header("Rotation Settings")]
    public float rotateSpeed = 5f;
    private float yaw = 0f;
    private float pitch = 25f; // angle initial

    [Header("Zoom Settings")]
    public float zoomSpeed = 2f;
    public float minZoom = 3f;
    public float maxZoom = 15f;

    void LateUpdate()
    {
        if (target == null) return;

        HandleRotation();
        HandleZoom();

        // Calculer position finale
        Vector3 rotatedOffset = Quaternion.Euler(pitch, yaw, 0) * Vector3.forward * offset.magnitude;
        Vector3 desiredPosition = target.position - rotatedOffset + Vector3.up * offset.y;

        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
        transform.LookAt(target.position + Vector3.up * 1f); // regarde légèrement au-dessus du joueur
    }

    void HandleRotation()
    {
        if (Input.GetMouseButton(1)) // clic droit
        {
            yaw += Input.GetAxis("Mouse X") * rotateSpeed;
            pitch -= Input.GetAxis("Mouse Y") * rotateSpeed;
            pitch = Mathf.Clamp(pitch, 10f, 80f); // limite pour pas passer sous le sol
        }
    }

    void HandleZoom()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        offset.y -= scroll * zoomSpeed;
        offset.y = Mathf.Clamp(offset.y, minZoom, maxZoom);
    }
}
