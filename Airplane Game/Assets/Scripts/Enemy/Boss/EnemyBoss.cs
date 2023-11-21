using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBoss : MonoBehaviour
{
    #region Variables
    [Header("Movement")]
    [SerializeField] Vector2 pointA = new Vector2(0, -1);
    [SerializeField] Vector2 pointB = new Vector2(0, 1);
    [SerializeField] float timeFromAToB = 1f;
    [SerializeField] float timeToPauseOnPoint = 0.2f;
    [Header("Shooting")]
    [SerializeField] float[] shootDelays;
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] Transform enemyShootTransform1;
    [SerializeField] Transform enemyShootTransform2;
    [SerializeField] Transform enemyShootTransform3;
    [SerializeField] float damageFromPlayer;

    //Movement
    Vector2 localPointA;
    Vector2 localPointB;
    bool towardsPointA;
    //Shooting
    bool isShooting;
    bool shootDelayAfterGameStarted = true;
    bool phaseTwoActive;
    float shootDelay;
    //Game
    bool gameStarted;
    bool playerIsDead;
    int difficulty;
    //Other
    bool isDead;
    float health;
    float rotation;

    GameManager gameManager;
    BossHealthBar healthBar;
    SceneLoader sceneLoader;
    EffectSpawner effectSpawner;
    #endregion

    void Awake()
    {
        ManageDifficulty();
    }

    void ManageDifficulty()
    {
        difficulty = PlayerPrefs.GetInt("Difficulty");

        Debug.Log(difficulty.ToString());

        shootDelay = shootDelays[difficulty];
    }

    void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
        healthBar = FindObjectOfType<BossHealthBar>();
        sceneLoader = FindObjectOfType<SceneLoader>();
        effectSpawner = FindObjectOfType<EffectSpawner>();

        localPointA = (Vector2)transform.position + pointA;
        localPointB = (Vector2)transform.position + pointB;

        StartCoroutine(UpAndDownRoutine());
    }

    IEnumerator UpAndDownRoutine()
    {
        while (true)
        {
            towardsPointA = !towardsPointA;
            float progress = 0;

            playerIsDead = gameManager.GetPlayerIsDead();
            while (progress < 1 && (!isDead || !playerIsDead))
            {
                float smoothProgress = Mathf.Pow(progress, 2) * (3f - 2f * progress);

                if (towardsPointA)
                {
                    transform.position = Vector2.Lerp(localPointB, localPointA, smoothProgress);
                }
                else
                {
                    transform.position = Vector2.Lerp(localPointA, localPointB, smoothProgress);
                }

                progress += Time.deltaTime / timeFromAToB;
                yield return new WaitForEndOfFrame();
            }

            yield return new WaitForSeconds(timeToPauseOnPoint);
        }
    }

    void FixedUpdate()
    {
        gameStarted = gameManager.GetGameStarted();
        if (!gameStarted || isDead) { return; }

        if (!isShooting)
        {
            StartCoroutine(Shooting());
        }

        PhaseTwo();
    }

    void PhaseTwo()
    {
        health = healthBar.GetHealth();
        if (health <= 50 && !phaseTwoActive)
        {
            phaseTwoActive = true;
            shootDelay/= 2;
       }
        else
        {
            phaseTwoActive = false;
        }
    }

    public IEnumerator ProccessDeath()
    {
        isDead = true;
        yield return new WaitForSeconds(1f);

        effectSpawner.SpawnBigExplosion(new Vector2(transform.position.x + 1.5f, transform.position.y));

        yield return new WaitForSeconds(1f);

        effectSpawner.SpawnBigExplosion(new Vector2(transform.position.x - 1.5f, transform.position.y));

        yield return new WaitForSeconds(1f);

        effectSpawner.SpawnBigExplosion(transform.position);

        yield return new WaitForSeconds(0.2f);

        SpriteRenderer mySpriteRenderer = GetComponentInChildren<SpriteRenderer>();
        mySpriteRenderer.enabled = false;

        yield return new WaitForSeconds(1.5f);

        sceneLoader.LoadWin();
    }

    IEnumerator Shooting()
    {
        isShooting = true;

        if (shootDelayAfterGameStarted)
        {
            yield return new WaitForSeconds(0.5f);
            shootDelayAfterGameStarted = false;
        }

        if (phaseTwoActive)
        {
            Instantiate(bulletPrefab, enemyShootTransform3.position, Quaternion.Euler(0, 0, rotation));
            Instantiate(bulletPrefab, enemyShootTransform2.position, Quaternion.Euler(0, 0, rotation));
        }
        else
        {
            Instantiate(bulletPrefab, enemyShootTransform1.position, Quaternion.Euler(0, 0, rotation));
        }

        yield return new WaitForSeconds(shootDelay);

        isShooting = false;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Bullet"))
        {
            Vector2 explosionPos = new Vector2(other.transform.position.x, other.transform.position.y + 1);
            effectSpawner.SpawnNonMovingExplosion(explosionPos);
            Destroy(other.gameObject);

            healthBar.TakeDamage(damageFromPlayer);
        }
    }
}
