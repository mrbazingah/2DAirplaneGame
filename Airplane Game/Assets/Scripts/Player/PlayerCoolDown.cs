using UnityEngine;
using UnityEngine.UI;

public class PlayerCoolDown : MonoBehaviour
{
    [SerializeField] float coolDownTimer;
    [SerializeField] Slider coolDownSlider;

    float currentCoolDownTimer;

    void Update()
    {
        CoolDown();
    }

    void CoolDown()
    {
        if (Input.GetKey(KeyCode.Space) && currentCoolDownTimer > 0)
        {
            currentCoolDownTimer += Time.deltaTime;
        }
        else if (currentCoolDownTimer > coolDownTimer)
        {
            currentCoolDownTimer -= Time.deltaTime;
        }

        coolDownSlider.value = currentCoolDownTimer;
    }
}
