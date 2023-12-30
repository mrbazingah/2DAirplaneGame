using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    AudioManager audioManager;

    public void LoadDynaimcScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void DestroyAudioManager()
    {
        audioManager = FindObjectOfType<AudioManager>();

        audioManager?.DestroyOnLoad();
    }

    public void ResetGame(GameManager gameManager)
    {
        gameManager = FindObjectOfType<GameManager>();

        gameManager?.ResetLives();
        gameManager?.ResetCountdown();
    }

    public void Quit()
    {
        Application.Quit();
    }
}
