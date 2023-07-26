using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Elympics;

[CreateAssetMenu]
public class ProjectileAction : ToolAction
{
    public GameObject projectilePrefab;
    public float launchForce = 0;
    public override void Execute(ToolHandler handler, Vector2 target)
    {
        Vector2 dir = new Vector2();
        Vector2 origin = handler.transform.position;
        dir = target - origin;
        var projectile = handler.ElympicsInstantiate(projectilePrefab.gameObject.name, ElympicsPlayer.All);//ElympicsPlayer.FromIndex(handler.GetPlayerData.PlayerId));
        // ^^^ ummm... nie mam pojecia czemu to dziala
        projectile.transform.position = handler.barrel.position;
        projectile.transform.rotation = handler.barrel.rotation;
        
        Rigidbody2D rb = projectile.GetComponent<Rigidbody2D>();
        rb.isKinematic = false;
        rb.AddForce(dir * launchForce, ForceMode2D.Impulse);
        Physics2D.IgnoreCollision(handler.GetPlayerCollider, projectile.GetComponent<Collider2D>());
    }
}
