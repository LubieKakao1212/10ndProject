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
		[SerializeField] private HealthManager healthManager = null;
		public PlayerData GetPlayerData => playerData;
		[SerializeField] private Collider2D playerCollider = null;
		public Collider2D GetPlayerCollider => playerCollider; //Mozliwe ze bedzie trzeba zamienic na "playerColliders[]" jak przybedzie colliderow
		public Transform barrel = null;


		public ElympicsFloat currentTimeBetweenShots = new ElympicsFloat();
		protected float timeBetweenShots = 0.0f;
		public float TimeBetweenShoots => timeBetweenShots;

		protected bool IsReady => currentTimeBetweenShots.Value >= timeBetweenShots;
		//public GameObject Owner => this.transform.root.gameObject;
		public ElympicsFloat gun_angle = new ElympicsFloat();
		[SerializeField] private Transform heldItemPivot = null;
		public Transform HeldItemPivot => heldItemPivot;
		public Vector2 HeldItemDir = new Vector2();
		public Tool tool;

		//public Vector2 AimDirection { get; set; }//kierunek w ktorym celuje (wektor od transform.position do kursora)

		public void Initialize()
		{
			CalculateTimeBetweenShoots(tool ? tool.fireRate : 0);
			if (!playerData)
				playerData = GetComponent<PlayerData>();
		}

		public void Update()
		{
			if(IsPredictableForMe)
			{
				heldItemPivot.right = HeldItemDir;
				return;
			}
			heldItemPivot.eulerAngles = new Vector3(0, 0, gun_angle.Value);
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
			if(healthManager.IsDead.Value)
			{
				return;
			}
			//Debug.Log("Firing main cannon");
			if (IsReady)
			{
				tool.PrimaryAction(this, target);
				currentTimeBetweenShots.Value = 0.0f;
			}
		}

		public void ExecuteSecondaryAction(Vector2 target)
		{
			if(healthManager.IsDead.Value)
			{
				return;
			}
			if (IsReady)//<- wymagany dodatkowy warunek
			{
				tool.SecondaryAction(this, target);
				currentTimeBetweenShots.Value = 0.0f;// <- Lubiekakao dodaj cooldowny
			}
		}

		//protected abstract void PrimaryAction();

		public void ElympicsUpdate()
		{
			//heldItemPivot.right = HeldItemDir;
			gun_angle.Value = heldItemPivot.eulerAngles.z;

			if (!IsReady)
			{
				currentTimeBetweenShots.Value += Elympics.TickDuration;

			}
		}
	}
}