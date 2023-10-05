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

        int numberOfGameSessions = FindObjectsOfType<GameManager>().Length;
        if (numberOfGameSessions > 1)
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

        if (lives < 1)
        {
            SceneManager.LoadScene("GameOver");
        }
    }

    public void ResetLives()
    {
        lives = livesAtStart;
    }

    public void ResetGame()
    {
        lives = livesAtStart;
        livesText.text = lives.ToString();

        gameCountdown = gameCountDownAtStart;
        gameCountdownText.enabled = true;
        gameCountdownText.text = gameCountdown.ToString();

        timerManager.StopTimer();
        timerManager.ResetTimer();
    }

    public bool ReturnGameStarted()
    {
        return gameStarted;
    }
}
