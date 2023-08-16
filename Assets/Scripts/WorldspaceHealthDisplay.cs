using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Elympics;

public class WorldspaceHealthDisplay : MonoBehaviour
{
    [SerializeField] private Image healthBar = null;
    private float maxHealth = 1;
    private float currentHealth = 1;
    [SerializeField] HealthManager healthManager = null;


    private void Awake()
    {
        SetupPlayerParameters(100);
        healthManager.HealthChanged += DisplayHealth;
        DisplayHealth(maxHealth);
    }

    public void SetupPlayerParameters(float newMaxHealth)
    {
        if(newMaxHealth > 0)
        {
            maxHealth = newMaxHealth;
        }
        else
        {
            maxHealth = 1;
            Debug.Log("World display: wrong value assigned to max health!");
        }
        currentHealth = maxHealth;        
    }
    private void DisplayHealth(float newHealth)
    {
        if(newHealth < 0)
            newHealth = 0;
        currentHealth = newHealth;
        healthBar.fillAmount = currentHealth/maxHealth;
    }
}
