using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HUDController : MonoBehaviour
{
    [SerializeField] private Image healthBar = null;
    private float maxHealth = 1;
    private float currentHealth = 1;
    public static HUDController HUD = null;

    private void Awake()
    {
        if(HUD == null)
            HUD = this;
        else
            Debug.Log("ERR, too many HUDs");

        setupPlayerParameters(100);//TEMPORARY FIX!
    }
    
    public void setupPlayerParameters(float newMaxHealth)
    {
        if(newMaxHealth > 0)
        {
            maxHealth = newMaxHealth;
        }
        else
        {
            maxHealth = 1;
            Debug.Log("wrong value assigned to max health!");
        }
        currentHealth = maxHealth;        
    }

    public void displayHealth(float newHealth)//Me can't into events
    {
        //Debug.Log("OMGWTFBBQ " + gameObject.name + ' ' + newHealth);
        if(newHealth < 0)
            newHealth = 0;
        currentHealth = newHealth;
        healthBar.fillAmount = currentHealth/maxHealth;
    }
}
