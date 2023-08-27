using Elympics;
using JetBrains.Annotations;
using MessagePack.Resolvers;
using Networking;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Terrain.Generator
{
    public class TerrainFiller : ElympicsMonoBehaviour, IInitializable
    {
        [SerializeField]
        private TerrainGeneratorBase generator;

        [SerializeField]
        private TerrainController terrain;

        [SerializeField]
        private TerrainSync sync;

        private bool generated;

        [ContextMenu("Regenerate")]
        public void Generate()
        {
            if (!Elympics.IsServer)
            {
                return;
            }
            
            //terrain.RemeshAll();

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
            //WaitingServerHandler.OnGameReady += Generate;
            Generate();
            generated = false;
        }
    }
}