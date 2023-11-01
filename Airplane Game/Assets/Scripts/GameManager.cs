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
    [SerializeField] float deathDelay;
    [Header("Countdown")]
    [SerializeField] int gameCountdown;
    [SerializeField] TextMeshProUGUI gameCountdownText;
    [Header("Pause Menu")]
    [SerializeField] GameObject pauseCanvas;

    bool gameStarted = false;
    bool countingDown = false;
    bool bossIsDead;
    bool bossSequenceStarted;
    int gameCountDownAtStart;
    int livesAtStart;

    TimerManager timerManager;
    SceneLoader sceneLoader;
    BossHealthBar bossHealthBar;
    EnemyBoss boss;
    #endregion

    void Awake()
    {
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

        timerManager = FindObjectOfType<TimerManager>();
        sceneLoader = FindObjectOfType<SceneLoader>();
        bossHealthBar = FindObjectOfType<BossHealthBar>();
        boss = FindObjectOfType<EnemyBoss>();
    }

    void Update()
    {
        if (SceneManager.GetActiveScene().name == "Start")
        {
            gameObject.SetActive(false);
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
        StartBossSequence();
        UpdateCursor();

        if (boss != null)
        {
            float bossHealth = bossHealthBar.GetHealth();
            if (bossHealth <= 0 && !bossIsDead)
            {
                ProccessWin();
            }
        }
    }

    void UpdateCursor()
    {
        if (SceneManager.GetActiveScene().name == "Game" || SceneManager.GetActiveScene().name == "BossFight")
        {
            Cursor.visible = false;
        }
        else
        {
            Cursor.visible = true;
        }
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
        Time.timeScale = 0;
        gameStarted = false;
    }

    public void ClosePauseMenu()
    {
        pauseCanvas.SetActive(false);
        Time.timeScale = 1;

        ResetCountdown();
        timerManager.StopTimer();
    }
    #endregion

    public void LoseLife()
    {
        lives--;
        livesText.text = lives.ToString();

        if (lives <= 0)
        {
            SceneManager.LoadScene("GameOver");
            timerManager.StopTimer();
        }
    }

    #region Boss
    void StartBossSequence()
    {
        float elpasedTime = timerManager.ReturnTime();

        if (elpasedTime >= 300 && SceneManager.GetActiveScene().name != "BossBattle" && !bossSequenceStarted)
        {
            StartCoroutine(StartBossDelay());
        }
        else
        {
            bossSequenceStarted = false;
        }
    }

    IEnumerator StartBossDelay()
    {
        timerManager.StopTimer();

        bossSequenceStarted = true;

        yield return new WaitForSeconds(3);

        sceneLoader.LoadBossBattleLoadingScene();
        gameObject.SetActive(false);
        Destroy(gameObject);
    }

    void ProccessWin()
    {
        StartCoroutine(boss.ProccessDeath());
        bossIsDead = true;
    }
    #endregion

    #region Reset
    public void ResetLives()
    {
        lives = livesAtStart;
        livesText.text = lives.ToString();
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
