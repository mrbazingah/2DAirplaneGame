using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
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
    [Space]
    [SerializeField] float musicVolume;
    [SerializeField] Slider musicVolumeSlider;
    [Space]
    [SerializeField] float SFXVolume;
    [SerializeField] Slider SFXVolumeSlider;
    [Space]
    [SerializeField] AudioMixer myMixer;

    int gamemode;

    void Awake()
    {
        LoadSavedGamemode();
        
        if (PlayerPrefs.HasKey("Main") && PlayerPrefs.HasKey("Music") && PlayerPrefs.HasKey("SFX"))
        {
            LoadSavedVolumes();
        }
        else
        {
            SetMainVolume();
            SetMusicVolume();
            SetSFXVolume();
        }
    }

    void LoadSavedGamemode()
    {
        gamemode = PlayerPrefs.GetInt("Gamemode");
        gamemodeText.text = gamemodes[gamemode];
        gamemodeUnderText.text = gamemodeUndertextStrings[gamemode];
    }

    void LoadSavedVolumes()
    {
        mainVolumeSlider.value = PlayerPrefs.GetFloat("Main");
        musicVolumeSlider.value = PlayerPrefs.GetFloat("Music");
        SFXVolumeSlider.value = PlayerPrefs.GetFloat("SFX");

        SetMainVolume();
        SetMusicVolume();
        SetSFXVolume();
    }

    public void SetMainVolume()
    {
        mainVolume = mainVolumeSlider.value;
        myMixer.SetFloat("Master", Mathf.Log10(mainVolume)*20);
        PlayerPrefs.SetFloat("Main", mainVolume);
    }

    public void SetMusicVolume()
    {
        musicVolume = musicVolumeSlider.value;
        myMixer.SetFloat("Music", Mathf.Log10(musicVolume) * 20);
        PlayerPrefs.SetFloat("Music", musicVolume);
    }

    public void SetSFXVolume()
    {
        SFXVolume = SFXVolumeSlider.value;
        myMixer.SetFloat("SFX", Mathf.Log10(SFXVolume) * 20);
        PlayerPrefs.SetFloat("SFX", SFXVolume);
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
