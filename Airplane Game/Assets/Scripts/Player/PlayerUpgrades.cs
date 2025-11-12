using UnityEngine;
using UnityEngine.UI;

public class PlayerUpgrades : MonoBehaviour
{
    [Header("Shield")]
    [SerializeField] float shieldDuration;
    [SerializeField] Color shieldColor;
    [SerializeField] bool isShieldedDebug;
    [SerializeField] float blinkDelay;
    [SerializeField] float timeBetweenBlinks;
    [Header("PowerUp")]
    [SerializeField] float powerUpDuration;
    [Header("Timers")]
    [SerializeField] Image powerUpTimerImage;
    [SerializeField] Image shieldTimerImage;

    float powerUpDurationAtStart;
    float shieldDurationAtStart;
    float timeBetweenBlinksAtStart;
    bool hasPowerUp;
    bool isShielded;
    bool gameStarted;

    Color normalColor;

    TimerManager timerManager;
    SpriteRenderer mySpriteRenderer;
    GameManager gameManager;
    AudioManager audioManager;
    PlayerCoolDown playerCoolDown;

    void Awake()
    {
        timerManager = FindObjectOfType<TimerManager>();
        mySpriteRenderer = GetComponentInChildren<SpriteRenderer>();
        gameManager = FindObjectOfType<GameManager>();
        audioManager = FindObjectOfType<AudioManager>();
        playerCoolDown = FindObjectOfType<PlayerCoolDown>();
    }

    void Start()
    {
        timeBetweenBlinksAtStart = timeBetweenBlinks;
        normalColor = mySpriteRenderer.color;

        if (PlayerPrefs.HasKey("AlwaysShielded"))
        {
            isShieldedDebug = true;
        }
        else
        {
            powerUpDurationAtStart = powerUpDuration;
            powerUpDuration = 0;
        }

        if (!PlayerPrefs.HasKey("AlwaysPowerUp"))
        {
            shieldDurationAtStart = shieldDuration;
            shieldDuration = 0;
        }
    }

    void Update()
    {
        gameStarted = gameManager.GetGameStarted();
        if ( !gameStarted ) { return; }

        int gamemode = PlayerPrefs.GetInt("Gamemode");
        if (gamemode == 1 && timerManager != null)
        {
            float elapsedTime = timerManager.GetElapsedTime();
            if (elapsedTime >= 300)
            {
                isShielded = true;
            }
        }

        PowerUpEffect();
        ShieldEffect();
        HandleTimers();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!gameStarted) { return; }

        if (other.CompareTag("EnemyBullet") || other.CompareTag("Enemy"))
        {
            if (!isShielded)
            {
                gameManager?.PlayerLostLife();
            }

            Destroy(other.gameObject);
        }
        else if (other.CompareTag("Staffan"))
        {
            if (!isShielded)
            {
                gameManager?.PlayerLostLife();
            }
        }

        if (other.CompareTag("Medkit"))
        {
            gameManager.ResetLives();
            audioManager?.PlayItemPickupSFX();
            Destroy(other.gameObject);
        }
        else if (other.CompareTag("Shield"))
        {
            shieldDuration = shieldDurationAtStart;
            audioManager?.PlayItemPickupSFX();
            Destroy(other.gameObject);
        }
        else if (other.CompareTag("PowerUp"))
        {
            powerUpDuration = powerUpDurationAtStart;
            audioManager?.PlayItemPickupSFX();
            playerCoolDown.ResetCoolDown();

            Destroy(other.gameObject);
        }
    }

    void ShieldEffect()
    {
        if (shieldDuration > 0 || isShieldedDebug)
        {
            isShielded = true;

            if (!isShieldedDebug)
            {
                shieldDuration -= Time.deltaTime;
            }
        }
        else if (shieldDuration < 0 && !isShieldedDebug)
        {
            mySpriteRenderer.color = normalColor;

            isShielded = false;
        }

        if (isShielded && shieldDuration <= blinkDelay && !isShieldedDebug)
        { 
            if (timeBetweenBlinks > 0)
            {
                timeBetweenBlinks -= Time.deltaTime;
            }
            else if (timeBetweenBlinks < 0)
            {
                timeBetweenBlinks = timeBetweenBlinksAtStart;
                mySpriteRenderer.color = mySpriteRenderer.color == normalColor? shieldColor : normalColor;
            }
        }
        else if (isShielded)
        {
            mySpriteRenderer.color = shieldColor;
        }
    }
        
    void PowerUpEffect()
    {
        if (PlayerPrefs.HasKey("AlwaysPowerUp"))
        {
            hasPowerUp = true;
            return;
        }

        if (powerUpDuration > 0)
        {
            hasPowerUp = true;
            powerUpDuration -= Time.deltaTime;
        }
        else if (powerUpDuration <= 0)
        {
            hasPowerUp = false;
        }
    }

    void HandleTimers()
    {
        if (powerUpDuration > 0)
        {
            powerUpTimerImage.fillAmount = powerUpDuration / powerUpDurationAtStart;
            powerUpTimerImage.gameObject.SetActive(true);
        }
        else if (powerUpDuration <= 0)
        {
            powerUpTimerImage.fillAmount = 0;
            powerUpTimerImage.gameObject.SetActive(false);
        }

        if (shieldDuration > 0)
        {
            shieldTimerImage.fillAmount = shieldDuration / shieldDurationAtStart;
            shieldTimerImage.gameObject.SetActive(true);
        }
        else if (shieldDuration <= 0)
        {
            shieldTimerImage.fillAmount = 0;
            shieldTimerImage.gameObject.SetActive(false);
        }
    }

    public void TurnOffTimers()
    {
        powerUpDuration = 0;
        shieldDuration = 0;
    }

    public bool GetPowerUp()
    {
        return hasPowerUp;
    }
}
