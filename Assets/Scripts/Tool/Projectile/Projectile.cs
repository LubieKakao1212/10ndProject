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
        [SerializeField] private float lifeTime = 10.0f;
        //[SerializeField] private float fuse = 1.5f;
        /*private ElympicsFloat timer = new ElympicsFloat(0.0f); //uzywany zarowno do lifeTime jak i do fuse. Jesli isFuseLit, lifeTime przestaje miec znaczenie*/
        //private ElympicsBool isReadyToDetonate = new ElympicsBool(false);

        [SerializeField] private float explosionRadius = 1.0f;
        [SerializeField] private float damage = 75.0f;

        [SerializeField]
        private ExplosionVisuals explosionVisuals;

        public virtual void ElympicsUpdate()
        {

        }

        public virtual void Initialize()
        {
            
        }

        /*void OnCollisionEnter2D(Collision2D collision)
        {
            //Debug.Log(collision.collider.tag + " " + collision.gameObject.name);
            if (collision.collider.tag == "Player" && !isFuseLit)
            {
                isReadyToDetonate.Value = true;
            }
            else if (!isFuseLit)
            {
                timer.Value = 0;
                isFuseLit = true;
            }
        }*/


        protected virtual void Detonate()
        {
            Vector2 origin = transform.position;
            ToolUtility.DoMixedAOEWithVisuals(Elympics, explosionVisuals, origin, explosionRadius, damage);

            //ElympicsDestroy(gameObject);
        }

        protected virtual void OnDestroy()
        {
            Detonate();
        }
    }
}