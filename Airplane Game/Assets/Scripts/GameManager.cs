using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    #region Variables
    [Header("Lives")]
    [SerializeField] int lives;
    [SerializeField] TextMeshProUGUI livesText;
    [Header("Countdown")]
    [SerializeField] int gameCountdown;
    [SerializeField] TextMeshProUGUI gameCountdownText;
    [Header("Pause Menu")]
    [SerializeField] GameObject pauseCanvas;

    bool gameStarted = false;
    bool countingDown = false;
    int gameCountDownAtStart;
    int livesAtStart;

    TimerManager timerManager;
    #endregion

    private void Awake()
    {
        timerManager = FindObjectOfType<TimerManager>();

        gameCountDownAtStart = gameCountdown;
        livesAtStart = lives;

        gameCountdownText.text = gameCountdown.ToString();
        livesText.text = lives.ToString();

        pauseCanvas.SetActive(false);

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

        if (Input.GetKeyDown(KeyCode.Escape) && !pauseCanvas.activeInHierarchy && SceneManager.GetActiveScene().name != "GameOver")
        {
            OpenPauseMenu();
        }
        else if (Input.GetKeyDown(KeyCode.Escape) && pauseCanvas.activeInHierarchy)
        {
            ClosePauseMenu();
        }

        CountdownTillStart();
    }

    #region Countdown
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
    #endregion

    #region Pause Menu
    void OpenPauseMenu()
    {
        pauseCanvas.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ClosePauseMenu()
    {
        pauseCanvas.SetActive(false);
        Time.timeScale = 1f;
    }
    #endregion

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

    #region Reset
    public void ResetLives()
    {
        lives = livesAtStart;
        livesText.text = lives.ToString();
        Debug.Log("Lives reset");
    }

    public void ResetCountdown()
    {
        gameCountdown = gameCountDownAtStart;
        gameCountdownText.text = gameCountdown.ToString();
        gameCountdownText.enabled = true;
    }

    public void ResetGame()
    {
        gameCountdownText.text = gameCountdown.ToString();

        timerManager = FindObjectOfType<TimerManager>();

        timerManager.StopTimer();
        timerManager.ResetTimer();
    }
    #endregion

    public bool ReturnGameStarted()
    {
        return gameStarted;
    }
}
