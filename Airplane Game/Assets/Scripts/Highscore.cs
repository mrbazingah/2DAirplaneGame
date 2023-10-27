using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Highscore : MonoBehaviour
{
    [SerializeField] List<float> scores;
    [SerializeField] List<TextMeshProUGUI> scoreTexts;
    [SerializeField] List<string> names;
    [SerializeField] List<TextMeshProUGUI> nameTexts;

    TimeSpan scoresToTime;
    float elapsedTime = 10;
    bool stopHighscoreCheck;

    //PlayerPrefs reference strings
    List<string> scoreRef;
    List<string> namesRef;

    TimerManager timerManager;
  
    void Awake()
    {
        timerManager = FindObjectOfType<TimerManager>();

        AddNewHighscore();
    }

    private void Update()
    {
        elapsedTime = timerManager.ReturnTime();
    }

    #region Highscore
    void GetPreviousHighscores()
    {
        for (int i = 0; i < scores.Count; i++)
        {
            //PlayerPrefs.GetFloat(scoreRef[i], scores[i]);
            scores.Sort();
            scores.Reverse();
            scoresToTime = TimeSpan.FromSeconds(scores[i]);
            string scoresToTimeString = scoresToTime.ToString("mm':'ss':'ff");

            scoreTexts[i].text = scoresToTimeString;

            Debug.Log("Score number " + i + " Loaded");
        }
    }

    void AddNewHighscore()
    {
        scores.Sort();
        scores.Reverse();

        for (int i = 0; i < scores.Count;i++)
        {
            if (stopHighscoreCheck) { return; }

            if (elapsedTime > scores[i])
            {
                if (i == 0)
                {
                    scores[i] = elapsedTime;
                }
                else if (i > 0)
                {
                    if (scores[i] < elapsedTime && scores[i + 1] > elapsedTime)
                    {
                        scores[i] = elapsedTime;
                    }
                    else if (scores[i] < elapsedTime && scores[i + 1] < elapsedTime)
                    {
                        scores[i + 1] = elapsedTime;
                    }
                }

                stopHighscoreCheck = true;
            }
        }
    }
    #endregion
}
