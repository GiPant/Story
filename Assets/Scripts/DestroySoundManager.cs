using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DestroySoundManager : MonoBehaviour
{
    public void DestroySoundManagerObject()
    {
        SoundManager.instance.DestroyInstance();
    }
}
