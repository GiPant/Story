using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class Dialogue2 : MonoBehaviour
{
    public TextMeshProUGUI textComponent;
    public string[] lines;
    public float defaultDelayTime;
    [SerializeField] private AudioClip[] voiceLines;
    [SerializeField] private AudioClip[] splitVoiceLines;

    private AudioSource audioSource;
    private int index;
    private bool right = false;
    [SerializeField] Button rightButton;
    [SerializeField] Button leftButton;

    // Start is called before the first frame update
    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.volume = PlayerPrefs.GetFloat("voiceVolume", 1.0f); // Default to full volume if not set
        textComponent.text = string.Empty;
        StartDialogue();
        if (PlayerPrefs.GetInt("showDialogues") == 0)
        {
            //move the dialogue off screen
            gameObject.transform.position = new Vector3(0, 3000, 0);
        }
    }

    // Update is called once per frame
    void Update()
    {
        // if (Input.GetKeyDown(KeyCode.Space))
        // {
        //     if (textComponent.text == lines[index])
        //     {
        //         NextLine();
        //     }
        //     else
        //     {
        //         StopAllCoroutines();
        //         textComponent.text = lines[index];
        //     }
        // }
    }

    void StartDialogue()
    {
        index = 0;
        StartCoroutine(TypeLine());
    }

    void NextLine()
    {
        if (index < lines.Length - 1)
        {
            index++;
            textComponent.text = string.Empty;
            StartCoroutine(TypeLine());
            if (index == 1 || index == 2 || index == 3 || index == 4 || index == 6 || index == 14 || index == 15)
            {
                SceneController.instance.NextScene();
            }
            else if (index == 10)
            {
                if (right)
                {
                    SceneController.instance.LoadSpecificScene("Level 2_7");
                }
                else if (!right)
                {
                    SceneController.instance.LoadSpecificScene("Level 2_6");
                }
            }
            else if (index == 12)
            {
                SceneController.instance.LoadSpecificScene("Level 2_8");
            }
            else if (index == 16)
            {
                SceneController.instance.NextScene();
            }
        }
    }

    IEnumerator TypeLine()
    {
        // Play the corresponding voice line
        if (index < voiceLines.Length)
        {
            audioSource.clip = voiceLines[index];
            audioSource.Play();

            // Calculate the text speed based on the voice line duration
            float voiceLineDuration = voiceLines[index].length;
            float textLength = lines[index].Length;
            float textSpeed = voiceLineDuration / textLength;

            for (int i = 0; i < lines[index].Length; i++)
            {
                textComponent.text += lines[index][i];
                yield return new WaitForSeconds(textSpeed);
            }
        }
        else
        {
            // If no voice line, use default text speed
            float textSpeed = 0.05f; // Default text speed
            for (int i = 0; i < lines[index].Length; i++)
            {
                textComponent.text += lines[index][i];
                yield return new WaitForSeconds(textSpeed);
            }
        }

        // Wait for a brief delay after typing out the line
        yield return new WaitForSeconds(defaultDelayTime);

        // Check if index is 16, and if so, center the text
        if (index == 16)
        {
            textComponent.alignment = TMPro.TextAlignmentOptions.Center;
        }
        else
        {
            // Reset the text alignment to its default
            textComponent.alignment = TMPro.TextAlignmentOptions.MidlineLeft;
        }

        if (index == 9)
        {
            yield return new WaitForSeconds(1);
            rightButton.gameObject.SetActive(true);
            leftButton.gameObject.SetActive(true);
        }

        if (index != 9)
        {
            NextLine();
        }
    }

    public void RightButton()
    {
        right = true;
        lines[10] = "Το παπάκι αποφασίζει να ακολουθήσει το δεξί μονοπάτι. Καθώς περπατάει, παρατηρεί μια οικογένεια σκίουρων να παίζει στο δάσος.";
        voiceLines[10] = splitVoiceLines[1];
        rightButton.gameObject.SetActive(false);
        leftButton.gameObject.SetActive(false);
        NextLine();
    }

    public void LeftButton()
    {
        right = false;
        lines[10] = "Το παπάκι αποφασίζει να πάρει το αριστερό μονοπάτι. Καθώς περπατάει, παρατηρεί μια οικογένεια λαγών που παίζουν στο δάσος.";
        voiceLines[10] = splitVoiceLines[0];
        rightButton.gameObject.SetActive(false);
        leftButton.gameObject.SetActive(false);
        NextLine();
    }
}
