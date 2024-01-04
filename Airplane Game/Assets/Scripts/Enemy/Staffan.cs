using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Staffan : MonoBehaviour
{
    [Header("Arm Movement")]
    [SerializeField] GameObject player;
    [SerializeField] GameObject arm1;
    [SerializeField] GameObject arm2;
    [SerializeField] float offset;
    [SerializeField] float damping;
    [Space]
    [SerializeField] float startAttackDelay;
    [SerializeField] Vector2 attackDestination;
    [SerializeField] float attackDelay;
    [SerializeField] float returnDelay;
    [Header("invisibility")]
    [SerializeField] float invisibleTimer;
    [SerializeField] Color invisibleColor;

    bool isAttacking;
    float currentStartAttackDelay;
    bool attack;
    Vector2 pastPosition;
    int amountOfAttacks;

    Vector2 vector = Vector2.zero;

    float currentInvisibleTimer;
    Color normalColor;

    bool gameStarted;

    SpriteRenderer spriteRenderer;
    GameManager gameManager;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        gameManager = FindObjectOfType<GameManager>();

        normalColor = spriteRenderer.color;
        currentStartAttackDelay = startAttackDelay;
    }

    void FixedUpdate()
    {
        gameStarted = gameManager.GetGameStarted();
        if (!gameStarted) { return; }

        Attack();
        InvisibleTimer();
    }

    void Attack()
    {
        if (currentStartAttackDelay > 0)
        {
            Vector2 targetPosition = new Vector2(offset, player.transform.position.y);
            arm1.transform.position = Vector2.SmoothDamp(arm1.transform.position, targetPosition, ref vector, damping);

            currentStartAttackDelay -= Time.deltaTime;
        }
        else if (currentStartAttackDelay <= 0 && !isAttacking)
        {
            StartCoroutine(ProcessAttack());
        }

        ArmMovement();
    }

    void ArmMovement()
    {
        if (attack)
        {
            arm1.transform.position = Vector2.Lerp(arm1.transform.position, new Vector2(attackDestination.x, arm1.transform.position.y), Time.deltaTime * 6);
        }
        else if (!attack && isAttacking)
        {
            arm1.transform.position = Vector2.Lerp(arm1.transform.position, pastPosition, Time.deltaTime);
        }

        arm2.transform.position = new Vector2(-arm1.transform.position.x, arm1.transform.position.y);
    }

    IEnumerator ProcessAttack()
    {
        isAttacking = true;
        pastPosition = arm1.transform.position;

        amountOfAttacks++;

        yield return new WaitForSeconds(attackDelay);

        attack = true;

        yield return new WaitForSeconds(returnDelay);

        attack = false;

        yield return new WaitForSeconds(returnDelay);

        currentStartAttackDelay = Random.Range(3, startAttackDelay);
        isAttacking = false;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Bullet"))
        {
            currentInvisibleTimer = invisibleTimer;
        }
    }

    void InvisibleTimer()
    {
        if (currentInvisibleTimer <= 0)
        {
            spriteRenderer.color = normalColor;
        }
        else
        {
            spriteRenderer.color = invisibleColor;
            currentInvisibleTimer -= Time.deltaTime;
        }
    }
}
