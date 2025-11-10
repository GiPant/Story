using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;
    [SerializeField] AudioClip[] music;
    [SerializeField] AudioSource musicSource;

    private string currentScene;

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

    private void Start()
    {
        // Play music based on the initial scene
        currentScene = SceneManager.GetActiveScene().name;
        PlayMusic(currentScene);

        // Subscribe to scene change events
        SceneManager.activeSceneChanged += OnSceneChanged;
    }

    private void Update()
    {
        // Update music volume
        musicSource.volume = PlayerPrefs.GetFloat("musicVolume");
    }

    private void PlayMusic(string scene)
    {
        musicSource.volume = PlayerPrefs.GetFloat("musicVolume");

        if (scene == "Main Menu" && (musicSource.clip != music[0] || !musicSource.isPlaying))
        {
            musicSource.clip = music[0];
            musicSource.Play();
        }

        if ((scene == "Grading" || scene == "Level 1_12" || scene == "Level 2_12"))
        {
            musicSource.Stop();
        }

        if (scene == "Level 1" && (musicSource.clip != music[1] || !musicSource.isPlaying))
        {
            musicSource.clip = music[1];
            musicSource.Play();
        }

        if (scene == "Level 2" && (musicSource.clip != music[2] || !musicSource.isPlaying))
        {
            musicSource.clip = music[2];
            musicSource.Play();
        }
    }

    private void OnSceneChanged(Scene previousScene, Scene newScene)
    {
        currentScene = newScene.name;
        PlayMusic(currentScene);
    }

    private void OnDestroy()
    {
        // Unsubscribe from scene change events
        SceneManager.activeSceneChanged -= OnSceneChanged;
    }

    public void DestroyInstance()
    {
        Destroy(gameObject);
    }
}
