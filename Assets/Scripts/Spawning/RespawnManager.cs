using Elympics;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Assertions;
using Util;
using Util.Timing;

namespace Spawning
{
    public class RespawnManager : ElympicsMonoBehaviour, IUpdatable, IInitializable 
    {
        public static RespawnManager Instance { get; private set; }

        [SerializeField]
        private BucketRandom<Transform> respawnPoints;

        [SerializeField]
        private float respawnTime;

        [field: SerializeField]
        public Transform Graveyard { get; private set; }

        private HashSet<AutoTimeMachine> respawnTimers;

        private List<AutoTimeMachine> machinesToRemove;
        
        public void Initialize()
        {
            Assert.IsNull(Instance, $"Duplicate {nameof(RespawnManager)} on {this} and {Instance}");
            Instance = this;

            respawnTimers = new HashSet<AutoTimeMachine>();
            machinesToRemove = new List<AutoTimeMachine>();
        }

        public void ElympicsUpdate()
        {
            foreach (var m in respawnTimers)
            {
                m.Forward(Elympics.TickDuration);
            }
            respawnTimers.ExceptWith(machinesToRemove);
            machinesToRemove.Clear();
        }

        public void AddTimerForPlayer(PlayerRespawner player)
        {
            if (!Elympics.IsServer)
            {
                return;
            }

            var m = new AutoTimeMachine(null, respawnTime);
            
            m.Action = () =>
            {
                player.Respawn(respawnPoints.GetRandom());
                machinesToRemove.Add(m);
            };

            respawnTimers.Add(m);
        }

        /*public void MovePlayerToSpawnpoint(PlayerRespawner player)
        {
           //;
        }*/
    }
}
