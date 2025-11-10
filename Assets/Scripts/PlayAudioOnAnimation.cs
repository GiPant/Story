using UnityEngine;

public class PlayAudioOnAnimation : MonoBehaviour
{
    public AudioSource audioSource;

    private float sfxVolume;

    void Start()
    {
        // Get the sfxVolume from PlayerPrefs, default to 1 if it doesn't exist
        sfxVolume = PlayerPrefs.GetFloat("sfxVolume", 1.0f);

        // Apply the volume to the audio source if it exists
        if (audioSource != null)
        {
            audioSource.volume = sfxVolume;
        }
    }

    public void PlayAudio()
    {
        if (audioSource != null)
        {
            // Ensure the volume is set before playing
            audioSource.volume = sfxVolume;
            audioSource.Play();
            Debug.Log("Playing audio with volume: " + sfxVolume);
        }

        if (audioSource == null)
        {
            Debug.LogWarning("No audio source attached to " + gameObject.name);
        }
    }

    public void StopAudio()
    {
        if (audioSource != null)
        {
            audioSource.Stop();
        }
    }
}
