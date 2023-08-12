using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Tool.Visuals
{
    public class ExplosionVisuals : MonoBehaviour
    {
        public float Radius 
        {
            set
            {
                var r2 = value * 2f;
                transform.localScale = new Vector3(r2, r2, 1);
            }
        }

        [SerializeField]
        private float lifetime;

        private void Start()
        {
            Destroy(gameObject, lifetime);
        }
    }
}
