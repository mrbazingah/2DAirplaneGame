using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonClick : MonoBehaviour
{
    public void PlaySound()
    {
        AudioManager audioManager;
        audioManager = FindObjectOfType<AudioManager>();
        audioManager?.PlayButtonClickSFX();
    }
}
