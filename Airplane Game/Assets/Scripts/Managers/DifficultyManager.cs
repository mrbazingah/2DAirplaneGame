using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DifficultyManager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI difficultyText;
    [SerializeField] string[] difficulties;

    int difficulty;

    public void ChangeDifficulty()
    {
        if (difficulty == 2)
        {
            difficulty = 0;
        }
        else
        {
            difficulty++;
        }

        difficultyText.text = difficulties[difficulty];

        PlayerPrefs.SetInt("Difficulty", difficulty);
    }
}
