using UnityEngine;
using UnityEngine.UI;

public class CheatSettingsManager : MonoBehaviour
{
    [SerializeField] Toggle shieldToggle;
    [SerializeField] Toggle coolDownToggle;
    [SerializeField] Toggle powerUpToggle;

    void Start()
    {
        shieldToggle.isOn = PlayerPrefs.HasKey("AlwaysShielded");
        coolDownToggle.isOn = PlayerPrefs.HasKey("NoCoolDown");
        powerUpToggle.isOn = PlayerPrefs.HasKey("AlwaysPowerUp");
    }

    public void OnChangeShieldToggle()
    {
        if (shieldToggle.isOn)
        {
            PlayerPrefs.SetInt("AlwaysShielded", 1);
        }
        else
        {
            PlayerPrefs.DeleteKey("AlwaysShielded");
        }
    }

    public void OnChangeCoolDownToggle()
    {
        if (shieldToggle.isOn)
        {
            PlayerPrefs.SetInt("NoCoolDown", 1);
        }
        else
        {
            PlayerPrefs.DeleteKey("NoCoolDown");
        }
    }

    public void OnChangePowerUpToggle()
    {
        if (shieldToggle.isOn)
        {
            PlayerPrefs.SetInt("AlwaysPowerUp", 1);
        }
        else
        {
            PlayerPrefs.DeleteKey("AlwaysPowerUp");
        }
    }
}
