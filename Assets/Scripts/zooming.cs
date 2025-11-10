using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform target; // Target position to move the camera
    public float targetSize; // Target orthographic size for the camera
    public float moveSpeed = 5f; // Speed of camera movement
    public float sizeChangeSpeed = 2f; // Speed of camera size change

    private Camera cam;

    private void Start()
    {
        cam = GetComponent<Camera>();
    }

    private void Update()
    {
        if (target != null)
        {
            // Move the camera towards the target position
            transform.position = Vector3.Lerp(transform.position, target.position, moveSpeed * Time.deltaTime);

            // Change the camera size towards the target size
            cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, targetSize, sizeChangeSpeed * Time.deltaTime);
        }
    }
}
