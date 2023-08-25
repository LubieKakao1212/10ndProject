using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Map.Obstacle
{
    public class KillGround : MonoBehaviour
    {
        private void OnCollisionEnter2D(Collision2D collision)
        {
            var health = collision.collider.GetComponent<HealthManager>();

            if (health)
            {
                health.SetDead();
            }
        }
    }
}