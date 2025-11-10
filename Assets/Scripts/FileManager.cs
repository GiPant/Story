using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class FileManager : MonoBehaviour
{
    public GameObject folderButtonPrefab; // Prefab for folder buttons
    public Transform folderButtonContainer; // Container for folder buttons
    public TMP_Text reportText; // Text element for displaying report
    private string levelName = ""; // Name of the level

    private string selectedFolder;
    private List<string> recordings = new List<string>(); // List to store paths of recordings

    void Start()
    {
        DisplayFolderList();
    }

    void DisplayFolderList()
    {
        // Get all directories in the persistent data path
        DirectoryInfo directory = new DirectoryInfo(Application.persistentDataPath);
        DirectoryInfo[] folders = directory.GetDirectories();

        // Clear existing folder buttons
        foreach (Transform child in folderButtonContainer)
        {
            Destroy(child.gameObject);
        }

        GameObject firstFolderButton = null;

        // Create a button for each folder
        foreach (DirectoryInfo folder in folders)
        {
            GameObject button = Instantiate(folderButtonPrefab, folderButtonContainer);
            button.GetComponentInChildren<TMP_Text>().text = folder.Name;

            // Add listener to the folder button
            button.GetComponent<Button>().onClick.AddListener(() => OnFolderSelected(folder.Name));

            // Set the first folder button
            if (firstFolderButton == null)
            {
                firstFolderButton = button;
            }
        }

        // Preselect the first folder button if it exists
        if (firstFolderButton != null)
        {
            firstFolderButton.GetComponent<Button>().onClick.Invoke();
        }
    }

    public void OnFolderSelected(string folderName)
    {
        selectedFolder = folderName;
        string folderPath = Path.Combine(Application.persistentDataPath, selectedFolder);
        string[] recordingPaths = Directory.GetFiles(folderPath, "*.wav");
        recordings = new List<string>(recordingPaths);

        DisplayReport(Path.Combine(folderPath, "report.yml"));
    }



    void DisplayReport(string reportPath)
    {
        // Check if the report file exists
        if (!File.Exists(reportPath))
        {
            Debug.LogError("Report file not found.");
            reportText.text = "Δεν βρέθηκε αρχείο αναφοράς.";
            return;
        }

        // Read all lines from the report file
        string[] lines = File.ReadAllLines(reportPath);

        // Ensure there are at least 3 lines (player name, level number, date and time)
        if (lines.Length < 3)
        {
            Debug.LogError("Report file is not in the expected format.");
            return;
        }

        // Extract player name, level number, and date and time
        string playerName = lines[0];
        string levelNumber = lines[1];
        string dateAndTime = lines[2];
        string score = "0";
        string totalTime = "???";


        // Convert level number to level name
        string levelName;
        switch (levelNumber)
        {
            case "Level 1":
                levelName = "Τα Τρία Γουρουνάκια";
                break;
            case "Level 2":
                levelName = "Το Ασχημόπαπο";
                break;
            default:
                levelName = "Άγνωστο";
                break;
        }

        // Display player name, level name, and date and time
        reportText.text = $"Όνομα: {playerName}\nΠαραμύθι: {levelName}\nΗμερομηνία: {dateAndTime}\n\n";

        // Display grading for each question
        for (int i = 1; i <= 9; i++)
        {
            string questionLine = $"Ερώτηση {i}:";
            string grade = "Χωρίς Αξιολόγηση"; // Default value if grade is not found
            string timeLine = $"Χρόνος {i}:";
            string time = "???";
            string totalTimeLine = $"Συνολικός Χρόνος: {i}";
            string scoreLine = $"Σωστές Απαντήσεις: {i}/9";

            // Search for the line corresponding to the question
            foreach (string line in lines)
            {
                if (line.StartsWith(questionLine))
                {
                    string numb = line.Substring(questionLine.Length).Trim(); // Extract grade
                    if (numb == "1")
                    {
                        grade = "Σωστή";
                        score = (int.Parse(score) + 1).ToString();
                    }
                    else if (numb == "0")
                    {
                        grade = "Λάθος";
                    }
                    break;
                }
            }

            // Search for the line corresponding to the response time
            foreach (string line in lines)
            {
                if (line.StartsWith(timeLine))
                {
                    time = line.Substring(timeLine.Length).Trim(); // Extract response time
                    // time to be displayed with 2 decimal places
                    time = float.Parse(time).ToString("F2");

                    break;
                }
            }

            // Search for the line corresponding to the total response time
            foreach (string line in lines)
            {
                if (line.StartsWith(totalTimeLine))
                {
                    totalTime = line.Substring(totalTimeLine.Length).Trim(); // Extract response time
                    // time to be displayed with 2 decimal places
                    totalTime = float.Parse(time).ToString("F2");

                    break;
                }
            }

            // Search for the line corresponding to the score
            foreach (string line in lines)
            {
                if (line.StartsWith(scoreLine))
                {
                    score = line.Substring(scoreLine.Length).Trim(); // Extract score
                    break;
                }
            }

            // Append the grading information to the report text
            reportText.text += $"{questionLine} {grade}     Χρόνος: {time}\n";
        }
        reportText.text += $"Συνολικός Χρόνος: {totalTime}\n";
        reportText.text += $"Σωστές Απαντήσεις: {score}/9\n\n";
    }


    public void PlayRecording(int questionNumber)
    {
        string recordingName = $"Question_{questionNumber}.wav";
        string recordingPath = Path.Combine(Application.persistentDataPath, selectedFolder, recordingName);

        if (File.Exists(recordingPath))
        {
            // Load the audio clip from the recording path
            AudioClip audioClip = LoadAudioClip(recordingPath);

            if (audioClip != null)
            {
                // Create a new game object to play the audio
                GameObject audioPlayer = new GameObject("AudioPlayer");
                AudioSource audioSource = audioPlayer.AddComponent<AudioSource>();

                // Play the audio clip
                audioSource.clip = audioClip;
                audioSource.Play();

                // Log that the recording is being played
                Debug.Log("Playing recording: " + recordingName);
            }
            else
            {
                Debug.LogError("Failed to load audio clip: " + recordingName);
            }
        }
        else
        {
            Debug.LogError("Recording not found: " + recordingName);
        }
    }

    public void gradeRecording(int questionNumber, bool correct)
    {
        // Get the path to the report file
        string reportPath = Path.Combine(Application.persistentDataPath, selectedFolder, "report.yml");

        // Check if the report file exists
        if (File.Exists(reportPath))
        {
            // Read all lines from the report file
            string[] lines = File.ReadAllLines(reportPath);

            // Find the line corresponding to the question
            string questionLine = $"Ερώτηση {questionNumber}:";

            // Iterate through the lines to find and replace the existing response for the question
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].StartsWith(questionLine))
                {
                    // Overwrite the existing response with the new one
                    lines[i] = $"{questionLine} {(correct ? 1 : 0)}";
                    break;
                }
            }

            // Write the modified lines back to the report file
            File.WriteAllLines(reportPath, lines);

            // Display the updated report
            DisplayReport(reportPath);
        }
        else
        {

            Debug.LogError("Report file not found.");
        }
    }


    private AudioClip LoadAudioClip(string path)
    {
        // Load the audio clip from the specified path
        return WavUtility.ToAudioClip(path);
    }


    public void gradeRecordingPressed(int number)
    {
        switch (number)
        {
            case 1:
                gradeRecording(1, true);
                break;
            case 2:
                gradeRecording(1, false);
                break;
            case 3:
                gradeRecording(2, true);
                break;
            case 4:
                gradeRecording(2, false);
                break;
            case 5:
                gradeRecording(3, true);
                break;
            case 6:
                gradeRecording(3, false);
                break;
            case 7:
                gradeRecording(4, true);
                break;
            case 8:
                gradeRecording(4, false);
                break;
            case 9:
                gradeRecording(5, true);
                break;
            case 10:
                gradeRecording(5, false);
                break;
            case 11:
                gradeRecording(6, true);
                break;
            case 12:
                gradeRecording(6, false);
                break;
            case 13:
                gradeRecording(7, true);
                break;
            case 14:
                gradeRecording(7, false);
                break;
            case 15:
                gradeRecording(8, true);
                break;
            case 16:
                gradeRecording(8, false);
                break;
            case 17:
                gradeRecording(9, true);
                break;
            case 18:
                gradeRecording(9, false);
                break;
            default:
                Debug.LogError("Invalid question number.");
                break;
        }
    }

}
