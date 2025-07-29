using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    #region Variables
    [Header("Lives")]
    [SerializeField] int lives;
    [SerializeField] float protectionTime;
    [SerializeField] TextMeshProUGUI livesText;
    [SerializeField] float deathDelay;
    [Header("Countdown")]
    [SerializeField] int gameCountdown;
    [SerializeField] TextMeshProUGUI gameCountdownText;
    [Header("Pause Menu")]
    [SerializeField] GameObject pauseCanvas;
    [SerializeField] bool gameStarted;
    [Space]
    [SerializeField] float timeScale;
    [Header("Boss Delay")]
    [SerializeField] int bossSequenceDelay = 300;
    [SerializeField] float bossStartDelay = 3f;

    //Game
    bool countingDown;
    bool pauseMenuIsActive;
    bool countDownIsDone;
    int gameCountDownAtStart;
    int livesAtStart;
    float elapsedTime;
    float timeScaleBefore;
    //Gamemode
    bool isEndgame;
    bool isHardcore;
    //Boss
    bool bossIsDead;
    bool bossSequenceStarted;
    //Player
    bool playerIsDead;
    bool hasBeenHit;

    TimerManager timerManager;
    SceneLoader sceneLoader;
    BossHealthBar bossHealthBar;
    EnemyBoss boss;
    AudioManager audioManager;
    VFXManager vFXManager;
    #endregion

    void Awake()
    {
        timerManager = FindObjectOfType<TimerManager>();
        sceneLoader = FindObjectOfType<SceneLoader>();
        bossHealthBar = FindObjectOfType<BossHealthBar>();
        boss = FindObjectOfType<EnemyBoss>();
        audioManager = FindObjectOfType<AudioManager>();
        vFXManager = FindObjectOfType<VFXManager>();    
    }

    void Start()
    {
        gameCountDownAtStart = gameCountdown;
        livesAtStart = lives;

        gameCountdownText.text = gameCountdown.ToString();
        livesText.text = lives.ToString();

        pauseCanvas.SetActive(false);

        MakeSingleton();
        GetCurrentGamemode();
    }

    void MakeSingleton()
    {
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
        StartBossSequence();
        ProcessWin();
    }

    #region Countdown
    void CountdownTillStart()
    {
        if (gameCountdown > 0 && !countingDown)
        {
            gameStarted = false;
            StartCoroutine(audioManager?.PlayCountdownSFX());
            StartCoroutine(BeginCountDown());
        }
        else if (gameCountdown <= 0 && !gameStarted && !playerIsDead && !countDownIsDone)
        {
            gameStarted = true;
            countDownIsDone = true;
            gameCountdownText.enabled = false;
            timerManager?.BeginTimer();
        }
    }

    IEnumerator BeginCountDown()
    {
        countingDown = true;

        yield return new WaitForSeconds(1);

        gameCountdown--;
        gameCountdownText.text = gameCountdown.ToString();

        if (gameCountdown <= 0)
        {
            countingDown = false;
        }
        else
        {
            StartCoroutine(BeginCountDown());
        }
    }
    #endregion

    #region Gamemode
    void GetCurrentGamemode()
    {
        int gamemode = PlayerPrefs.GetInt("Gamemode");
        
        if (gamemode == 1)
        {
            isEndgame = true;
        }
        else if (gamemode == 2)
        {
            lives = 1;
            livesText.text = lives.ToString();

            isHardcore = true;
            isEndgame = false;
        }
    }
    #endregion

    #region Pause Menu
    void PauseMenuInputs()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && !pauseCanvas.activeInHierarchy && SceneManager.GetActiveScene().name != "GameOver" && countDownIsDone)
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
        timeScaleBefore = timeScale;
        timeScale = 0;
        gameStarted = false;

        timerManager?.StopTimer();
    }

    public void ClosePauseMenu()
    {
        pauseCanvas.SetActive(false);
        pauseMenuIsActive = false;
        timeScale = timeScaleBefore;

        ResetCountdown();
        timerManager?.StopTimer();
    }

    public void SetTimeScale(float newTimeScale)
    {
        timeScale = newTimeScale;
    }

    public bool GetPauseMenuIsActive()
    {
        return pauseMenuIsActive;
    }
    #endregion

    #region Player
    public void PlayerLostLife()
    {
        if (!hasBeenHit)
        {
            StartCoroutine(PlayerProtection());

            if (lives <= 0 && !playerIsDead)
            {
                StartCoroutine(ProcessPlayerDeath());
            }
        }
    }

    IEnumerator PlayerProtection()
    {
        hasBeenHit = true;

        lives--;
        livesText.text = lives.ToString();

        PlayerMovement player = FindObjectOfType<PlayerMovement>();
        vFXManager.SpawnNonMovingExplosion(player.transform.position);

        yield return new WaitForSeconds(protectionTime);

        hasBeenHit = false;
    }

    IEnumerator ProcessPlayerDeath()
    {
        playerIsDead = true;
        gameStarted = false;

        timerManager?.StopTimer();

        PlayerMovement player = FindObjectOfType<PlayerMovement>();

        SpriteRenderer playerSpriteRenderer = player.GetComponentInChildren<SpriteRenderer>();
        playerSpriteRenderer.enabled = false;

        CapsuleCollider2D playerCapsuleCollider = player.GetComponent<CapsuleCollider2D>();
        playerCapsuleCollider.enabled = false;

        yield return new WaitForSeconds(deathDelay);

        lives = livesAtStart;
        playerIsDead = false;
        audioManager?.DestroyOnLoad();

        CheckGamemodeStatus();

        //gameStarted = true;
    }

    void CheckGamemodeStatus()
    {
        if (SceneManager.GetActiveScene().name == "EasterEgg")
        {
            sceneLoader?.LoadDynaimcScene("Start");
            return;
        }

        if (isHardcore)
        {
            sceneLoader?.LoadDynaimcScene("HardcoreGameOver");
        }
        else if (isEndgame && SceneManager.GetActiveScene().name == "BossBattle")
        {
            sceneLoader?.LoadDynaimcScene("BossBattleLoading");
        }
        else if (isEndgame)
        {
            sceneLoader?.LoadDynaimcScene("EndgameGameOver");
        }
        else
        {
            sceneLoader?.LoadDynaimcScene("GameOver");
        }
    }

    public bool GetPlayerIsDead()
    {
        return playerIsDead;
    }
    #endregion

    #region Boss
    void StartBossSequence()
    {
        elapsedTime = timerManager?.GetElapsedTime() ?? 0;

        if (elapsedTime >= bossSequenceDelay && SceneManager.GetActiveScene().name != "BossBattle" && !bossSequenceStarted && isEndgame)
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
        timerManager?.StopTimer();

        bossSequenceStarted = true;

        yield return new WaitForSeconds(bossStartDelay);

        gameObject.SetActive(false);
        Destroy(gameObject);

        sceneLoader.DestroyAudioManager();
        sceneLoader?.LoadDynaimcScene("BossBattleLoading");
    }

    void ProcessWin()
    {
        if (boss != null)
        {
            float bossHealth = bossHealthBar?.GetHealth() ?? 0;
            if (bossHealth <= 0 && !bossIsDead)
            {
                StartCoroutine(boss?.ProccessDeath());
                bossIsDead = true;
            }
        }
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

        timerManager?.StopTimer();
        timerManager?.ResetTimer();

        gameStarted = true;
        timeScale = 1;
    }
    #endregion

    public bool GetGameStarted()
    {
        return gameStarted;
    }
}
