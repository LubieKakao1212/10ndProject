using Elympics;
using System.Collections;
using System.Collections.Generic;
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

        private void Start()
        {
            healthManager.IsDead.ValueChanged += (vOld, vNew) =>
            {
                if (vOld != vNew)
                {
                    if (vNew)
                    {
                        OnDeath();
                    }else
                    {
                        if (Elympics.IsClient)
                        {
                            SetSystemsState(true);
                        }
                    }
                }
            };
        }

        private void OnDeath()
        {
            Despawn();
            RespawnManager.Instance.AddTimerForPlayer(this);
        }

        public void Respawn(Transform spawnPoint)
        {
            transform.position = spawnPoint.position;
            healthManager.ResetHealth();

            SetSystemsState(true);
        }

        private void Despawn()
        {
            SetSystemsState(false);
        }

        private void SetSystemsState(bool state)
        {
            foreach (var system in systemsToDisable)
            {
                system.enabled = state;
            }
            visualsRoot.SetActive(state);
        }
    }
}
