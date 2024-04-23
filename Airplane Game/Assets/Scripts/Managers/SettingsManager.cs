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
    [SerializeField] float musicVolume;
    [SerializeField] Slider musicVolumeSlider;
    [Space]
    [SerializeField] float SFXVolume;
    [SerializeField] Slider SFXVolumeSlider;

    int gamemode;

    AudioManager audioManager;

    void Awake()
    {
        audioManager = FindObjectOfType<AudioManager>();
    }

    void Start()
    {
        LoadSavedGamemode();

        if (PlayerPrefs.HasKey("Main") && PlayerPrefs.HasKey("Music") && PlayerPrefs.HasKey("SFX"))
        {
            LoadSavedVolumes();
        }
        else
        {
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
        musicVolumeSlider.value = PlayerPrefs.GetFloat("Music");
        SFXVolumeSlider.value = PlayerPrefs.GetFloat("SFX");

        SetMusicVolume();
        SetSFXVolume();
    }

    public void SetMusicVolume()
    {
        musicVolume = musicVolumeSlider.value;
        PlayerPrefs.SetFloat("Music", musicVolume);

        audioManager.GetVolume();
    }

    public void SetSFXVolume()
    {
        SFXVolume = SFXVolumeSlider.value;
        PlayerPrefs.SetFloat("SFX", SFXVolume);

        audioManager.GetVolume();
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
