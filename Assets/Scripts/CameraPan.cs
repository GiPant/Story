using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class CameraPanAndZoom : MonoBehaviour
{
    public float panSpeed = 1f; // Adjust this value to control the speed of panning
    public float panThresholdY = -180f; // The threshold where panning stops vertically
    public float zoomSpeed = 1f; // Adjust this value to control the speed of zooming
    public float zoomLevel = 1f; // The threshold where zooming stops
    public GameObject gameManager;
    private bool isPanning = true;

    void Update()
    {
        if (isPanning)
        {
            PanDown();
        }
        else
        {
            ZoomIn();
        }
    }

    void PanDown()
    {
        // Calculate the new position for the camera
        Vector3 newPosition = transform.position - Vector3.up * panSpeed * Time.deltaTime;

        // Check if the new position is below the desired limit
        if (newPosition.y < panThresholdY)
        {
            newPosition.y = panThresholdY; // Limit the camera position
            isPanning = false; // Stop panning down
        }

        // Apply the new position to the camera
        transform.position = newPosition;


    }

    void ZoomIn()
    {
        //smoothly reduce camera size according to zoom level
        Camera.main.orthographicSize = Mathf.Lerp(Camera.main.orthographicSize, zoomLevel, Time.deltaTime * zoomSpeed);
        gameManager.GetComponent<SceneController>().NextScene();

    }
}
