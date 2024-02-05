using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerUpgrades : MonoBehaviour
{
    [Header("Shield")]
    [SerializeField] float shieldDuration;
    [SerializeField] Color shieldColor;
    [SerializeField] bool isShieldedDebug;
    [Header("PowerUp")]
    [SerializeField] float powerUpDuration;

    float powerUpDurationAtStart;
    float sheildDurationAtStart;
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

        powerUpDurationAtStart = powerUpDuration;
        powerUpDuration = 0;
        sheildDurationAtStart = shieldDuration;
        shieldDuration = 0;

        normalColor = mySpriteRenderer.color;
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
        shieldDuration -= Time.deltaTime;

        if (shieldDuration > 0 || isShieldedDebug)
        {
            isShielded = true;

            mySpriteRenderer.color = shieldColor;
        }
        else if (shieldDuration < 0 && !isShieldedDebug)
        {
            mySpriteRenderer.color = normalColor;

            isShielded = false;
        }
    }
        
    void PowerUpEffect()
    {
        powerUpDuration -= Time.deltaTime;

        if (powerUpDuration > 0)
        {
            hasPowerUp = true;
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
