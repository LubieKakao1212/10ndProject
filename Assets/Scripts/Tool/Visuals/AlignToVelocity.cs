using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Tool.Visuals
{
    public class AlignToVelocity : MonoBehaviour
    {
        [SerializeField]
        private Rigidbody2D rigid;

        private void Update()
        {
            transform.up = rigid.velocity.normalized;
        }
    }
}