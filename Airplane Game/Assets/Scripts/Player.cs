using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    #region Variables
    [Header("Movement")]
    [SerializeField] float moveSpeed;
    [Header("Shooting")]
    [SerializeField] float shootDelay;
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
    bool gameStarted;
    bool isShooting;
    bool isShielded;
    bool hasPowerUp;
    float powerUpDurationAtStart;

    Rigidbody2D myRigidbody;
    SpriteRenderer mySpriteRenderer;
    GameManager gameManager;
    #endregion

    void Start()
    {
        powerUpDurationAtStart = powerUpDuration;
        powerUpDuration = 0;

        myRigidbody = GetComponent<Rigidbody2D>();
        mySpriteRenderer = GetComponentInChildren<SpriteRenderer>();
        gameManager = FindObjectOfType<GameManager>();
    }

    void FixedUpdate()
    {
        gameStarted = gameManager.ReturnGameStarted();
        if (!gameStarted) 
        { 
            myRigidbody.velocity = Vector3.zero;
            return; 
        }

        myRigidbody.velocity = new Vector2(0, 10);
        myRigidbody.MovePosition(myRigidbody.position + moveInput * moveSpeed * Time.fixedDeltaTime);

        Shooting();
        PowerUpEffect();
    }

    #region Movement
    void OnMove(InputValue value)
    {
        if (!gameStarted) { return; }

        moveInput = value.Get<Vector2>();
    }
    #endregion

    #region Shooting
    void Shooting()
    {
        if (Input.GetKey(KeyCode.Space) && !isShooting)
        {
            StartCoroutine(Shoot());
        }
    }

    IEnumerator Shoot()
    {
        isShooting = true;

        if (!hasPowerUp)
        {
            Instantiate(bulletPrefab, playerShootTransform.position, transform.rotation);
        }
        else if (hasPowerUp)
        {
            Instantiate(bulletPrefab, powerUpShootTransform1.position, transform.rotation);
            Instantiate(bulletPrefab, powerUpShootTransform2.position, transform.rotation);
        }

        yield return new WaitForSeconds(shootDelay);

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
            powerUpDuration = powerUpDurationAtStart;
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
    #endregion
}
