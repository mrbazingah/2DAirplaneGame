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

    public void LoadSettings()
    {
        SceneManager.LoadScene("Settings");
    }

    public void LoadHighscoreLoading()
    {
        SceneManager.LoadScene("HighscoreLoading");
    }

    public void LoadSurvivalHighscore()
    {
        SceneManager.LoadScene("SurvivalHighscore");
    }

    public void LoadHardcoreHighscore()
    {
        SceneManager.LoadScene("HardcoreHighscore");
    }

    public void LoadGame()
    {
        gameManager = FindObjectOfType<GameManager>();

        if (gameManager != null)
        {
            gameManager.ResetLives();
            gameManager.ResetCountdown();
        }

        SceneManager.LoadScene("MainGame");
    }

    public void LoadBossBattleLoadingScene()
    {
        SceneManager.LoadScene("BossBattleLoading");
    }

    public void LoadBossBattle()
    {
        gameManager = FindObjectOfType<GameManager>();

        if (gameManager != null)
        {
            gameManager.ResetLives();
            gameManager.ResetCountdown();
        }

        SceneManager.LoadScene("BossBattle");
    }

    public void LoadGameOver()
    {
        SceneManager.LoadScene("GameOver");
    }

    public void LoadHardcoreGameOver()
    {
        SceneManager.LoadScene("HardcoreGameOver");
    }

    public void LoadEndgameGameOver()
    {
        SceneManager.LoadScene("EndgameGameOver");
    }

    public void LoadBossBattleGameOver()
    {
        SceneManager.LoadScene("BossBattleGameOver");
    }

    public void LoadWin()
    {
        SceneManager.LoadScene("Win");
    }

    public void Quit()
    {
        Application.Quit();
    }
}
