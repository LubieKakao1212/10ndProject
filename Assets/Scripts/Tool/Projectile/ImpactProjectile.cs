using Elympics;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Tool.Projectile
{
    public class ImpactProjectile : Projectile
    { 
        private void OnCollisionEnter2D(Collision2D collision)
        {
            InvokeDetonation();
        }
    }
}