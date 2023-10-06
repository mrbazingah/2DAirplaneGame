using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    GameManager gameManager;

    private void Awake()
    {
        gameManager = FindObjectOfType<GameManager>();
    }

    public void LoadStart()
    {
        SceneManager.LoadScene("Start");
    }

    public void LoadGame()
    {
        gameManager = FindObjectOfType<GameManager>();

        SceneManager.LoadScene("Game");
        gameManager.ResetLives();
    }

    public void Quit()
    {
        Application.Quit();
    }
}
