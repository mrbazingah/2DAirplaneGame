using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StaffanPhaseTwo : MonoBehaviour
{
    bool gameStarted;
    bool startPhaseTwo;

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
    }
}
