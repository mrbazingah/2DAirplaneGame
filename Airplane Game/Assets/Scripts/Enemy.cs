using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] float enemySpeed;
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] Transform enemyShootTransform;
    [SerializeField] float shootDelay = 2;
    [SerializeField] GameObject explosionPrefab;

    bool gameStarted;
    bool isShooting;

    Rigidbody2D myRigidbody;
    GameManager gameManager;

    void Start()
    {
        myRigidbody = GetComponent<Rigidbody2D>();
        gameManager = FindObjectOfType<GameManager>();

        Quaternion rot = Quaternion.Euler(0, 0, -180);
        transform.rotation = rot;
    }

    void FixedUpdate()
    {
        gameStarted = gameManager.ReturnGameStarted();
        if (!gameStarted ) { return; }

        myRigidbody.velocity = new Vector2(myRigidbody.velocity.x, -enemySpeed);

        if (!isShooting)
        {
            StartCoroutine(Shooting());
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Bullet"))
        {
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            Destroy(other.gameObject);
            Destroy(gameObject);
        }
        if (other.CompareTag("ResetCollider"))
        {
            Destroy(gameObject);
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
