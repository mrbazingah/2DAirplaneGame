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
    [SerializeField] float rechargeDelay;
    [SerializeField] Color rechargeColor;
    [SerializeField] float fadeTime;
    [Header("Components")]
    [SerializeField] Slider coolDownSlider;
    [SerializeField] Image sliderFillImage;
    [SerializeField] Image sliderBackgroundImage;
    [SerializeField] Image outerLayerImage;

    float currentCoolDownValue;
    float currentRechargeDelay;

    bool isForceRecharing;
    bool isRecharging;

    Color fillColor;
    Color backgroundColor;
    Color outerLayerColor;

    float alphaValue;

    bool gameStarted;

    GameManager gameManager;
    PlayerUpgrades playerUpgrades;

    void Awake()
    {
        gameManager = FindObjectOfType<GameManager>();
        playerUpgrades = FindObjectOfType<PlayerUpgrades>();
    }

    void Start()
    {
        SetColors();
        ApplyColors();

        coolDownSlider.maxValue = maxCoolDownValue;
        currentRechargeDelay = rechargeDelay;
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
        gameStarted = gameManager.GetGameStarted();
        if (!gameStarted || PlayerPrefs.HasKey("NoCoolDown")) { return; }

        CheckCoolDownState();
        StartCoolDown();
        StartForcedCoolDown();
        FadeSlider();
        ApplyColors();

        if (Input.GetKey(KeyCode.Space) && !isForceRecharing)
        {
            StopCoolDown();
        }
    }

    public void AddForEveryBullet()
    {
        if (PlayerPrefs.HasKey("NoCoolDown")) { return; }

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
            CoolDownTimer();
        }
        else if (currentCoolDownValue >= maxCoolDownValue)
        {
            isForceRecharing = true;
        }

        coolDownSlider.value = currentCoolDownValue;
    }

    void CoolDownTimer()
    {
        if (currentRechargeDelay > 0 && !isForceRecharing && !isRecharging)
        {
            currentRechargeDelay -= Time.deltaTime;
        }
        else
        {
            currentRechargeDelay = rechargeDelay;
            isRecharging = true;
        }
    }

    void StartCoolDown()
    {
        if (!isRecharging) { return; }

        currentCoolDownValue -= rechargeSpeed * Time.deltaTime;

        if (currentCoolDownValue <= 0)
        {
            ResetCoolDown();
        }
    }

    void OnReload(InputValue value)
    {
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
            sliderFillImage.color = rechargeColor;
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
        isRecharging = false;
        currentRechargeDelay = rechargeDelay;
    }

    public void ResetCoolDown()
    {
        currentCoolDownValue = 0;
        isRecharging = false;
        isForceRecharing = false;
    }

    public bool GetIsRecharging()
    {
        return isForceRecharing;
    }
}
