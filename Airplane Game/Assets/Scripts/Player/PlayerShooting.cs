using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooting : MonoBehaviour
{
    #region Variables
    [Header("Shooting")]
    [SerializeField] float shootDelay;
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] Transform playerShootTransform;
    [Header("Power Up")]
    [SerializeField] float powerUpShootDelay;
    [SerializeField] Transform powerUpShootTransform1;
    [SerializeField] Transform powerUpShootTransform2;

    bool isShooting;
    bool hasPowerUp;
    bool isRecharging;
    bool isFireHeld; 

    float currentShootDelay;
    float lastShootTime;

    bool gameStarted;

    GameManager gameManager;
    PlayerUpgrades playerUpgrades;
    AudioManager audioManager;
    PlayerCoolDown coolDown;
    #endregion

    void Awake()
    {
        gameManager = FindObjectOfType<GameManager>();
        playerUpgrades = FindObjectOfType<PlayerUpgrades>();
        audioManager = FindObjectOfType<AudioManager>();
        coolDown = FindObjectOfType<PlayerCoolDown>();
    }

    void Update()
    {
        isRecharging = coolDown.GetIsRecharging();
        gameStarted = gameManager.GetGameStarted();
        if (!gameStarted) { return; }

        CheckPowerUp();

        if (isFireHeld && !isShooting && !isRecharging && Time.time - lastShootTime >= currentShootDelay)
        {
            StartCoroutine(Shoot());
        }
    }

    void OnFire(InputValue value)
    {
        isFireHeld = value.isPressed;

        if (value.isPressed && !isShooting && !isRecharging && Time.time - lastShootTime >= currentShootDelay)
        {
            StartCoroutine(Shoot());
        }
    }

    void CheckPowerUp()
    {
        hasPowerUp = playerUpgrades.GetPowerUp();
        currentShootDelay = hasPowerUp ? powerUpShootDelay : shootDelay;
    }

    IEnumerator Shoot()
    {
        isShooting = true;
        lastShootTime = Time.time;

        if (!hasPowerUp)
        {
            GameObject spawned = Instantiate(bulletPrefab, playerShootTransform.position, transform.rotation);
            spawned.transform.SetParent(GameObject.Find("Bullets").transform);
        }
        else
        {
            GameObject spawned1 = Instantiate(bulletPrefab, powerUpShootTransform1.position, transform.rotation);
            GameObject spawned2 = Instantiate(bulletPrefab, powerUpShootTransform2.position, transform.rotation);

            spawned1.transform.SetParent(GameObject.Find("Bullets").transform);
            spawned2.transform.SetParent(GameObject.Find("Bullets").transform);
        }

        audioManager?.PlayPlayerShootingSFX();
        coolDown.AddForEveryBullet();

        yield return new WaitForSeconds(currentShootDelay);

        isShooting = false;
    }

    public bool GetIsShooting()
    {
        return isShooting;
    }
}
