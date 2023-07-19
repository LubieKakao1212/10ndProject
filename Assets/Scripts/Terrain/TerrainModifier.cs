using Elympics;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Util;

namespace Terrain
{
    public class TerrainModifier : ElympicsMonoBehaviour, IInitializable, IUpdatable
    {
        [SerializeField]
        private ElympicsFloat radius;
        [SerializeField]
        private ElympicsFloat delta;

        [SerializeField]
        private ElympicsFloat falloff;
        
        [SerializeField]
        private FalloffType falloffType = FalloffType.Exponential | FalloffType.Quintic;

        private bool wasUsed;

        public void Update()
        {
            if (!wasUsed)
            {
                DoDamage();
                wasUsed = false;
            }
        }

        public void Initialize()
        {
            radius = new ElympicsFloat();
            delta = new ElympicsFloat();
            falloff = new ElympicsFloat();
        }

        public void SetData(float radius, float falloff, float delta = -1.5f)
        {
            this.radius.Value = radius;
            this.falloff.Value = falloff;
            this.delta.Value = delta;
        }

        [ContextMenu("DoDamage")]
        private void DoDamage()
        {
            //TerrainManager.Instance.SilentModifyCircle(transform.position, radius.Value, delta.Value, falloff.Value, falloffType);
            //TerrainManager.Instance.RemeshChanges();
        }

        private void OnDrawGizmosSelected()
        {
            var c = Gizmos.color;
            Gizmos.color = Color.red;

            Gizmos.DrawWireSphere(transform.position, radius.Value);

            Gizmos.color = c;
        }

        public void ElympicsUpdate()
        {

        }
    }
}