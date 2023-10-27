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
    float elapsedTime;

    //PlayerPrefs reference strings
    List<string> scoreRef;
    List<string> namesRef;

    TimerManager timerManager;
  
    void Awake()
    {
        timerManager = FindObjectOfType<TimerManager>();

        GetPreviousHighscores();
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

        for (int i = 0; i < scores.Count;i++)
        {
            if (elapsedTime < scores[i])
            {
                scores[i + 1] = elapsedTime;
            }
        }
    }
    #endregion
}
