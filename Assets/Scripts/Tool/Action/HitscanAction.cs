using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Tool.Action
{
    [CreateAssetMenu]
    public class HitscanAction : ToolAction
    {
        public float alpha;
        public float range;
        public override void Execute(ToolHandler handler, Vector2 target, int ownerIx)
        {
            Vector2 dir = new Vector2();
            Vector2 origin = handler.transform.position;
            dir = target - origin;

            RaycastHit2D hit = Physics2D.Raycast(origin, dir, range);
            if (hit)
            {
                Debug.Log("hit something: " + hit.collider.gameObject.name);
                if (hit.collider.tag == "Player")
                {
                    if (hit.transform.TryGetComponent(out HealthManager healthManager))
                    {
                        healthManager.ChangeHealth(-alpha, ownerIx);
                    }
                    else
                    {
                        Debug.Log("OMGWTFBBQ Error! - no HealthManager detected! Targeted object: " + hit.transform.gameObject.name);
                    }
                }
            }
        }
    }
}
