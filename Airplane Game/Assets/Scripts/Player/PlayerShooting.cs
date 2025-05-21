using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;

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

    float currentShootDelay;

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
        HandleShoot();
    }

    void HandleShoot()
    {
        if (!isShooting && !isRecharging && (Input.GetKey(KeyCode.Space) || Input.GetMouseButton(0)))
        {
            StartCoroutine(Shoot());
            audioManager?.PlayPlayerShootingSFX();
        }
    }

    void CheckPowerUp()
    {
        hasPowerUp = playerUpgrades.GetPowerUp();
        if (hasPowerUp)
        {
            currentShootDelay = powerUpShootDelay;
        }
        else
        {
            currentShootDelay = shootDelay;
        }
    }

    IEnumerator Shoot()
    {
        isShooting = true;

        if (!hasPowerUp)
        {
            GameObject spawned = Instantiate(bulletPrefab, playerShootTransform.position, transform.rotation);
            spawned.transform.SetParent(GameObject.Find("Bullets").transform);
        }
        else if (hasPowerUp)
        {
            GameObject spawned1 = Instantiate(bulletPrefab, powerUpShootTransform1.position, transform.rotation);
            GameObject spawned2 = Instantiate(bulletPrefab, powerUpShootTransform2.position, transform.rotation);

            spawned1.transform.SetParent(GameObject.Find("Bullets").transform);
            spawned2.transform.SetParent(GameObject.Find("Bullets").transform);
        }

        coolDown.AddForEveryBullet();

        yield return new WaitForSeconds(currentShootDelay);

        isShooting = false;
    }

    public bool GetIsShooting()
    {
        return isShooting;
    }
}
