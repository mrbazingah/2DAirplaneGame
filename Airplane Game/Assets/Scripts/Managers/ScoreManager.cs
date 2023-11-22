using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] List<float> scores;
    [SerializeField] List<TextMeshProUGUI> scoreTexts;
    [SerializeField] GameObject canvas;

    bool forLoopIsGoing;
    float elapsedTime;
    TimeSpan timePlaying;

    TimerManager timerManager;

    void Start()
    {
        timerManager = FindObjectOfType<TimerManager>();

        SetNewScore();
        GetPreviousScores();
    }

    void GetPreviousScores()
    {
        for (int i = 0; i < scores.Count; i++)
        {
            scores[i] = PlayerPrefs.GetFloat("Score" + i.ToString());
            timePlaying = TimeSpan.FromSeconds(scores[i]);
            string timePlayingString = timePlaying.ToString("mm':'ss':'ff");
            scoreTexts[i].text = timePlayingString;

            if (scores[i] == scores.Count - 1)
            {
                forLoopIsGoing = false;
            }
            else
            {
                forLoopIsGoing = true;
            }

            PlayerPrefs.SetFloat("Score" + i.ToString(), scores[i]);
        }

        while (!forLoopIsGoing)
        {
            
        }
    }

    void SetNewScore()
    {
        if (timerManager != null)
        {
            elapsedTime = timerManager.GetElapsedTime();
            scores[5] = elapsedTime;
            PlayerPrefs.SetFloat("Score" + 5.ToString(), scores[5]);

            scores.Sort();
            scores.Reverse();
        }
    }

    void Update()
    {
        if (SceneManager.GetActiveScene().name == "GameOver")
        {
            canvas.SetActive(true);
        }
        else
        {
            canvas.SetActive(false);
        }
    }
}
