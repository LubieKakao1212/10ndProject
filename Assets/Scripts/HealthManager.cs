using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Elympics;
using System;

public class HealthManager : ElympicsMonoBehaviour, IUpdatable, IInitializable
{
    [SerializeField] private float maxHealth = 100.0f;
    //[SerializeField] private HUDController hUDController = null;
    //public List<Transform> respawnPoints = new List<Transform>();
    
    public ElympicsBool IsDead { get; protected set; } = new ElympicsBool(false);
    private float currentHealth;

    public event Action OnLocalDeath;

    public void Initialize()
    {
        currentHealth = maxHealth;
        /*IsDead.ValueChanged += (vOld, vNew) => 
        {
            if (vNew)
            {
                //Die();
            }
            else
            {
                //Nothing
            }
        };*/
    }

    private void Die()
    {
        IsDead.Value = true;
        OnLocalDeath?.Invoke();
    }

    public void ChangeHealth(float value)
    {
        if (!Elympics.IsServer)
        {
            Debug.Log("Client Health change " + gameObject.name);
            if(IsPredictableForMe)
            {
                HUDController.HUD.displayHealth(currentHealth + value);
            }
            return;
        }
        currentHealth += value;
        if(currentHealth <= 0)
        {
            Die();
            //wylacz widocznosc czy cos
        }
    }

    public void ResetHealth()
    {
        currentHealth = maxHealth;
        IsDead.Value = false;
    }

    public void ElympicsUpdate()
	{
        if (!IsDead.Value || !Elympics.IsServer)
			return;

        /*OnDeath?.Invoke();*/
        //Lubiekakao dodaj cooldowny
        /*IsDead.Value = false;
        rb.velocity = Vector2.zero;
        Transform randomSpawn = respawnPoints[Random.Range(0, respawnPoints.Count)];
        transform.position = randomSpawn.position;*/
    }
}
