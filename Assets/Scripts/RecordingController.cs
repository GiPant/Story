using UnityEngine;
using UnityEngine.UI;

public class RecordingController : MonoBehaviour
{
    public GameObject buttonObject; // Reference to the button GameObject
    private Button button; // Reference to the Button component on the button GameObject
    private bool isRecording = false;
    private string filePath; // Path where the recording will be saved
    private AudioClip recordedAudio; // Recorded audio clip
    private int recordingDuration = 10; // Maximum recording duration in seconds

    void Start()
    {
        // Get the Button component from the button GameObject
        button = buttonObject.GetComponent<Button>();

        // Set up button click event
        button.onClick.AddListener(ToggleRecording);
    }

    void ToggleRecording()
    {
        if (isRecording)
        {
            // Stop recording
            StopRecording();
        }
        else
        {
            // Start recording
            StartRecording();
        }

        // Toggle recording status
        isRecording = !isRecording;
    }

    void StartRecording()
    {
        // Start recording logic
        Debug.Log("Recording started...");

        // Start recording audio
        recordedAudio = Microphone.Start(null, false, recordingDuration, 44100);
    }

    void StopRecording()
    {
        // Stop recording logic
        Debug.Log("Recording stopped.");

        // End recording audio
        Microphone.End(null);

        // Save recorded audio to a WAV file
        SaveAudioClipToFile(recordedAudio);
    }

    void SaveAudioClipToFile(AudioClip audioClip)
    {
        // Convert AudioClip to WAV format and save to file
        filePath = Application.persistentDataPath + "/recorded_audio.wav";
        SavWav.Save(filePath, audioClip);
        Debug.Log("Recording saved to: " + filePath);
    }
}
