using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public void LoadDynaimcScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void ResetGame(GameManager gameManager)
    {
        gameManager = FindObjectOfType<GameManager>();

        if (gameManager != null)
        {
            gameManager.ResetLives();
            gameManager.ResetCountdown();
        }
    }

    public void Quit()
    {
        Application.Quit();
    }
}
