using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Elympics;

namespace Tool.Action
{
    [CreateAssetMenu]
    public class ProjectileAction : ToolAction
    {
        public GameObject projectilePrefab;
        public float launchForce = 0;
        public override void Execute(ToolHandler handler, Vector2 target, int ownerIx)
        {
            Vector2 dir = new Vector2();
            Vector2 origin = handler.transform.position;
            dir = (target - origin).normalized;
            var projectile = handler.ElympicsInstantiate(projectilePrefab.gameObject.name, handler.PlayerData.PlayerId);//<-- DOUBLE CHECK IF RIGHT PREDICTABLE FOR VALUE SET
            //var projectile = handler.ElympicsInstantiate(projectilePrefab.gameObject.name, ElympicsPlayer.World);

            // ^^^ ummm... nie mam pojecia czemu to dziala
            projectile.transform.position = handler.Barrel.position;
            projectile.transform.rotation = handler.Barrel.rotation;

            Physics2D.IgnoreCollision(handler.GetPlayerCollider, projectile.GetComponent<Collider2D>());
            Rigidbody2D rb = projectile.GetComponent<Rigidbody2D>();
            rb.isKinematic = false;
            rb.velocity = handler.GetPlayerRb.velocity * Vector2.right;
            rb.AddForce(dir * launchForce, ForceMode2D.Impulse);
        }
    }
}