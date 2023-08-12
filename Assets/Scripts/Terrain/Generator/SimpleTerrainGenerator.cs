using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Terrain.Generator
{
    [CreateAssetMenu(menuName = "Terrain/Generator/Simple")]
    public class SimpleTerrainGenerator : TerrainGeneratorBase
    {
        [SerializeField]
        private float size;

        [SerializeField]
        private Vector2 center;

        [SerializeField]
        private Vector2 scale;

        public override float GetValueAt(Vector2Int pos)
        {
            var p = pos - center;
            return Mathf.Max(Mathf.Abs(p.x / scale.x), Mathf.Abs(p.y / scale.y)) - size;
        }
    }
}