using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Terrain
{
    public class TerrainLink : MonoBehaviour
    {
        public TerrainController terrain { get; private set; }

        public void Init()
        {
            var p = transform;

            while (p != null)
            {
                if (p.TryGetComponent<TerrainController>(out var terrain))
                {
                    this.terrain = terrain;
                    break;
                }
                p = p.parent;
            }
        }
    }
}
