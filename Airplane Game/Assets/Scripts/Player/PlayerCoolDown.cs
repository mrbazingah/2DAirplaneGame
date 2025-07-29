using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerCoolDown : MonoBehaviour
{
    [Header("Cool Down")]
    [SerializeField] float maxCoolDownValue;
    [SerializeField] float addToCoolDown;
    [Header("Recharge")]
    [SerializeField] float rechargeSpeed;
    [SerializeField] float passiveRechargeDelay;
    [SerializeField] Color forcedRechargeColor;
    [SerializeField] float fadeTime;
    [Header("Components")]
    [SerializeField] Slider coolDownSlider;
    [SerializeField] Image sliderFillImage;
    [SerializeField] Image sliderBackgroundImage;
    [SerializeField] Image outerLayerImage;

    float currentCoolDownValue;
    float currentPassiveRechargeDelay;

    bool isForceRecharing;
    bool isPassiveRecharging;
    bool turnOffCoolDown;

    Color fillColor;
    Color backgroundColor;
    Color outerLayerColor;

    float alphaValue;

    bool gameStarted;

    GameManager gameManager;
    PlayerUpgrades playerUpgrades;
    PlayerShooting playerShooting;

    void Awake()
    {
        gameManager = FindObjectOfType<GameManager>();
        playerUpgrades = FindObjectOfType<PlayerUpgrades>();
        playerShooting = FindObjectOfType<PlayerShooting>();
    }

    void Start()
    {
        SetColors();
        ApplyColors();

        coolDownSlider.maxValue = maxCoolDownValue;
        currentPassiveRechargeDelay = passiveRechargeDelay;

        turnOffCoolDown = PlayerPrefs.HasKey("NoCoolDown");
    }

    void SetColors()
    {
        fillColor = sliderFillImage.color;
        fillColor.a = 0;

        backgroundColor = sliderBackgroundImage.color;
        backgroundColor.a = 0;

        outerLayerColor = outerLayerImage.color;
        outerLayerColor.a = 0;
    }

    void Update()
    {
        turnOffCoolDown = playerUpgrades.GetPowerUp();

        if (turnOffCoolDown)
        {
            currentCoolDownValue = 0;

            backgroundColor.a = 0;
            outerLayerColor.a = 0;
            fillColor.a = 0;

            sliderBackgroundImage.color = backgroundColor;
            outerLayerImage.color = outerLayerColor;
            sliderFillImage.color = fillColor;

            return;
        }

        gameStarted = gameManager.GetGameStarted();
        if (!gameStarted || PlayerPrefs.HasKey("NoCoolDown")) { return; }

        CheckCoolDownState();
        StartPassiveCoolDown();
        StartForcedCoolDown();
        FadeSlider();
        ApplyColors();

        if (playerShooting.GetIsShooting() && !isForceRecharing)
        {
            StopCoolDown();
        }
    }

    public void AddForEveryBullet()
    {
        if (turnOffCoolDown) { return; }

        if (playerUpgrades.GetPowerUp())
        {
            currentCoolDownValue += addToCoolDown / 2;
        }
        else
        {
            currentCoolDownValue += addToCoolDown;
        }
    }

    void CheckCoolDownState()
    {
        if (currentCoolDownValue > 0 && currentCoolDownValue < maxCoolDownValue)
        {
            PassiveCoolDownTimer();
        }
        else if (currentCoolDownValue >= maxCoolDownValue)
        {
            isForceRecharing = true;
        }

        coolDownSlider.value = currentCoolDownValue;
    }

    void PassiveCoolDownTimer()
    {
        if (currentPassiveRechargeDelay > 0 && !isForceRecharing && !isPassiveRecharging)
        {
            currentPassiveRechargeDelay -= Time.deltaTime;
        }
        else
        {
            currentPassiveRechargeDelay = passiveRechargeDelay;
            isPassiveRecharging = true;
        }
    }

    void StartPassiveCoolDown()
    {
        if (!isPassiveRecharging) { return; }

        currentCoolDownValue -= rechargeSpeed * Time.deltaTime;

        if (currentCoolDownValue <= 0)
        {
            ResetCoolDown();
        }
    }

    void OnReload(InputValue value)
    {
        currentCoolDownValue = maxCoolDownValue;
        isForceRecharing = true;
    }

    void StartForcedCoolDown()
    {
        if (!isForceRecharing) { return; }

        currentCoolDownValue -= rechargeSpeed * Time.deltaTime;

        if (currentCoolDownValue <= 0)
        {
            ResetCoolDown();
        }
    }

    void ApplyColors()
    {
        if (!isForceRecharing)
        {
            sliderBackgroundImage.color = backgroundColor;
            outerLayerImage.color = outerLayerColor;
            sliderFillImage.color = fillColor;
        }
        else
        {
            sliderFillImage.color = forcedRechargeColor;
        }
    }

    void FadeSlider()
    {
        if (currentCoolDownValue > 0)
        {
            alphaValue = 1;
        }
        else
        {
            alphaValue -= fadeTime * Time.deltaTime;
        }

        backgroundColor.a = alphaValue;
        outerLayerColor.a = alphaValue;
        fillColor.a = alphaValue;
    }
    
    void StopCoolDown()
    {
        isPassiveRecharging = false;
        currentPassiveRechargeDelay = passiveRechargeDelay;
    }

    public void ResetCoolDown()
    {
        currentCoolDownValue = 0;
        isPassiveRecharging = false;
        isForceRecharing = false;
    }

    public bool GetIsRecharging()
    {
        return isForceRecharing;
    }
}
