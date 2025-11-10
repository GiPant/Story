using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class PlayLevel1 : MonoBehaviour
{
    private void Start()
    {

    }
    public void OpenScene()
    {
        SceneManager.LoadScene("Start");
    }
}
