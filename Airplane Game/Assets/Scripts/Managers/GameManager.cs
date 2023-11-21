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
    [SerializeField] bool gameStarted = false;
    [Space]
    [SerializeField] float timeScale;

    //Game
    bool countingDown = false;
    bool pauseMenuIsActive;
    bool countDownIsDone;
    int gameCountDownAtStart;
    int livesAtStart;
    //Gamemode
    bool isSurvival;
    bool isEndgame;
    //Boss
    bool bossIsDead;
    bool bossSequenceStarted;
    //Player
    bool playerIsDead = false;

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

        GetCurrentGamemode();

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

        Time.timeScale = timeScale;

        PauseMenuInputs();
        CountdownTillStart();

        if (isEndgame)
        {
            StartBossSequence();
        }

        if (boss != null)
        {
            float bossHealth = bossHealthBar.GetHealth();
            if (bossHealth <= 0 && !bossIsDead)
            {
                ProcessWin();
            }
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
        else if (gameCountdown <= 0 && !gameStarted && !playerIsDead && !countDownIsDone)
        {
            gameStarted = true;
            countDownIsDone = true;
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

    #region Gamemode
    void GetCurrentGamemode()
    {
        int gamemode = PlayerPrefs.GetInt("Gamemode");

        if (gamemode == 0)
        {
            isSurvival = true;
        }
        else if (gamemode == 1)
        {
            isSurvival = false;
        }
    }
    #endregion

    #region Pause Menu
    void PauseMenuInputs()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && !pauseCanvas.activeInHierarchy && SceneManager.GetActiveScene().name != "GameOver")
        {
            OpenPauseMenu();
        }
        else if (Input.GetKeyDown(KeyCode.Escape) && pauseCanvas.activeInHierarchy)
        {
            ClosePauseMenu();
        }
    }

    void OpenPauseMenu()
    {
        pauseCanvas.SetActive(true);
        pauseMenuIsActive = true;
        Time.timeScale = 0;

        gameStarted = false;
    }

    public void ClosePauseMenu()
    {
        pauseCanvas.SetActive(false);
        pauseMenuIsActive = false;
        Time.timeScale = 1;

        ResetCountdown();
        timerManager.StopTimer();
    }

    public bool GetPauseMenuIsActive()
    {
        return pauseMenuIsActive;
    }
    #endregion

    #region Player
    public void PlayerLostLife()
    {
        lives--;
        livesText.text = lives.ToString();

        if (lives <= 0 && !playerIsDead)
        {
            timerManager.StopTimer();
            gameStarted = false;
            playerIsDead = true;

            if (SceneManager.GetActiveScene().name == "BossBattle")
            {
                StartCoroutine(ProcessPlayerDeath());
            }
            else if (SceneManager.GetActiveScene().name != "BossBattle")
            {
                SceneManager.LoadScene("GameOver");
                playerIsDead = false;
            }
            if (lives <= 0 && !playerIsDead)
            {
                StartCoroutine(ProcessPlayerDeath());
            }
            else if (lives > 0)
            {
                lives--;
                livesText.text = lives.ToString();
            }
        }
    }
    IEnumerator ProcessPlayerDeath()
    {
        playerIsDead = true;
        gameStarted = false;

        timerManager.StopTimer();

        PlayerMovement player = FindObjectOfType<PlayerMovement>();

        SpriteRenderer playerSpriteRenderer = player.GetComponentInChildren<SpriteRenderer>();
        playerSpriteRenderer.enabled = false;

        CapsuleCollider2D playerCapsuleCollider = player.GetComponent<CapsuleCollider2D>();
        playerCapsuleCollider.enabled = false;

        yield return new WaitForSeconds(deathDelay);

        SceneManager.LoadScene("GameOver");
        playerIsDead = false;

        yield return new WaitForSeconds(deathDelay);

        sceneLoader.LoadGameOver();
    }

    public bool GetPlayerIsDead()
    {
        return playerIsDead;
    }

    #endregion

    #region Boss
    void StartBossSequence()
    {
        float elpasedTime = timerManager.GetElapsedTime();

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

    void ProcessWin()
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
        countDownIsDone = false;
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

    public bool GetGameStarted()
    {
        return gameStarted;
    }
}
