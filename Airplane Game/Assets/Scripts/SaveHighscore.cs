using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SaveHighscore : MonoBehaviour
{
    [SerializeField] string[] highscoresAsString;
    [SerializeField] TextMeshProUGUI[] highscoreTexts;

    float elapsedTime;
    float[] highscoresAsFloat;

    TimerManager timerManager;

    void Awake()
    {
        timerManager = FindObjectOfType<TimerManager>();
    }

    void Update()
    {
        AddToHighscore();
        SetHighscores();

    }

    void SetHighscores()
    {
        highscoresAsString[0] = PlayerPrefs.GetString("HighscoreString0");
        highscoresAsFloat[0] = PlayerPrefs.GetFloat("HighscoreFloat0");
        highscoreTexts[0].text = highscoresAsString[0];

        highscoresAsString[1] = PlayerPrefs.GetString("HighscoreString1");
        highscoresAsFloat[1] = PlayerPrefs.GetFloat("HighscoreFloat1");
        highscoreTexts[1].text = highscoresAsString[1];

        highscoresAsString[2] = PlayerPrefs.GetString("HighscoreString2");
        highscoresAsFloat[2] = PlayerPrefs.GetFloat("HighscoreFloat2");
        highscoreTexts[2].text = highscoresAsString[2];

        highscoresAsString[3] = PlayerPrefs.GetString("HighscoreString3");
        highscoresAsFloat[3] = PlayerPrefs.GetFloat("HighscoreFloat3");
        highscoreTexts[3].text = highscoresAsString[3];

        highscoresAsString[4] = PlayerPrefs.GetString("HighscoreString4");
        highscoresAsFloat[4] = PlayerPrefs.GetFloat("HighscoreFloat4");
        highscoreTexts[4].text = highscoresAsString[4];
    }

    void AddToHighscore()
    {
        elapsedTime = timerManager.ReturnTime();
        string timeString = timerManager.ReturnTimePlayingString();

        if (elapsedTime > highscoresAsFloat[0])
        {
            highscoresAsString[0] = timeString;
            highscoresAsFloat[0] = elapsedTime;
            PlayerPrefs.SetString("HighscoreString0", highscoresAsString[0]);
            PlayerPrefs.SetFloat("HighscoreFloat0", highscoresAsFloat[0]);
        }
        else if (elapsedTime < highscoresAsFloat[1])
        {
            highscoresAsString[1] = timeString;
            highscoresAsFloat[1] = elapsedTime;
            PlayerPrefs.SetString("HighscoreString1", highscoresAsString[1]);
            PlayerPrefs.SetFloat("HighscoreFloat1", highscoresAsFloat[1]);
        }
        else if (elapsedTime < highscoresAsFloat[2])
        {
            highscoresAsString[2] = timeString;
            highscoresAsFloat[2] = elapsedTime;
            PlayerPrefs.SetString("HighscoreString2", highscoresAsString[2]);
            PlayerPrefs.SetFloat("HighscoreFloat2", highscoresAsFloat[2]);
        }
        else if (elapsedTime < highscoresAsFloat[3])
        {
            highscoresAsString[3] = timeString;
            highscoresAsFloat[3] = elapsedTime;
            PlayerPrefs.SetString("HighscoreString3", highscoresAsString[3]);
            PlayerPrefs.SetFloat("HighscoreFloat3", highscoresAsFloat[3]);
        }
        else if (elapsedTime < highscoresAsFloat[4])
        {
            highscoresAsString[4] = timeString;
            highscoresAsFloat[4] = elapsedTime;
            PlayerPrefs.SetString("HighscoreString4", highscoresAsString[4]);
            PlayerPrefs.SetFloat("HighscoreFloat4", highscoresAsFloat[4]);
        }
    }
}
