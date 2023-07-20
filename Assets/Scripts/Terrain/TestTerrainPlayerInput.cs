using Elympics;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Terrain
{
    public class TestTerrainPlayerInput : ElympicsMonoBehaviour, IInputHandler, IUpdatable
    {
        private bool trigger;

        [SerializeField]
        private TerrainModifier mod;

        public void ElympicsUpdate()
        {
            if (Elympics.IsServer)
            {
                if (ElympicsBehaviour.TryGetInput(ElympicsPlayer.FromIndex(0), out var reader, 0))
                {
                    reader.ReadBoolean();
                    mod.DoDamage();
                }
            }
        }

        public void OnInputForBot(IInputWriter inputSerializer)
        {
            
        }

        public void OnInputForClient(IInputWriter inputSerializer)
        {
            if (trigger)
            {
                inputSerializer.Write(true);
                trigger = false;
            }
        }

        [ContextMenu("Commence!!")]
        public void DoDamage()
        {
            trigger = true;
        }
    }
}