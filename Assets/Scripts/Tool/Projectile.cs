using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Elympics;
using Terrain;

namespace Tool
{
    public class Projectile : ElympicsMonoBehaviour, IUpdatable, IInitializable
    {
        [SerializeField] private float lifeTime = 10.0f;
        [SerializeField] private float fuse = 1.5f;
        private ElympicsFloat timer = new ElympicsFloat(0.0f); //uzywany zarowno do lifeTime jak i do fuse. Jesli isFuseLit, lifeTime przestaje miec znaczenie
        private ElympicsBool isReadyToDetonate = new ElympicsBool(false);

        [SerializeField] private float explosionRadius = 1.0f;
        [SerializeField] private float terrainDamageRadiusScale = 1.1f;
        [SerializeField] private float damage = 75.0f;

        [SerializeField]
        private GameObject explosionVisuals;

        private bool isFuseLit = false;
        public void Initialize()
        {

        }

        void OnCollisionEnter2D(Collision2D collision)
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
        }

        private void DetonateNow()
        {
            Vector2 origin = transform.position;
            Collider2D[] resoults = Physics2D.OverlapCircleAll(origin, explosionRadius);
            foreach (Collider2D resoult in resoults)
            {
                //Debug.Log(resoult.name);
                if (resoult.tag == "Player")
                {
                    if (resoult.transform.TryGetComponent(out HealthManager healthManager))
                    {
                        healthManager.ChangeHealth(-damage);
                    }
                }
            }

            if (Elympics.IsServer)
            {
                TerrainManager.Instance.SilentModifyCircle(transform.position, explosionRadius * terrainDamageRadiusScale, -2f, falloffType: Util.FalloffType.Quintic);
                TerrainManager.Instance.Dirtify();
            }


            ElympicsDestroy(this.gameObject);
        }

        public void ElympicsUpdate()
        {

            timer.Value += Elympics.TickDuration;
            if (isFuseLit)
            {
                if (timer.Value >= fuse)
                {
                    DetonateNow();
                }
            }
            else
            {
                if (timer.Value >= lifeTime)
                {
                    DetonateNow();
                }
            }

            if (isReadyToDetonate.Value)
            {
                DetonateNow();
            }
        }
    }
}