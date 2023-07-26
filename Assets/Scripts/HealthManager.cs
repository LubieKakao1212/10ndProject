using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Elympics;
using System;

public class HealthManager : ElympicsMonoBehaviour, IUpdatable, IInitializable
{
    [SerializeField] private float maxHealth = 100.0f;
    //public List<Transform> respawnPoints = new List<Transform>();
    
    public ElympicsBool IsDead { get; protected set; } = new ElympicsBool(false);
    private float currentHealth;

    //public event Action OnDeath;

    public void Initialize()
    {
        currentHealth = maxHealth;
        IsDead.ValueChanged += (vOld, vNew) => 
        {
            /*if (vNew)
            {
                Die();
            }
            else
            {
                //Nothing
            }*/
        };
    }

    /*private void Die()
    {
        OnDeath?.Invoke();
    }*/

    public void ChangeHealth(float value)
    {
        currentHealth += value;
        if(currentHealth <= 0)
        {
            IsDead.Value = true;
            //wylacz widocznosc czy cos
        }
    }

    public void ResetHealth()
    {
        this.currentHealth = maxHealth;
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
