using UnityEngine;

public class ButtonClick : MonoBehaviour
{
    [SerializeField] GameObject audioManagerPrefab; 

    AudioManager audioManager;

    public void PlaySound()
    {
        audioManager = FindObjectOfType<AudioManager>();
        audioManager?.PlayButtonClickSFX();
    }

    void Update()
    {
        if (audioManager == null)
        {
            audioManager = FindObjectOfType<AudioManager>();
            if (audioManager == null)
            {
                Instantiate(audioManagerPrefab);
            }
        }
    }
}
