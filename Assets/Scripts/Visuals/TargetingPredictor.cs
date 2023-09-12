using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Elympics;
using Tool.Action;

namespace Visuals
{
    public class TargetingPredictor : MonoBehaviour
    {
        [SerializeField] private GameObject predictor = null;
        private List<Transform> targetingPoints = new List<Transform>();
        [SerializeField] private float timeIncrement;
        [SerializeField] private float gravity;
        public ProjectileAction projectileAction;

        [SerializeField] private Transform barrel = null;
        [SerializeField] private Transform pivot = null;

        void Awake()
        {
            foreach (SpriteRenderer spriteRenderer in predictor.GetComponentsInChildren<SpriteRenderer>())
            {
                targetingPoints.Add(spriteRenderer.transform);
                spriteRenderer.enabled = true;
            }
        }

        void Update()
        {
            Vector3 newPos = Vector3.zero;
            float theta = pivot.localRotation.eulerAngles.z;
            float cosTheta = Mathf.Cos(theta * Mathf.Deg2Rad);
            float sinTheta = Mathf.Sin(theta * Mathf.Deg2Rad);
            var spacing = 0.94f * timeIncrement; //0.94 = projectile mass
            var dX = spacing * cosTheta;
            var dY = spacing * sinTheta;

            for (int i = 0; i < targetingPoints.Count; i++)
            {

                newPos.x = (i + 1) * dX; 
                newPos.y = (i + 1) * dY; // - gravity * timeIncrement * timeIncrement * (i + 1) * (i + 1) / 2;
                targetingPoints[i].localPosition = newPos;
            }
        }

    }
}
