using Elympics;
using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

namespace Spawning
{
    public class PlayerRespawner : ElympicsMonoBehaviour
    {
        [SerializeField]
        private HealthManager healthManager;

        [SerializeField]
        private Behaviour[] systemsToDisable;

        [SerializeField]
        private GameObject visualsRoot;
        public event Action<int, int> HasBeenKilled; //<int victim, int killer>
        public event Action HasRespawned;

        private Rigidbody2D rb;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            healthManager.IsDead.ValueChanged += (vOld, vNew) =>
            {
                if (Elympics.IsClient)
                {
                    if (vOld != vNew)
                    {
                        if (vNew)
                        {
                            Despawn();
                        }
                        else
                        {
                            SetSystemsState(true);
                        }
                    }
                }
            };

            if (Elympics.IsServer)
            {
                healthManager.OnLocalDeath += OnDeath;
            }
        }

        private void OnDeath(int killer)
        {
            Despawn();
            HasBeenKilled?.Invoke((int)PredictableFor, killer);
            RespawnManager.Instance.AddTimerForPlayer(this);
        }

        public void Respawn(Transform spawnPoint)
        {
            //transform.position = spawnPoint.position;
            healthManager.ResetHealth();

            SetSystemsState(true);
            rb.position = spawnPoint.position;
            HasRespawned?.Invoke();
        }

        private void Despawn()
        {
            SetSystemsState(false);
            transform.position = RespawnManager.Instance.Graveyard.position;
        }

        private void SetSystemsState(bool state)
        {
            gameObject.SetActive(state);
        }
    }
}
