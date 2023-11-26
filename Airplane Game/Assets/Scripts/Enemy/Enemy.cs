using JetBrains.Annotations;
using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    #region Variables
    [Header("Shooting")]
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] Transform enemyShootTransform;
    [SerializeField] float shootDelay = 2;
    [Header("Droping")]
    [SerializeField] GameObject[] upgradeArray;
    [SerializeField] int dropChance;

    bool isShooting;
    bool gameStarted;
    Quaternion rot;

    GameManager gameManager;
    EffectSpawner effectSpawner;
    AudioSource myAudioSource;
    #endregion

    void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
        effectSpawner = FindObjectOfType<EffectSpawner>();
        myAudioSource = GetComponent<AudioSource>();

        rot = Quaternion.Euler(0, 0, -180);
        transform.rotation = rot;
    }

    void FixedUpdate()
    {
        gameStarted = gameManager.GetGameStarted();
        if (!gameStarted) { return; }

        if (!isShooting)
        {
            StartCoroutine(Shooting());
        }
    }

    IEnumerator Shooting()
    {
        isShooting = true;

        Instantiate(bulletPrefab, enemyShootTransform.position, Quaternion.identity);

        yield return new WaitForSeconds(shootDelay);

        isShooting = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Bullet"))
        {
            effectSpawner.SpawnExplosion(transform.position, myAudioSource);
            RandomDrop();
            Destroy(other.gameObject);
            Destroy(gameObject);
        }
        if (other.CompareTag("ResetColliderBottom"))
        {
            Destroy(gameObject);
        }
    }

    void RandomDrop()
    {
        dropChance = Random.Range(1, dropChance + 1);

        if (dropChance == 1)
        {
            int gamemode = PlayerPrefs.GetInt("Gamemode");
            if (gamemode == 2)
            {
                Instantiate(upgradeArray[Random.Range(0, upgradeArray.Length - 1)], transform.position, Quaternion.identity);
            }
            else
            {
                Instantiate(upgradeArray[Random.Range(0, upgradeArray.Length)], transform.position, Quaternion.identity);
            }
        }
    }
}
