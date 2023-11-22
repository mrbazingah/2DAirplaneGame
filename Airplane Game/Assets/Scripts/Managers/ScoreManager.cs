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

    float elapsedTime;
    TimeSpan timePlaying;
    bool HasloadedScores;

    TimerManager timerManager;

    void Start()
    {
        timerManager = FindObjectOfType<TimerManager>();

        SetNewScore();
        StartCoroutine(GetPreviousScores());
    }

    IEnumerator GetPreviousScores()
    {
        for (int i = 0; i < scores.Count; i++)
        {
            scores[i] = PlayerPrefs.GetFloat("Score" + i.ToString());
            timePlaying = TimeSpan.FromSeconds(scores[i]);
            string timePlayingString = timePlaying.ToString("mm':'ss':'ff");
            scoreTexts[i].text = timePlayingString;

            if (i == scores.Count - 1)
            {
                HasloadedScores = true;
            }
            else
            {
                HasloadedScores = false;
            }

            while (HasloadedScores)
            {
                for (int j = 0; j < scores.Count; j++)
                {
                    PlayerPrefs.SetFloat("Score" + i.ToString(), scores[i]);
                }
            }
        }

        yield return new WaitForEndOfFrame();

        scores.Sort();
        scores.Reverse();
    }

    void SetNewScore()
    {
        if (timerManager != null)
        {
            elapsedTime = timerManager.GetElapsedTime();
            scores[5] = elapsedTime;
            PlayerPrefs.SetFloat("Score" + 5.ToString(), scores[5]);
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
