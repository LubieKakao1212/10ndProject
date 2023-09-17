using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Elympics;
using System;
using Visuals;

namespace Tool
{
	public class ToolHandler : ElympicsMonoBehaviour, IInitializable, IUpdatable
	{
		//[SerializeField] protected float fireRate = 60.0f;
		[SerializeField] private Sprite weaponSprite = null;
		[SerializeField] private PlayerData playerData = null;
		[SerializeField] private HealthManager healthManager = null;

		public PlayerData PlayerData => playerData;
		[SerializeField] private Rigidbody2D playerRb = null;
		public Rigidbody2D GetPlayerRb => playerRb;
		[SerializeField] private Collider2D playerCollider = null;

        [SerializeField]
        private Character character;
        public Collider2D GetPlayerCollider => playerCollider; //Mozliwe ze bedzie trzeba zamienic na "playerColliders[]" jak przybedzie colliderow

		public ElympicsFloat currentTimeBetweenShots = new ElympicsFloat();
		protected float timeBetweenShots = 0.0f;
		public float TimeBetweenShoots => timeBetweenShots;

		protected bool IsReady => currentTimeBetweenShots.Value >= timeBetweenShots;
		//public GameObject Owner => this.transform.root.gameObject;
		[SerializeField]
		public ElympicsFloat gun_angle = new ElympicsFloat();
		[SerializeField] private Transform handsTargetPivot = null;
		[field: SerializeField] public Transform Barrel { get; private set; }

        public Transform HeldItemPivot => handsTargetPivot;
		public Tool tool;

		//public Vector2 AimDirection { get; set; }//kierunek w ktorym celuje (wektor od transform.position do kursora)

		public void Initialize()
		{
			CalculateTimeBetweenShoots(tool ? tool.fireRate : 0);
			if (!playerData)
				playerData = GetComponent<PlayerData>();
			
			if (!playerRb)
				playerRb = GetComponent<Rigidbody2D>();
			
			gun_angle.ValueChanged += (vOld, vNew) =>
			{
				SetDirection(vNew);
			};
		}

		public void Update()
		{
			/*if(IsPredictableForMe)
			{
				handsTargetPivot.right = HeldItemDir;
				return;
			}
			handsTargetPivot.eulerAngles = new Vector3(0, 0, gun_angle.Value);*/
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
				tool.PrimaryAction(this, target, (int)this.PredictableFor); //update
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
				tool.SecondaryAction(this, target, (int)this.PredictableFor);
				currentTimeBetweenShots.Value = 0.0f;// <- Lubiekakao dodaj cooldowny
			}
		}

		//protected abstract void PrimaryAction();

		public void ElympicsUpdate()
		{
			//heldItemPivot.right = HeldItemDir;
			//gun_angle.Value = handsTargetPivot.eulerAngles.z;

			if (!IsReady)
			{
				currentTimeBetweenShots.Value += Elympics.TickDuration;

			}
		}

        internal void HandleMousePosition(Vector2 mousePos)
        {
            if (IsPredictableForMe)
            {
                var dir = mousePos - (Vector2)handsTargetPivot.position;
                gun_angle.Value = Mathf.Atan2(dir.y, dir.x);
            }
        }

		private void SetDirection(float angle)
		{
			var dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            handsTargetPivot.right = dir;

            character.HandleOrientation(dir.x);
        }
    }
}