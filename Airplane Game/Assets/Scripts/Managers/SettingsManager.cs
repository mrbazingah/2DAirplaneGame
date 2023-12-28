using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    [Header("Gamemode")]
    [SerializeField] TextMeshProUGUI gamemodeText;
    [SerializeField] string[] gamemodes;
    [SerializeField] TextMeshProUGUI gamemodeUnderText;
    [SerializeField] string[] gamemodeUndertextStrings;
    [Header("Sound")]
    [SerializeField] float mainVolume;
    [SerializeField] Slider mainVolumeSlider;

    int gamemode;

    void Awake()
    {
        GetSavedGameMode();
        GetSavedVolume();
    }

    void GetSavedGameMode()
    {
        gamemode = PlayerPrefs.GetInt("Gamemode");
        gamemodeText.text = gamemodes[gamemode];
        gamemodeUnderText.text = gamemodeUndertextStrings[gamemode];
    }

    void GetSavedVolume()
    {
        mainVolume = PlayerPrefs.GetFloat("Volume");
        mainVolumeSlider.value = mainVolume;
    }

    void Update()
    {
        mainVolume = mainVolumeSlider.value;
    }

    public void SaveVolume()
    {
        PlayerPrefs.SetFloat("Volume", mainVolume);
        Debug.Log(mainVolume.ToString());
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
