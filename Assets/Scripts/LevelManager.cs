using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    void Start()
    {
        // Check if SceneController instance exists
        if (SceneController.instance == null)
        {
            // If not, create a new SceneController object
            GameObject sceneControllerObj = new GameObject("SceneController");
            SceneController.instance = sceneControllerObj.AddComponent<SceneController>();
            DontDestroyOnLoad(sceneControllerObj);
        }
    }
}
