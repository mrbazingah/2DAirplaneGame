using UnityEngine;

public class ButtonClick : MonoBehaviour
{
    [SerializeField] GameObject audioManagerPrefab; 

    AudioManager audioManager;

    bool isLoadingScene;

    public void PlaySound()
    {
        audioManager = FindObjectOfType<AudioManager>();
        audioManager?.PlayButtonClickSFX();
    }

    public void SetIsLoadingScene()
    {
        isLoadingScene = true;
    }

    void Update()
    {
        if (isLoadingScene) { return; }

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
