using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HpBarController : MonoBehaviour
{
    [SerializeField] private Image healthBar = null;

    private HealthManager hp;

    private IEnumerator Start()
    {
        while (PlayerData.LocalClientPlayer == null)
        {
            yield return new WaitForSeconds(1f);
        }
        hp = PlayerData.LocalClientPlayer.HP;
        hp.HealthChanged += DisplayHealth;
        DisplayHealth(hp.CurrentHealth.Value);
    }

    public void DisplayHealth(float newHealth)
    {
        if (newHealth < 0)
            newHealth = 0;

        float ratio = newHealth / hp.MaxHealth;

        healthBar.fillAmount = ratio;

        healthBar.color = Color.HSVToRGB(Mathf.Lerp(120f, 0f, ratio) / 360f, 1f, 1f);
    }
}
