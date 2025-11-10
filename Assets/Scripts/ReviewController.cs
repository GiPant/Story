using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.IO;

public class ReviewController : MonoBehaviour
{
    public TMPro.TextMeshProUGUI textComponent;
    public float textSpeed;
    public Image imageComponent; // Reference to the Image component for the question image
    public Sprite[] questionImages; // Array of sprites representing images for each question
    public GameObject recordingButton; // Reference to the button GameObject for recording
    public GameObject exitButton; // Reference to the button GameObject for recording
    public Sprite defaultButtonSprite; // Sprite for the button when not recording
    public Sprite recordingButtonSprite; // Sprite for the button when recording
    [SerializeField] AudioClip[] voiceLines;
    public GameObject image1;
    public GameObject image2;
    public GameObject image3;
    public GameObject image4;
    public GameObject inputField; // Reference to the input field GameObject
    public string LevelName;
    private string PlayerName = "Unknown Player";
    private Button recordButton; // Reference to the Button component on the recording button GameObject
    private bool isRecording = false;
    private bool startCompleted = false; // Flag to indicate whether the Start method has completed
    private bool beginTriggered = false; // Flag to indicate whether Begin has been triggered
    private string folderPath; // Path where the recordings folder will be created
    private string filePath; // Path where the recording will be saved
    private AudioClip recordedAudio; // Recorded audio clip
    private int recordingDuration = 10; // Maximum recording duration in seconds
    private int currentQuestionIndex = 0; // Index of the current question
    private List<float> responseTimes = new List<float>(); // List to store response times
    private DateTime startTime; // Start time for measuring response time

    private AudioSource audioSource; // Reference to the AudioSource component
    private float totalTime = 0.0f; // Total time taken to answer all questions

    // Start is called before the first frame update
    void Start()
    {
        // Get the Button component from the recording button GameObject
        recordButton = recordingButton.GetComponent<Button>();

        // Set up button click event
        recordButton.onClick.AddListener(ToggleRecording);

        // Create recordings folder based on the current date and time
        folderPath = Application.persistentDataPath + "/" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
        if (!System.IO.Directory.Exists(folderPath))
        {
            System.IO.Directory.CreateDirectory(folderPath);
        }

        // Add an AudioSource component for playing voice lines
        audioSource = gameObject.AddComponent<AudioSource>();

        // Mark the Start method as completed
        startCompleted = true;

        // Start typing the line if start is completed and begin is triggered
        if (startCompleted && beginTriggered)
        {
            StartCoroutine(TypeLine());
        }

    }

    // Coroutine to start the timer
    IEnumerator StartTimer()
    {
        yield return new WaitUntil(() => startCompleted); // Wait until start is completed
        startTime = DateTime.Now; // Start timing
    }

    // Method to calculate response time and record it
    void RecordResponseTime()
    {
        float responseTime = (float)(DateTime.Now - startTime).TotalSeconds; // Calculate response time
        responseTimes.Add(responseTime); // Add response time to the list
    }

    //method to type a string the text component
    public IEnumerator TypeLine()
    {
        // Wait for start to complete before proceeding
        while (!startCompleted)
        {
            yield return null;
        }

        // Disable recording button and grey it out
        recordButton.interactable = false;
        recordButton.image.color = Color.grey;

        // Clear text component before typing
        textComponent.text = "";

        string[] questions = {
            "Πότε διαδραματίζεται η ιστορία;",
            "Ποιοί είναι οι πρωταγωνιστές;",
            "Που διαδραματίζεται η ιστορία;",
            "Τι συμβαίνει στην αρχή της ιστορίας;",
            "Ποιο είναι το κύριο πρόβλημα της ιστορίας;",
            "Πως νιώθουν οι πρωταγωνιστές;",
            "Τι σκέφτονται οι πρωταγωνιστές;",
            "Τι κάνουν οι πρωταγωνιστές;",
            "Πως λύνεται το πρόβλημα;",
            "Πως τελειώνει η ιστορία;",
        };

        // Set image for current question
        imageComponent.sprite = questionImages[currentQuestionIndex];

        // Play the corresponding voice line
        if (currentQuestionIndex < voiceLines.Length)
        {
            float voiceVolume = PlayerPrefs.GetFloat("voiceVolume", 1.0f); // Get voice volume from PlayerPrefs
            audioSource.volume = voiceVolume;
            audioSource.clip = voiceLines[currentQuestionIndex];
            audioSource.Play();
        }

        foreach (char letter in questions[currentQuestionIndex].ToCharArray())
        {
            textComponent.text += letter;
            yield return new WaitForSeconds(textSpeed);
        }

        // Re-enable recording button and change its color back to normal
        recordButton.interactable = true;
        recordButton.image.color = Color.white;
    }

    // Toggle recording when the button is clicked
    void ToggleRecording()
    {
        if (isRecording)
        {
            // Stop recording
            StopRecording();
            RecordResponseTime(); // Record response time

            // Move to the next question
            currentQuestionIndex++;

            // Check if there are more questions
            if (currentQuestionIndex < questionImages.Length)
            {
                if (currentQuestionIndex == 1)
                {
                    unhideImages();
                }
                else
                {
                    hideImages();
                }
                StartCoroutine(TypeLine());
                StartCoroutine(StartTimer());
            }
            else
            {
                Debug.Log("All questions answered."); // No more questions
                                                      // Enable exit button
                SaveReportFile(); // Save report file
                exitButton.SetActive(true);
                recordButton.interactable = false;
                recordButton.image.color = Color.grey;
            }
        }
        else
        {
            // Start recording
            StartRecording();
        }

        // Toggle recording status
        isRecording = !isRecording;

        // Change button sprite
        recordButton.image.sprite = isRecording ? recordingButtonSprite : defaultButtonSprite;
    }

    // Start recording audio
    void StartRecording()
    {
        // Start recording logic
        Debug.Log("Recording started...");

        // Start recording audio
        recordedAudio = Microphone.Start(null, false, recordingDuration, 44100);
    }

    public void ExitReview()
    {
        // Load the main menu scene
        SceneManager.LoadScene("Main Menu");
    }

    // Stop recording audio and save to file
    void StopRecording()
    {
        // Stop recording logic
        Debug.Log("Recording stopped.");

        // End recording audio
        Microphone.End(null);

        // Save recorded audio to a WAV file with a filename based on the current question index
        SaveAudioClipToFile(recordedAudio, "Question_" + currentQuestionIndex);
    }

    // Save recorded audio to a WAV file
    void SaveAudioClipToFile(AudioClip audioClip, string filename)
    {
        // Convert AudioClip to WAV format and save to file inside the recordings folder
        filePath = folderPath + "/" + filename + ".wav";
        SavWav.Save(filePath, audioClip);
        Debug.Log("Recording saved to: " + filePath);
    }

    // Method to save report file
    void SaveReportFile()
    {
        string reportFilePath = folderPath + "/report.yml"; // Report file path
        using (StreamWriter writer = new StreamWriter(reportFilePath))
        {
            writer.WriteLine(PlayerName); // Assuming the player's name is stored in PlayerPrefs
            writer.WriteLine(LevelName); // Write the level name
            writer.WriteLine(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")); // Write current date and time

            // Write placeholders for each question
            for (int i = 1; i <= 9; i++)
            {
                writer.WriteLine($"Ερώτηση {i}:");
            }

            // Write response times for each question
            for (int i = 0; i < responseTimes.Count; i++)
            {
                writer.WriteLine($"Χρόνος {i + 1}: {responseTimes[i]}");
            }
            calculateTotalTime(); // Calculate total time
            writer.WriteLine($"Συνολικός Χρόνος: {totalTime:F2}"); // Write total time with 2 decimal places
            writer.WriteLine("Σωστές Απαντήσεις: 0/9"); // Placeholder for correct answers
        }
        Debug.Log("Report saved to: " + reportFilePath);
    }

    void unhideImages()
    {
        // Unhide the images
        image1.SetActive(true);
        image2.SetActive(true);
        image3.SetActive(true);
        image4.SetActive(true);
    }

    void hideImages()
    {
        // Hide the images
        image1.SetActive(false);
        image2.SetActive(false);
        image3.SetActive(false);
        image4.SetActive(false);
    }

    public void setPlayerName()
    {
        if (inputField.GetComponent<TMPro.TMP_InputField>().text != "")
        {
            PlayerName = inputField.GetComponent<TMPro.TMP_InputField>().text;
        }
        else
        {
            PlayerName = "Unknown Player";
        }
    }

    public void retell(string levelName)
    {
        if (Directory.Exists(folderPath))
        {
            Directory.Delete(folderPath, true);
            Debug.Log("Folder deleted: " + folderPath);
        }
        else
        {
            Debug.Log("Folder not found: " + folderPath);
        }
        SceneManager.LoadScene(levelName);
    }

    // Method to begin the review process
    public void Begin()
    {
        beginTriggered = true;
        if (startCompleted)
        {
            StartCoroutine(TypeLine());
            StartCoroutine(StartTimer());
        }
    }

    void calculateTotalTime()
    {
        foreach (float time in responseTimes)
        {
            totalTime += time;
        }
    }
}
