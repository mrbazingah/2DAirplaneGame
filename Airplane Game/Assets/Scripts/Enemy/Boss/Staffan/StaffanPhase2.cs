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
            phase++;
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
        GameObject bullet = Instantiate(bulletPrefab, spawnPos, Quaternion.Euler(0,0,-180));
        Destroy(bullet.GetComponent<MoveDown>());
    }

    public void StartPhase(bool b)
    {
        canAttack = b;
    }
}
