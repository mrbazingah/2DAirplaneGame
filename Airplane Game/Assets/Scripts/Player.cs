using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    #region Variables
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
    [Header("Power Up")]
    [SerializeField] float powerUpDuration;
    [SerializeField] Transform powerUpShootTransform1;
    [SerializeField] Transform powerUpShootTransform2;

    Vector2 moveInput;
    bool isDead = false;
    bool gameStarted;
    bool isShooting;
    bool isShielded;
    bool hasPowerUp;

    Rigidbody2D myRigidbody;
    SpriteRenderer mySpriteRenderer;
    GameManager gameManager;
    #endregion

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

        Shooting();
    }

    #region Movement
    void OnMove(InputValue value)
    {
        if (isDead || !gameStarted) { return; }

        moveInput = value.Get<Vector2>();
    }
    #endregion

    #region Shooting
    void Shooting()
    {
        if (Input.GetKey(KeyCode.Space) && !isShooting)
        {
            if (!hasPowerUp)
            {
                StartCoroutine(ShootNormal());
            }
            else
            {
                StartCoroutine(ShootPowerUp());
            }
        }
    }

    IEnumerator ShootNormal()
    {
        isShooting = true;

        Instantiate(bulletPrefab, playerShootTransform.position, transform.rotation);

        yield return new WaitForSeconds(0.15f);

        isShooting = false;
    }

    IEnumerator ShootPowerUp()
    {
        isShooting = true;

        Instantiate(bulletPrefab, powerUpShootTransform1.position, transform.rotation);
        Instantiate(bulletPrefab, powerUpShootTransform2.position, transform.rotation);

        yield return new WaitForSeconds(0.15f);

        isShooting = false;
    }
    #endregion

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
        if (other.CompareTag("PowerUp"))
        {
            StopCoroutine(PowerUpEffect());
            StartCoroutine(PowerUpEffect());
            Destroy(other.gameObject);
        }
    }

    #region Upgrades
    IEnumerator ShieldEffect()
    {
        isShielded = true;

        mySpriteRenderer.color = shieldColor;

        yield return new WaitForSeconds(shieldDuration);

        mySpriteRenderer.color = Color.white;

        isShielded = false;
    }

    IEnumerator PowerUpEffect()
    {
        hasPowerUp = true;

        yield return new WaitForSeconds(powerUpDuration);

        hasPowerUp = false;
    }
    #endregion
}
