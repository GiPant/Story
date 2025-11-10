using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelSelect : MonoBehaviour
{
    public void OpenLevel(int levelId)
    {
        string levelName = "Level " + levelId;
        // Load the level
        UnityEngine.SceneManagement.SceneManager.LoadScene(levelName);
    }
}
