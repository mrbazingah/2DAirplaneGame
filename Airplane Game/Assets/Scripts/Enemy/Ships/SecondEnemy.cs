using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SecondEnemy : MonoBehaviour
{
    [SerializeField] float downSpeed = 5f;
    [SerializeField] float sideSpeed = 20f;
    [SerializeField] float range = 0.5f;

    Vector3 pos;
    bool gameStarted;

    Quaternion rot;

    GameManager gameManager;

    void Awake()
    {
        gameManager = FindObjectOfType<GameManager>();
    }

    void Start()
    {
        pos = transform.position;

        rot = Quaternion.Euler(0, 0, -180);
        transform.rotation = rot;
    }

    void Update()
    {
        gameStarted = gameManager.GetGameStarted();
        if (!gameStarted) { return; }

        MoveDown();
    }

    void MoveDown()
    {
        pos += transform.up * Time.deltaTime * downSpeed;
        transform.position = pos + transform.right * Mathf.Sin(Time.time * sideSpeed) * range;
    }
}
