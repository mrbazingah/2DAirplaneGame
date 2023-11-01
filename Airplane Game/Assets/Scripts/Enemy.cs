using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    #region Variables
    [Header("Shooting")]
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] Transform enemyShootTransform;
    [SerializeField] float shootDelay = 2;
    [SerializeField] GameObject explosionPrefab;
    [Header("Droping")]
    [SerializeField] GameObject[] upgradeArray;
    [SerializeField] int dropChance;

    bool isShooting;
    bool gameStarted;
    Quaternion rot;

    GameManager gameManager;
    #endregion

    void Start()
    {
        rot = Quaternion.Euler(0, 0, -180);
        transform.rotation = rot;

        gameManager = FindObjectOfType<GameManager>();
    }

    void FixedUpdate()
    {
        gameStarted = gameManager.ReturnGameStarted();
        if (!gameStarted) { return; }

        if (!isShooting)
        {
            StartCoroutine(Shooting());
        }
    }
    

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Bullet"))
        {
            Instantiate(explosionPrefab, transform.position, rot);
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
            Instantiate(upgradeArray[Random.Range(0, upgradeArray.Length)], transform.position, Quaternion.identity);
        }
    }

    IEnumerator Shooting()
    {
        isShooting = true;

        Instantiate(bulletPrefab, enemyShootTransform.position, Quaternion.identity);

        yield return new WaitForSeconds(shootDelay);

        isShooting = false;
    }
}
