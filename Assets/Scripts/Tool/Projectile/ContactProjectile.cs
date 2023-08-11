using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Tool.Projectile
{
    public class ContactProjectile : Projectile
    {
        private void OnCollisionEnter2D(Collision2D collision)
        {
            ElympicsDestroy(gameObject);
        }
    }
}