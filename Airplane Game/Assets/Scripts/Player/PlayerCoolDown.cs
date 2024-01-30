using UnityEngine;
using UnityEngine.UI;

public class PlayerCoolDown : MonoBehaviour
{
    [Header("Cool Down")]
    [SerializeField] float coolDownTime;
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

    float currentCoolDownTimer;
    float currentRechargeDelay;
    float currentFadeTime;

    bool isShooting;

    bool isRecharing;
    Color normalColor;

    bool gameStarted;

    GameManager gameManager;

    void Awake()
    {
        gameManager = FindObjectOfType<GameManager>();

        normalColor = sliderFillImage.color;

        coolDownSlider.maxValue = coolDownTime;
        currentRechargeDelay = rechargeDelay;
        currentFadeTime = fadeTime;
    }

    void Update()
    {
        gameStarted = gameManager.GetGameStarted();
        if (!gameStarted ) { return; }

        CoolDown();
        RechargeDelay();
        FadeSlider();
    }

    void CoolDown()
    {
        if (Input.GetKey(KeyCode.Space) && currentCoolDownTimer < coolDownTime && !isRecharing)
        {
            currentCoolDownTimer += Time.deltaTime * coolDownBonus;
            isRecharing = false;
            isShooting = true;
        }
        else if (currentCoolDownTimer <= 0)
        {
            isRecharing = false;
            sliderFillImage.color = Color.white;
        }
        else if (currentCoolDownTimer >= coolDownTime || isRecharing || Input.GetKeyDown(KeyCode.R))
        {
            sliderFillImage.color = rechargeColor;

            currentCoolDownTimer -= Time.deltaTime * rechargeBonus;
            isRecharing = true;
            isShooting = false;
        }

        coolDownSlider.value = currentCoolDownTimer;
    }

    void RechargeDelay()
    {
        if (Input.GetKey(KeyCode.Space))
        {
            currentRechargeDelay = rechargeDelay;
        }
        else if (currentCoolDownTimer > 0 && !Input.GetKey(KeyCode.Space))
        {
            currentRechargeDelay -= Time.deltaTime;
        }
        else if (currentRechargeDelay <= 0)
        {
            isRecharing = true;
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
        else if (currentCoolDownTimer <= 0)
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

    public bool GetIsRecharging()
    {
        return isRecharing;
    }
}
