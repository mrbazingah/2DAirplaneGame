using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HardcoreScoreManager : MonoBehaviour
{
    [SerializeField] List<float> scores;
    [SerializeField] List<TextMeshProUGUI> scoreTexts;
    [SerializeField] GameObject canvas;

    float elapsedTime;
    TimeSpan timePlaying;

    TimerManager timerManager;

    void Start()
    {
        int gamemode = PlayerPrefs.GetInt("Gamemode");
        if (gamemode == 0)
        {
            gameObject.SetActive(false);
            Destroy(gameObject);
        }

        timerManager = FindObjectOfType<TimerManager>();

        SetNewScore();
        GetPreviousScores();
    }

    void SetNewScore()
    {
        if (timerManager != null)
        {
            elapsedTime = timerManager.GetElapsedTime();
            scores[5] = elapsedTime;
            PlayerPrefs.SetFloat("HardcoreScore" + 5.ToString(), scores[5]);
        }
    }

    void GetPreviousScores()
    {
        for (int i = 0; i < scores.Count; i++)
        {
            scores[i] = PlayerPrefs.GetFloat("HardcoreScore" + i.ToString());
        }

        scores.Sort();
        scores.Reverse();

        for (int i = 0;i < scores.Count; i++)
        {
            timePlaying = TimeSpan.FromSeconds(scores[i]);
            string timePlayingString = timePlaying.ToString("mm':'ss':'ff");
            scoreTexts[i].text = timePlayingString;
            PlayerPrefs.SetFloat("HardcoreScore" + i.ToString(), scores[i]);
        }
    }
}
