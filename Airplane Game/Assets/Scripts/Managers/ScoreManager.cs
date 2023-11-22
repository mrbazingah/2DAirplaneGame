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

    TimeSpan timePlaying;

    void Start()
    {
        GetPreviousScores();
    }

    void GetPreviousScores()
    {
        scores.Sort();
        scores.Reverse();

        for (int i = 0; i < scores.Count; i++)
        {
            scores[i] = PlayerPrefs.GetFloat("Score" + i.ToString());
            timePlaying = TimeSpan.FromSeconds(scores[i]);
            string timePlayingString = timePlaying.ToString("mm':'ss':'ff");
            scoreTexts[i].text = timePlayingString;
        }
    }

    public void SetNewScore(float elapsedTime)
    {
        PlayerPrefs.SetFloat("Score" + 6.ToString(), elapsedTime);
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
