using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    #region Variables
    [SerializeField] float moveSpeed;

    Vector2 moveInput;
    bool gameStarted;

    Rigidbody2D myRigidbody;
    GameManager gameManager;
    EffectSpawner effectSpawner;
    AudioSource myAudioSource;
    #endregion

    void Awake()
    {
        myRigidbody = GetComponent<Rigidbody2D>();
        gameManager = FindObjectOfType<GameManager>();
        effectSpawner = FindObjectOfType<EffectSpawner>();
        myAudioSource = GetComponent<AudioSource>();
    }

    void FixedUpdate()
    {
        gameStarted = gameManager.GetGameStarted();
        if (!gameStarted)
        {
            myRigidbody.velocity = Vector3.zero;
            myAudioSource.enabled = false;
            return;
        }
        else
        {
            myAudioSource.enabled = true;
        }

        effectSpawner.PlayPlaneSFX(myAudioSource);

        Movement();
    }

    void Movement()
    {
        myRigidbody.velocity = new Vector2(0, 10);
        myRigidbody.MovePosition(myRigidbody.position + moveInput * moveSpeed * Time.fixedDeltaTime);
    }

    void OnMove(InputValue value)
    {
        if (!gameStarted) { return; }

        moveInput = value.Get<Vector2>();
    }
}
