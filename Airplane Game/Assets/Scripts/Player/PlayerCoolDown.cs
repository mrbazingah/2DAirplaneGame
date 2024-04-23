using UnityEngine;
using UnityEngine.UI;

public class PlayerCoolDown : MonoBehaviour
{
    [Header("Cool Down")]
    [SerializeField] float coolDownTime;
    [SerializeField] float addToCoolDown;
    [SerializeField] float coolDownBonusPowerUp;
    [SerializeField] float coolDownBonus;
    [Header("Recharge")]
    [SerializeField] float rechargeBonus;
    [SerializeField] float rechargeDelay;
    [SerializeField] Color rechargeColor;
    [Header("Fade")]
    [SerializeField] float fadeTime;
    [SerializeField] Color fadeColor;
    [Header("Components")]
    [SerializeField] Slider coolDownSlider;
    [SerializeField] Image sliderFillImage;
    [SerializeField] Image sliderBackgroundImage;

    float currentCoolDownTime;
    float coolDownBonusAtStart;
    float currentRechargeDelay;
    float currentFadeTime;

    bool isShooting;

    bool isRecharing;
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

        coolDownSlider.maxValue = coolDownTime;
        currentRechargeDelay = rechargeDelay;
        currentFadeTime = fadeTime;
        coolDownBonusAtStart = coolDownBonus;

        sliderFillImage.color = fadeColor;
        sliderBackgroundImage.color = fadeColor;
    }

    void Update()
    {
        gameStarted = gameManager.GetGameStarted();
        if (!gameStarted ) { return; }

        CoolDown();
        RechargeDelay();
        FadeSlider();
    }

    public void AddForEveryBullet()
    {
        if (playerUpgrades.GetPowerUp())
        {
            currentCoolDownTime += addToCoolDown / 2;
        }
        else
        {
            currentCoolDownTime += addToCoolDown;
        }
    }

    void CoolDown()
    {
        bool hasPowerUp = playerUpgrades.GetPowerUp();
        if (hasPowerUp) 
        {
            coolDownBonus = coolDownBonusPowerUp;
        }
        else
        {
            coolDownBonus = coolDownBonusAtStart;
        }

        if (Input.GetKey(KeyCode.Space) && currentCoolDownTime < coolDownTime && !isRecharing)
        {
            isRecharing = false;
            isShooting = true;
        }
        else if (currentCoolDownTime <= 0)
        {
            isRecharing = false;
            sliderFillImage.color = Color.white;
        }
        //Forced recharge
        else if (currentCoolDownTime >= coolDownTime || isRecharing || Input.GetKeyDown(KeyCode.R))
        {
            sliderFillImage.color = rechargeColor;

            currentCoolDownTime -= Time.deltaTime * rechargeBonus;
            isRecharing = true;
            isShooting = false;
        }

        coolDownSlider.value = currentCoolDownTime;
        coolDownSlider.maxValue = coolDownTime;
    }

    void RechargeDelay()
    {
        if (Input.GetKey(KeyCode.Space) && !isRecharing)
        {
            currentRechargeDelay = rechargeDelay;
        }
        else if (currentCoolDownTime > 0 && !Input.GetKey(KeyCode.Space) && !isRecharing)
        {
            currentRechargeDelay -= Time.deltaTime * rechargeBonus;
        }

        if (currentRechargeDelay <= 0 && !Input.GetKey(KeyCode.Space) && currentCoolDownTime > 0)
        {
            currentCoolDownTime -= Time.deltaTime * rechargeBonus;
            sliderFillImage.color = Color.white;
        }
        else if (Input.GetKey(KeyCode.Space))
        {
            currentRechargeDelay = rechargeDelay;
        }
    }

    void FadeSlider()
    {
        bool startFade = false;

        if (isShooting)
        {
            sliderFillImage.color = normalColor;
            sliderBackgroundImage.color = normalColor;

            currentFadeTime = fadeTime;
        }
        else if (currentCoolDownTime <= 0)
        {
            startFade = true;
        }

        if (startFade)
        {
            if (currentFadeTime <= Time.deltaTime)
            {
                sliderFillImage.color = fadeColor;
                sliderBackgroundImage.color = fadeColor;
                startFade = false;
            }
            else
            {
                sliderFillImage.color = Color.Lerp(sliderFillImage.color, fadeColor, Time.deltaTime / currentFadeTime);
                sliderBackgroundImage.color = Color.Lerp(sliderFillImage.color, fadeColor, Time.deltaTime / currentFadeTime);
                currentFadeTime -= Time.deltaTime;
            }
        }
    }

    public void ResetCoolDown()
    {
        currentCoolDownTime = 0;
    }

    public bool GetIsRecharging()
    {
        return isRecharing;
    }
}
