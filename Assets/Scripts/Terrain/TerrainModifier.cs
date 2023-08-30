using Elympics;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Util;

namespace Terrain
{
    public class TerrainModifier : ElympicsMonoBehaviour, IInitializable, IUpdatable
    {
        [Min(0f)]
        [SerializeField]
        private float radius;
        [SerializeField]
        private float delta;

        [Range(0f, 1f)]
        [SerializeField]
        private float falloff;
        
        [SerializeField]
        private FalloffType falloffType = FalloffType.Exponential | FalloffType.Quintic;

        [SerializeField]
        private TerrainController terrain;
        [SerializeField]
        private TerrainSync sync;

        private bool wasUsed;

        public void Update()
        {
            /*if (!wasUsed)
            {
                DoDamage();
                wasUsed = false;
            }*/
        }

        public void Initialize()
        {
            /*radius = new ElympicsFloat();
            delta = new ElympicsFloat();
            falloff = new ElympicsFloat();*/
        }

        public void SetData(float radius, float falloff, float delta = -1.5f)
        {
            this.radius = radius;
            this.falloff = falloff;
            this.delta = delta;
        }

        [ContextMenu("DoDamage")]
        public void DoDamage()
        {
            terrain.SilentModifyCircle(transform.position, radius, delta, falloff, falloffType);
            terrain.RemeshChanges();
            sync.WriteTerrain();
        }

        private void OnDrawGizmosSelected()
        {
            var c = Gizmos.color;
            Gizmos.color = Color.red;

            Gizmos.DrawWireSphere(transform.position, radius);

            Gizmos.color = c;
        }

        public void ElympicsUpdate()
        {

        }
    }
}