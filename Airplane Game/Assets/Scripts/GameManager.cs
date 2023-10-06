using Newtonsoft.Json.Bson;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("Lives")]
    [SerializeField] int lives;
    [SerializeField] TextMeshProUGUI livesText;
    [Header("Countdown")]
    [SerializeField] int gameCountdown;
    [SerializeField] TextMeshProUGUI gameCountdownText;

    bool gameStarted = false;
    bool countingDown = false;
    int gameCountDownAtStart;
    int livesAtStart;

    TimerManager timerManager;

    private void Awake()
    {
        timerManager = FindObjectOfType<TimerManager>();

        gameCountDownAtStart = gameCountdown;
        livesAtStart = lives;

        gameCountdownText.text = gameCountdown.ToString();
        livesText.text = lives.ToString();

        int numberOfGameManagers = FindObjectsOfType<GameManager>().Length;
        if (numberOfGameManagers > 1)
        {
            gameObject.SetActive(false);
            Destroy(gameObject);
        }
        else
        {
            DontDestroyOnLoad(gameObject);
        }
    }

    void Update()
    {
        if (SceneManager.GetActiveScene().name == "Start")
        {
            Destroy(gameObject);
        }
        else if (SceneManager.GetActiveScene().name == "Game" && gameCountdown > 0)
        {
            gameCountdownText.enabled = true;
        }

        CountdownTillStart();
    }

    void CountdownTillStart()
    {
        if (gameCountdown > 0 && !countingDown)
        {
            gameStarted = false;
            StartCoroutine(BeginCountDown());
        }
        else if (gameCountdown <= 0 && !gameStarted)
        {
            gameStarted = true;
            gameCountdownText.enabled = false;
            timerManager.BeginTimer();
        }
    }

    IEnumerator BeginCountDown()
    {
        countingDown = true;

        yield return new WaitForSeconds(1);

        gameCountdown--;
        gameCountdownText.text = gameCountdown.ToString();

        countingDown = false;
    }

    public void LoseLife()
    {
        lives--;
        livesText.text = lives.ToString();

        Debug.Log("Life Lost");

        if (lives <= 0)
        {
            SceneManager.LoadScene("GameOver");
            timerManager.StopTimer();
        }
    }

    public void ResetLives()
    {
        lives = livesAtStart;
        livesText.text = lives.ToString();
        Debug.Log("Lives reset");
    }

    public void ResetGame()
    {
        gameCountdown = gameCountDownAtStart;
        gameCountdownText.enabled = true;
        gameCountdownText.text = gameCountdown.ToString();

        timerManager = FindObjectOfType<TimerManager>();

        timerManager.StopTimer();
        timerManager.ResetTimer();
    }

    public bool ReturnGameStarted()
    {
        return gameStarted;
    }
}
