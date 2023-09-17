using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Elympics;
using Terrain;
using Tool.Visuals;

namespace Tool.Projectile 
{
    public class Projectile : ElympicsMonoBehaviour, IUpdatable, IInitializable
    { 
        [SerializeField] private float explosionRadius = 1.0f;
        [SerializeField] private float damage = 75.0f;
        [SerializeField] private float terrainDamage = 2.0f;

        [SerializeField]
        private ExplosionVisuals explosionVisuals;
        
        protected ElympicsBool WasDetonated = new ElympicsBool(false);

        public virtual void ElympicsUpdate()
        {
            if (WasDetonated.Value)
            {
                Detonate();
            }
        }

        public virtual void Initialize()
        {

        }

        protected virtual void Detonate()
        {
            Vector2 origin = transform.position;
            ToolUtility.DoMixedAOEWithVisuals(Elympics, explosionVisuals, origin, explosionRadius, damage, terrainDamage : terrainDamage, ownerIx: (int)this.PredictableFor);

            ElympicsDestroy(gameObject);
        }

        protected virtual void InvokeDetonation()
        {
            WasDetonated.Value = true;
        }
    }
}