using UnityEngine;

public class StaffanPhase1 : MonoBehaviour
{
    [Header("Arms")]
    [SerializeField] GameObject arm1;
    [SerializeField] GameObject arm2;
    [SerializeField] float armOffset;
    [Header("Speeds")]
    [SerializeField] float armSpeed;
    [SerializeField] float chargeSpeed;
    [SerializeField] float attackSpeed;
    [Header("Delays")]
    [SerializeField] float attackDelay;
    [SerializeField] float chargingDelay;
    [SerializeField] float releaseDelay; 
    [SerializeField] float returnDelay;
    [Header("Positions")]
    [SerializeField] float chargeXPos;
    [SerializeField] float releaseXPos;
    [Space]
    [SerializeField] int maxAmountOfAttacks;

    bool canAttack;

    bool isAttacking;
    bool isChargingUp;
    bool releasing;
    bool returning;

    float currentAttckDelay;
    float currentChargingDelay;
    float currentReleaseDelay;
    float currentReturnDelay;

    int currentAmountOfAttacks;

    PlayerMovement player;
    GameManager gameManager;
    StaffanPhase2 phase2;

    void Awake()
    {
        player = FindObjectOfType<PlayerMovement>();
        gameManager = FindObjectOfType<GameManager>();
        phase2 = FindObjectOfType<StaffanPhase2>();
    }

    void Start()
    {
        currentAttckDelay = attackDelay;
        currentChargingDelay = chargingDelay;
        currentReleaseDelay = releaseDelay;
        currentReturnDelay = returnDelay;

        canAttack = true;
    }

    void ProcessAttack()
    {
        if (!gameManager.GetGameStarted() || !canAttack || currentAmountOfAttacks == maxAmountOfAttacks) { return; }

        // Handle attack delay
        if (!isAttacking)
        {
            if (currentAttckDelay > 0)
            {
                currentAttckDelay -= Time.deltaTime;
                return;
            }
            else
            {
                isAttacking = true;
                isChargingUp = true;
            }
        }

        // Handle charging
        if (isChargingUp)
        {
            if (currentChargingDelay > 0)
            {
                currentChargingDelay -= Time.deltaTime;
                return;
            }
            else
            {
                isChargingUp = false;
                releasing = true;
            }
        }

        // Handle releasing
        if (releasing)
        {
            if (currentReleaseDelay > 0)
            {
                currentReleaseDelay -= Time.deltaTime;
                return;
            }
            else
            {
                releasing = false;
                returning = true;
            }
        }

        // Handle returning
        if (returning)
        {
            if (currentReturnDelay > 0)
            {
                currentReturnDelay -= Time.deltaTime;
                return;
            }
            else
            {
                returning = false;
                isAttacking = false;

                // Reset delays for the next attack cycle
                currentAttckDelay = attackDelay;
                currentChargingDelay = chargingDelay;
                currentReleaseDelay = releaseDelay;
                currentReturnDelay = returnDelay;

                currentAmountOfAttacks++;
            }
        }
    }


    void Update()
    {
        AttackPhases();
        ProcessAttack();
        StartNextPhase();
    }

    void StartNextPhase()
    {
        if (currentAmountOfAttacks >= maxAmountOfAttacks)
        {
            phase2.StartPhase(true);
            canAttack = false;
        }
    }

    void AttackPhases()
    {
        if (isChargingUp)
        {
            ChargeUp();
        }
        else if (releasing)
        {
            Release();
        }
        else if (returning)
        {
            Return();
        }
        else if (!isAttacking)
        {
            ArmsFollowsPlayer();
        }

        if (!canAttack)
        {
            MoveArmsAway();
        }
    }

    #region Lerping
    void LerpArms(Vector2 destination, float speed)
    {
        arm1.transform.position = Vector2.Lerp(arm1.transform.position, new Vector2(-destination.x, destination.y), speed * Time.deltaTime);
        arm2.transform.position = Vector2.Lerp(arm2.transform.position, destination, speed * Time.deltaTime);
    }

    void ArmsFollowsPlayer()
    {
        Vector2 armPos = new Vector2(armOffset, player.transform.position.y);
        LerpArms(armPos, armSpeed);
    }

    void ChargeUp()
    {
        Vector2 armPos = new Vector2(chargeXPos, arm1.transform.position.y);
        LerpArms(armPos, chargeSpeed);
    }

    void Release()
    {
        Vector2 armPos = new Vector2(releaseXPos, arm1.transform.position.y);
        LerpArms(armPos, attackSpeed);
    }

    void Return()
    {
        Vector2 armPos = new Vector2(armOffset, arm1.transform.position.y);
        LerpArms(armPos, armSpeed);
    }

    void MoveArmsAway()
    {
        Vector2 armPos = new Vector2(armOffset + 3, arm1.transform.position.y);
        LerpArms(armPos, armSpeed);
    }
    #endregion

    public void StartPhase(bool b)
    {
        canAttack = b;
        currentAmountOfAttacks = 0;
        maxAmountOfAttacks = 10000000;
    }
}
