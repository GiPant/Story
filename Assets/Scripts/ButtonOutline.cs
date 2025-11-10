using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class ButtonOutline : MonoBehaviour
{
    [SerializeField] Button checkButton;
    [SerializeField] Button crossButton;
    [SerializeField] Sprite checkImage;
    [SerializeField] Sprite checkImage2;
    [SerializeField] Sprite crossImage;
    [SerializeField] Sprite crossImage2;

    void Start()
    {
        checkButton.onClick.AddListener(CheckButton);
        crossButton.onClick.AddListener(CrossButton);
    }

    public void CheckButton()
    {
        checkButton.image.sprite = checkImage2;
        crossButton.image.sprite = crossImage;
    }

    public void CrossButton()
    {
        checkButton.image.sprite = checkImage;
        crossButton.image.sprite = crossImage2;
    }
}
