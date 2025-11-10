using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MainMenu : MonoBehaviour
{
    [SerializeField] Slider musicSlider;
    [SerializeField] Slider sfxSlider;
    [SerializeField] Slider voiceSlider;
    [SerializeField] Toggle dialoguesToggle;

    public void QuitGame()
    {
        // Quit the game
        Application.Quit();
    }

    public void Grading()
    {
        // Load the grading scene
        UnityEngine.SceneManagement.SceneManager.LoadScene("Grading");
    }

    void Start()
    {
        InitializeSettings();
        InitializeSliders();

        // Add listeners to sliders to update volume dynamically
        musicSlider.onValueChanged.AddListener(delegate { UpdateMusicVolume(); });
        sfxSlider.onValueChanged.AddListener(delegate { UpdateSFXVolume(); });
        voiceSlider.onValueChanged.AddListener(delegate { UpdateVoiceVolume(); });
        dialoguesToggle.isOn = PlayerPrefs.GetInt("showDialogues") == 1 ? true : false;
    }

    private void InitializeSettings()
    {
        if (!PlayerPrefs.HasKey("musicVolume"))
        {
            PlayerPrefs.SetFloat("musicVolume", 1);
        }

        if (!PlayerPrefs.HasKey("sfxVolume"))
        {
            PlayerPrefs.SetFloat("sfxVolume", 1);
        }

        if (!PlayerPrefs.HasKey("voiceVolume"))
        {
            PlayerPrefs.SetFloat("voiceVolume", 1);
        }

        if (!PlayerPrefs.HasKey("showDialogues"))
        {
            PlayerPrefs.SetInt("showDialogues", 1);
        }

    }

    private void InitializeSliders()
    {
        musicSlider.value = PlayerPrefs.GetFloat("musicVolume");
        sfxSlider.value = PlayerPrefs.GetFloat("sfxVolume");
        voiceSlider.value = PlayerPrefs.GetFloat("voiceVolume");
    }

    private void UpdateMusicVolume()
    {
        float volume = musicSlider.value;
        PlayerPrefs.SetFloat("musicVolume", volume);
    }

    private void UpdateSFXVolume()
    {
        float volume = sfxSlider.value;
        // Update SFX volume accordingly
        PlayerPrefs.SetFloat("sfxVolume", volume);
    }

    private void UpdateVoiceVolume()
    {
        float volume = voiceSlider.value;
        // Update voice volume accordingly
        PlayerPrefs.SetFloat("voiceVolume", volume);
    }

    public void ToggleDialogues(bool showDialogues)
    {
        if (showDialogues)
        {
            PlayerPrefs.SetInt("showDialogues", 1);
        }
        else
        {
            PlayerPrefs.SetInt("showDialogues", 0);
        }
    }
}
