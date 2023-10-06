using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] float moveSpeed = 1f;
    [Header("Shooting")]
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] Transform playerShootTransform;
    [Header("Explosion")]
    [SerializeField] GameObject explosionPrefab;
    [Header("Shield")]
    [SerializeField] float shieldDuration;
    [SerializeField] Color shieldColor;

    Vector2 moveInput;
    bool isDead = false;
    bool gameStarted;
    bool isShielded;

    Rigidbody2D myRigidbody;
    SpriteRenderer mySpriteRenderer;
    GameManager gameManager;

    void Start()
    {
        myRigidbody = GetComponent<Rigidbody2D>();
        mySpriteRenderer = GetComponentInChildren<SpriteRenderer>();
        gameManager = FindObjectOfType<GameManager>();
    }

    void FixedUpdate()
    {
        gameStarted = gameManager.ReturnGameStarted();
        if (!gameStarted) { return; }

        if (isDead) { return; }

        myRigidbody.velocity = new Vector2(0, 10);
        myRigidbody.MovePosition(myRigidbody.position + moveInput * moveSpeed * Time.fixedDeltaTime);
    }

    void OnMove(InputValue value)
    {
        if (isDead || !gameStarted) { return; }

        moveInput = value.Get<Vector2>();
    }

    void OnFire(InputValue value)
    {
        if (isDead || !gameStarted) { return; }

        Instantiate(bulletPrefab, playerShootTransform.position, transform.rotation);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("EnemyBullet") || other.CompareTag("Enemy"))
        {
            if (!isShielded)
            {
                gameManager.LoseLife();
                Instantiate(explosionPrefab, transform.position, Quaternion.identity);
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
    }

    IEnumerator ShieldEffect()
    {
        isShielded = true;

        mySpriteRenderer.color = shieldColor;
        mySpriteRenderer.sortingLayerName = "Player"; 

        yield return new WaitForSeconds(shieldDuration);

        mySpriteRenderer.color = Color.white;
        mySpriteRenderer.sortingLayerName = "Player";

        isShielded = false;
    }
}
