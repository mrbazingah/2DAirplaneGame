using UnityEngine;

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

    float powerUpDurationAtStart;
    float sheildDurationAtStart;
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
        powerUpDurationAtStart = powerUpDuration;
        powerUpDuration = 0;
        sheildDurationAtStart = shieldDuration;
        shieldDuration = 0;

        timeBetweenBlinksAtStart = timeBetweenBlinks;

        normalColor = mySpriteRenderer.color;

        hasPowerUp = PlayerPrefs.HasKey("AlwaysPowerUp");
        isShieldedDebug = PlayerPrefs.HasKey("AlwaysShielded") && !isShieldedDebug;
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
            shieldDuration = sheildDurationAtStart;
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

            shieldDuration -= Time.deltaTime;
            mySpriteRenderer.color = shieldColor;
        }
        else if (shieldDuration < 0 && !isShieldedDebug)
        {
            mySpriteRenderer.color = normalColor;

            isShielded = false;
        }

        if (isShielded && shieldDuration <= blinkDelay)
        {
            if (timeBetweenBlinks > 0)
            {
                timeBetweenBlinks -= Time.deltaTime;
                mySpriteRenderer.color = shieldColor;
            }
            else if (timeBetweenBlinks < 0)
            {
                timeBetweenBlinks = timeBetweenBlinksAtStart;
                mySpriteRenderer.color = normalColor;
            }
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
        else if (powerUpDuration < 0)
        {
            hasPowerUp = false;
        }
    }

    public bool GetPowerUp()
    {
        return hasPowerUp;
    }
}
