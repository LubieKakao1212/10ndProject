using Elympics;
using JetBrains.Annotations;
using MessagePack.Resolvers;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Terrain.Generator
{
    public class TerrainFiller : ElympicsMonoBehaviour, IUpdatable, IInitializable
    {
        [SerializeField]
        private TerrainGeneratorBase generator;

        [SerializeField]
        private TerrainManager terrain;

        [SerializeField]
        private TerrainSync sync;

        private bool generated;

        public void ElympicsUpdate()
        {
            if (!Elympics.IsServer)
            {
                return;
            }
            if (generated)
            {
                return;
            }
            generated = true;
            
            terrain.RemeshAll();

            generator.SetSeed(Random.Range(1337, 1337 * 8));

            foreach (var pos in terrain.Bounds.allPositionsWithin)
            {
                terrain.SilentModify(pos, generator.GetValueAt(pos));
            }

            terrain.RemeshChanges();
            sync.WriteTerrain();
        }

        public void Initialize()
        {
            generated = false;
        }

        /*private void FixedUpdate() 
        {
            if (Elympics.IsServer)
            {
                return;
            }
            if(generated) {
                return; 
            }
            generated = false;
            terrain.RemeshAll();
        }*/
    }
}