using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StaffanPhaseTwo : MonoBehaviour
{
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] float shootDelay;
    [SerializeField] Transform shootPos;
    [Space]
    [SerializeField] GameObject borderWall1;
    [SerializeField] GameObject borderWall2;
    [SerializeField] Vector2 borderPos;

    bool gameStarted;
    bool startPhaseTwo;
    bool isShooting;

    Staffan staffan;
    GameManager gameManager;

    void Awake()
    {
        staffan = FindObjectOfType<Staffan>();
        gameManager = FindObjectOfType<GameManager>();
    }

    void Update()
    {
        startPhaseTwo = staffan.GetStartedPhaseTwo();
        gameStarted = gameManager.GetGameStarted();
        if (!gameStarted || !startPhaseTwo) { return; }

        if (!isShooting)
        {
            StartCoroutine(Shoot());
        }

        borderWall1.transform.position = borderPos;
        borderWall2.transform.position = new Vector2(-borderPos.x, borderPos.y);
    }

    IEnumerator Shoot()
    {
        isShooting = true;

        Instantiate(bulletPrefab, shootPos.position, Quaternion.identity);

        yield return new WaitForSeconds(shootDelay);

        isShooting = false;
    }
}
