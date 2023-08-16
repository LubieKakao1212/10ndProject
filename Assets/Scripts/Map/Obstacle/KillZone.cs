using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Map.Obstacle
{
    public class KillZone : MonoBehaviour
    {
        private void OnTriggerEnter2D(Collider2D collision)
        {
            var health = collision.GetComponent<HealthManager>();

            if (health)
            {
                health.SetDead();
            }
        }
    }
}
