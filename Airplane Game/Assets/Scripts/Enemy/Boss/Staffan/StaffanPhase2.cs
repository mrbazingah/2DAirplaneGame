using UnityEngine;

public class StaffanPhase2 : MonoBehaviour
{
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] float attackDelay;
    [SerializeField] Vector2 spawnPos;
    [SerializeField] int maxAmountOfAttacks;

    int currentAmountOfAttacks;
    int phase;

    bool canAttack;

    float currentAttackDelay;

    GameObject currentBullet;

    StaffanPhase1 phase1;
    GameManager gameManager;

    void Awake()
    {
        phase1 = FindObjectOfType<StaffanPhase1>();
        gameManager = FindObjectOfType<GameManager>();
    }

    void Start()
    {
        currentAttackDelay = attackDelay;
    }

    void Update()
    {
        Attack();    

        if (currentAmountOfAttacks >=  maxAmountOfAttacks && phase < 1)
        {
            phase1.StartPhase(true);
            currentAmountOfAttacks = 0;
            maxAmountOfAttacks = 10000000;
            phase++;
        }

        if (!canAttack && currentBullet != null)
        {
            Destroy(currentBullet);
        }
    }

    void Attack()
    {
        if (canAttack && gameManager.GetGameStarted() && currentAmountOfAttacks < maxAmountOfAttacks)
        {
            if (currentAttackDelay > 0)
            {
                currentAttackDelay -= Time.deltaTime;
            }
            else
            {
                currentAttackDelay = attackDelay;
                SpawnBullet();
                currentAmountOfAttacks++;
            }
        }
    }

    void SpawnBullet()
    {
        currentBullet = Instantiate(bulletPrefab, spawnPos, Quaternion.Euler(0,0,-180));
        Destroy(currentBullet.GetComponent<MoveDown>());
    }

    public void StartPhase(bool b)
    {
        canAttack = b;
    }
}
