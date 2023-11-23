using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SettingsManager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI gamemodeText;
    [SerializeField] string[] gamemodes;
    [SerializeField] TextMeshProUGUI gamemodeUnderText;
    [SerializeField] string[] gamemodeUndertextStrings;

    int gamemode;

    void Awake()
    {
        GetSavedGameMode();
    }

    void GetSavedGameMode()
    {
        gamemode = PlayerPrefs.GetInt("Gamemode");
        gamemodeText.text = gamemodes[gamemode];
        gamemodeUnderText.text = gamemodeUndertextStrings[gamemode];
    }

    public void ChangeGamemode()
    {
        if (gamemode == gamemodes.Length - 1)
        {
            gamemode = 0;
        }
        else
        {
            gamemode++;
        }

        gamemodeText.text = gamemodes[gamemode];
        gamemodeUnderText.text = gamemodeUndertextStrings[gamemode];

        PlayerPrefs.SetInt("Gamemode", gamemode);
    }
}
