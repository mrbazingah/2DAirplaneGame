using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerUpgrades : MonoBehaviour
{
    [Header("Shield")]
    [SerializeField] float shieldDuration;
    [SerializeField] Color shieldColor;
    [SerializeField] bool isShielded;
    [Header("PowerUp")]
    [SerializeField] float powerUpDuration;

    float powerUpDurationAtStart;
    bool hasPowerUp;

    TimerManager timerManager;
    SpriteRenderer mySpriteRenderer;
    GameManager gameManager;
    EffectSpawner effectSpawner;

    void Awake()
    {
        powerUpDurationAtStart = powerUpDuration;
        powerUpDuration = 0;

        timerManager = FindObjectOfType<TimerManager>();
        mySpriteRenderer = GetComponentInChildren<SpriteRenderer>();
        gameManager = FindObjectOfType<GameManager>();
        effectSpawner = FindObjectOfType<EffectSpawner>();
    }

    void Update()
    {
        float elapsedTime = timerManager.GetElapsedTime();
        if (elapsedTime >= 300)
        {
            isShielded = true;
        }

        PowerUpEffect();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("EnemyBullet") || other.CompareTag("Enemy"))
        {
            if (!isShielded)
            {
                gameManager.PlayerLostLife();
                effectSpawner.SpawnNonMovingExplosion(transform.position);
            }

            Destroy(other.gameObject);
        }

        if (other.CompareTag("Medkit"))
        {
            gameManager.ResetLives();
            Destroy(other.gameObject);
        }
        if (other.CompareTag("Shield"))
        {
            StopCoroutine(ShieldEffect());
            StartCoroutine(ShieldEffect());
            Destroy(other.gameObject);
        }
        if (other.CompareTag("PowerUp"))
        {
            powerUpDuration = powerUpDurationAtStart;
            Destroy(other.gameObject);
        }
    }

    IEnumerator ShieldEffect()
    {
        isShielded = true;

        mySpriteRenderer.color = shieldColor;

        yield return new WaitForSeconds(shieldDuration);

        mySpriteRenderer.color = Color.white;

        isShielded = false;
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
