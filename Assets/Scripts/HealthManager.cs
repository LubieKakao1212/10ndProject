using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Elympics;
using System;

public class HealthManager : ElympicsMonoBehaviour, IUpdatable, IInitializable
{
    [field: SerializeField]
    public float MaxHealth { get; private set; } = 100.0f;
    
    public ElympicsBool IsDead { get; protected set; } = new ElympicsBool(false);
    public ElympicsFloat CurrentHealth { get; set; } = new ElympicsFloat(100.0f);

    public event Action<int> OnLocalDeath;

    public event Action<float> HealthChanged;

    private void OnHealthUpdated(float oldValue, float newValue)
    {
        HealthChanged?.Invoke(newValue);
    }

    public void Initialize()
    {
        CurrentHealth.ValueChanged += OnHealthUpdated;
        
        CurrentHealth.Value = MaxHealth;
    }

    private void Die(int killer)
    {
        if (!IsDead.Value)
        {
            CurrentHealth.Value = 0;
            IsDead.Value = true;
            OnLocalDeath?.Invoke(killer);
        }
    }

    public void SetDead()
    {
        Die(-1);
    }

    public void ChangeHealth(float value, int damageOwner)
    {
        CurrentHealth.Value += value;
        if(CurrentHealth.Value <= 0)
        {
            Die(damageOwner);
        }
    }

    public void ResetHealth()
    {
        CurrentHealth.Value = MaxHealth;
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
