//#define Debug

#if Debug
//Prevents builds while debud is enabled
using UnityEditor;
#endif

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Elympics;
using UnityEngine.Assertions;

namespace Tool.Action
{
    [CreateAssetMenu]
    public class ProjectileAction : ToolAction
    {
        [SerializeField] private GameObject projectilePrefab;
        [SerializeField] private float launchVelocity = 10f;
        [SerializeField] private float projectileTempoMul = 1f;

        [SerializeField] private float projectileDamage = 25f;
        [SerializeField] private float explosionRadius = 10f;

        [Tooltip("You probably don't want to touch this")]
        [SerializeField] private float terrainDamage = 2f;

        [Header("Debug")]
        [SerializeField] private Vector2 dir;        
        [SerializeField] private Vector2 origin;
        public override void Execute(ToolHandler handler, Vector2 target, int ownerIx)
        {
            Vector2 origin = handler.transform.position;
            dir = (target - origin).normalized;
            var projectileObj = handler.ElympicsInstantiate(projectilePrefab.gameObject.name, handler.PlayerData.PlayerId);//<-- DOUBLE CHECK IF RIGHT PREDICTABLE FOR VALUE SET
            //var projectile = handler.ElympicsInstantiate(projectilePrefab.gameObject.name, ElympicsPlayer.World);

            // ^^^ ummm... nie mam pojecia czemu to dziala
#if Debug
            dir = this.dir;
            var pos = this.origin;
#else
            var pos = handler.Barrel.position;
#endif      
            Physics2D.IgnoreCollision(handler.GetPlayerCollider, projectileObj.GetComponent<Collider2D>());
            Rigidbody2D rb = projectileObj.GetComponent<Rigidbody2D>();
            rb.position = pos;
            rb.isKinematic = false;
            rb.velocity = launchVelocity * projectileTempoMul * dir;
            rb.gravityScale *= projectileTempoMul * projectileTempoMul;

            var projectileCmp = projectileObj.GetComponent<Projectile.Projectile>();
            projectileCmp.damage = projectileDamage;
            projectileCmp.explosionRadius = explosionRadius;
            projectileCmp.terrainDamage = terrainDamage;
        }
    }
}