using UnityEngine;

public class StaffanPhase2 : MonoBehaviour
{
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] float attackDelay;
    [SerializeField] Vector2 spawnPos;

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
    }

    void Attack()
    {
        if (canAttack && gameManager.GetGameStarted())
        {
            if (currentAttackDelay > 0)
            {
                currentAttackDelay -= Time.deltaTime;
            }
            else
            {
                currentAttackDelay = attackDelay;
                SpawnBullet();
            }
        }
    }

    void SpawnBullet()
    {
        Instantiate(bulletPrefab, spawnPos, Quaternion.Euler(0,0,-180));
    }

    public void StartPhase()
    {
        canAttack = true;
    }
}
