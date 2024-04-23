using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CursorManager : MonoBehaviour
{
    bool pauseMenuIsActive;

    GameManager gameManager;

    private void Awake()
    {
        gameManager = FindObjectOfType<GameManager>();
    }

    void Start()
    {
        int amountOfCursorManager = FindObjectsOfType<CursorManager>().Length;
        if (amountOfCursorManager > 1)
        {
            gameObject.SetActive(false);
            Destroy(gameObject);
        }
        else
        {
            DontDestroyOnLoad(gameObject);
        }
    }

    void Update()
    {
        UpdateCursor();
    }

    void UpdateCursor()
    {
        if (SceneManager.GetActiveScene().name == "Game" || SceneManager.GetActiveScene().name == "BossBattle")
        {
            if (gameManager == null)
            {
                gameManager = FindObjectOfType<GameManager>();
            }

            pauseMenuIsActive = gameManager.GetPauseMenuIsActive();
            if (pauseMenuIsActive) { Cursor.visible = true; return; }

            Cursor.visible = false;
        }
        else if (SceneManager.GetActiveScene().name == "GameOver" || SceneManager.GetActiveScene().name == "Start" || SceneManager.GetActiveScene().name == "Win" || SceneManager.GetActiveScene().name == "BossBattleLoading")
        {
            Cursor.visible = true;
        }
    }
}
