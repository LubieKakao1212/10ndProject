using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Elympics;

public class HealthManager : ElympicsMonoBehaviour, IUpdatable, IInitializable
{
    [SerializeField] private float maxHealth = 100.0f;
    public List<Transform> respawnPoints = new List<Transform>();
    public ElympicsBool IsDead = new ElympicsBool(false);
    private float currentHealth;
    private Rigidbody2D rb;
    public void Initialize()
    {
        currentHealth = maxHealth;
        rb = GetComponent<Rigidbody2D>();
    }

    public void ChangeHealth(float value)
    {
        currentHealth += value;
        if(currentHealth <= 0)
        {
            IsDead.Value = true;
            //wylacz widocznosc czy cos
        }
    }
    public void ElympicsUpdate()
	{
        if (!IsDead.Value || !Elympics.IsServer)
			return;
        //Lubiekakao dodaj cooldowny
        IsDead.Value = false;
        rb.velocity = Vector2.zero;
        Transform randomSpawn = respawnPoints[Random.Range(0, respawnPoints.Count)];
        transform.position = randomSpawn.position;
    }
}
