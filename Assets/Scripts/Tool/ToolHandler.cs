using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Elympics;

namespace Tool
{
	public class ToolHandler : ElympicsMonoBehaviour, IInitializable, IUpdatable
	{
		//[SerializeField] protected float fireRate = 60.0f;
		[SerializeField] private Sprite weaponSprite = null;
		[SerializeField] private PlayerData playerData = null;
		public PlayerData GetPlayerData => playerData;
		[SerializeField] private Collider2D playerCollider = null;
		public Collider2D GetPlayerCollider => playerCollider; //Mozliwe ze bedzie trzeba zamienic na "playerColliders[]" jak przybedzie colliderow
		public Transform barrel = null;


		public ElympicsFloat currentTimeBetweenShots = new ElympicsFloat();
		protected float timeBetweenShots = 0.0f;
		public float TimeBetweenShoots => timeBetweenShots;

		protected bool IsReady => currentTimeBetweenShots.Value >= timeBetweenShots;
		//public GameObject Owner => this.transform.root.gameObject;
		public Tool tool;

		//public Vector2 AimDirection { get; set; }//kierunek w ktorym celuje (wektor od transform.position do kursora)

		public void Initialize()
		{
			CalculateTimeBetweenShoots(tool ? tool.fireRate : 0);
			if (!playerData)
				playerData = GetComponent<PlayerData>();
		}

		public void CalculateTimeBetweenShoots(float fireRate = 0)
		{
			if (fireRate > 0)
				timeBetweenShots = 60.0f / fireRate;
			else
				timeBetweenShots = 0.0f;
		}

		public void ExecutePrimaryAction(Vector2 target)
		{
			//Debug.Log("Firing main cannon");
			if (IsReady)
			{
				tool.PrimaryAction(this, target);
				currentTimeBetweenShots.Value = 0.0f;
			}
		}

		public void ExecuteSecondaryAction(Vector2 target)
		{
			if (IsReady)//<- wymagany dodatkowy warunek
			{
				tool.SecondaryAction(this, target);
				currentTimeBetweenShots.Value = 0.0f;// <- Lubiekakao dodaj cooldowny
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
}