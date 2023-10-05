using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] int score;
    [SerializeField] TextMeshProUGUI scoreText;
    [SerializeField] int lives;
    [SerializeField] TextMeshProUGUI livesText;
    [SerializeField] float explosionTimeDelay;
    [SerializeField] GameObject explosionPrefab;

    private void Awake()
    {
        int numberOfGameSessions = FindObjectsOfType<GameManager>().Length;
        if (numberOfGameSessions > 1)
        {
            gameObject.SetActive(false);
            Destroy(gameObject);
        }
        else
        {
            DontDestroyOnLoad(gameObject);
        }
    }

    void Start()
    {
        livesText.text = lives.ToString();
        scoreText.text = score.ToString();
    }

    public void AddToScore()
    {
        score++;
        scoreText.text = score.ToString();
    }

    public void LoseLife()
    {
        lives--;
        livesText.text = lives.ToString();

        Debug.Log("Life Lost");

        if (lives < 1)
        {
            SceneManager.LoadScene("GameOver");
        }
    }

    public void ResetGameSession()
    {
        score = 0;
        lives = 10;
        scoreText.text = score.ToString();
        livesText.text = lives.ToString();
    }
}
