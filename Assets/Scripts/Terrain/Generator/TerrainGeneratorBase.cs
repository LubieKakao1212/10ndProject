using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Terrain.Generator
{
    
    public abstract class TerrainGeneratorBase : ScriptableObject
    {
        protected int seed;

        public void SetSeed(int seed)
        {
            this.seed = seed;
            Reseed();
        }

        public abstract float GetValueAt(Vector2Int pos);

        protected virtual void Reseed() { }
    }
}