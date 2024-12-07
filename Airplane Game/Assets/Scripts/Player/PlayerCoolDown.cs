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
    [Header("Fade")]
    [SerializeField] float fadeTime;
    [SerializeField] Color fadeColor;
    [Header("Components")]
    [SerializeField] Slider coolDownSlider;
    [SerializeField] Image sliderFillImage;
    [SerializeField] Image sliderBackgroundImage;

    float currentCoolDownValue;
    float currentRechargeDelay;
    float currentFadeTime;

    bool isForceRecharing;
    bool isRecharging;
    Color normalColor;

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
        normalColor = sliderFillImage.color;

        coolDownSlider.maxValue = maxCoolDownValue;
        currentRechargeDelay = rechargeDelay;
        currentFadeTime = fadeTime;

        sliderFillImage.color = fadeColor;
        sliderBackgroundImage.color = fadeColor;
    }

    void Update()
    {
        gameStarted = gameManager.GetGameStarted();
        if (!gameStarted ) { return; }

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
            sliderBackgroundImage.color = normalColor;
            sliderFillImage.color = normalColor;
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
            normalColor.a = 1;
        }
        else
        {
            normalColor.a -= fadeTime * Time.deltaTime;
        }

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
