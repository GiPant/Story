using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.UI;

public class SceneController : MonoBehaviour
{
    public static SceneController instance;
    [SerializeField] Animator transitionAnim;
    [SerializeField] GameObject buttonBar; // Reference to the GameObject with the animation
    [SerializeField] Button playButton; // Reference to the GameObject with the animation
    [SerializeField] Button pauseButton; // Reference to the GameObject with the animation
    private bool isTransitioning = false;
    private AudioSource[] allAudioSources;
    private bool isButtonBarActive = false;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void NextScene()
    {
        if (!isTransitioning)
        {
            StartCoroutine(LoadLevel());
        }
    }

    public void LoadSpecificScene(string levelName)
    {
        if (!isTransitioning)
        {
            StartCoroutine(LoadSpecificLevel(levelName));
        }
    }

    IEnumerator LoadLevel()
    {
        isTransitioning = true;
        transitionAnim.SetTrigger("End");
        yield return new WaitForSeconds(1);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        transitionAnim.SetTrigger("Start");
        isTransitioning = false;
    }

    IEnumerator LoadSpecificLevel(string levelName)
    {
        isTransitioning = true;
        transitionAnim.SetTrigger("End");
        yield return new WaitForSeconds(1);
        SceneManager.LoadScene(levelName);
        transitionAnim.SetTrigger("Start");
        isTransitioning = false;
    }

    public void QuitToMainMenu()
    {
        if (!isTransitioning)
        {
            SceneManager.LoadScene("Main Menu");
        }
    }

    // Method to destroy the instance of the SceneController
    public void DestroyInstance()
    {
        Destroy(gameObject);
    }

    void Update()
    {
        // If the current scene is Main Menu, destroy the instance of the SceneController
        if (SceneManager.GetActiveScene().name == "Main Menu" || SceneManager.GetActiveScene().name == "Level 1_11" || SceneManager.GetActiveScene().name == "Level 2_11")
        {
            DestroyInstance();
        }
    }

    // Method to pause the game and all audio
    public void PauseGame()
    {
        // Pause the game by setting the time scale to 0
        Time.timeScale = 0;

        // Pause all audio sources
        allAudioSources = FindObjectsOfType<AudioSource>();
        foreach (AudioSource audioSource in allAudioSources)
        {
            if (audioSource.isPlaying)
            {
                audioSource.Pause();
            }
        }

        //disable pause button and enable play button
        pauseButton.interactable = false;
        playButton.interactable = true;
    }

    // Method to resume the game and all audio
    public void ResumeGame()
    {
        // Resume the game by setting the time scale back to 1
        Time.timeScale = 1;

        // Resume all paused audio sources
        foreach (AudioSource audioSource in allAudioSources)
        {
            if (!audioSource.isPlaying)
            {
                audioSource.UnPause();
            }
        }

        //disable play button and enable pause button
        playButton.interactable = false;
        pauseButton.interactable = true;
    }

    // Method to toggle the button bar animation
    public void ToggleButtonBar()
    {
        if (!isButtonBarActive)
        {
            transitionAnim.SetTrigger("Toggle");
            isButtonBarActive = true;
        }
        else if (isButtonBarActive)
        {
            transitionAnim.SetTrigger("Untoggle");
            isButtonBarActive = false;
        }
    }
}
