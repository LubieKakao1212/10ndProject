using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Elympics;

public class ToolHandler : ElympicsMonoBehaviour, IInitializable, IUpdatable
{
    //[SerializeField] protected float fireRate = 60.0f;
    [SerializeField] private Sprite weaponSprite = null;

    public ElympicsFloat currentTimeBetweenShots = new ElympicsFloat();
    protected float timeBetweenShots = 0.0f;
	public float TimeBetweenShoots => timeBetweenShots;

	protected bool IsReady => currentTimeBetweenShots >= timeBetweenShots;
    //public GameObject Owner => this.transform.root.gameObject;
	public Tool tool;
    
    public void Initialize()
	{
		CalculateTimeBetweenShoots();
	}

	public void CalculateTimeBetweenShoots(float fireRate = 0)
	{
		if (fireRate > 0)
			timeBetweenShots = 60.0f / fireRate;
		else
			timeBetweenShots = 0.0f;
	}

	public void ExecutePrimaryAction()
	{
		if(IsReady)
		{
			//PrimaryAction();
			currentTimeBetweenShots.Value = 0.0f;
		}
	}

	//protected abstract void PrimaryAction();

    public void ElympicsUpdate()
    {
        if (!IsReady)
		{
			currentTimeBetweenShots.Value += Elympics.TickDuration;
		}
    }
}
