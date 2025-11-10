using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Dialogue1 : MonoBehaviour
{
    public TextMeshProUGUI textComponent;
    public string[] lines;
    public float defaultDelayTime;
    [SerializeField] private AudioClip[] voiceLines;

    private AudioSource audioSource;
    private int index;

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
            if (index == 3 || index == 4 || index == 6 || index == 8 || index == 10 || index == 12 || index == 14 || index == 15)
            {
                SceneController.instance.NextScene();
            }
            else if (index == 16)
            {
                SceneController.instance.NextScene();
                Destroy(gameObject);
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

        // Move to the next line if there is one
        NextLine();
    }
}
