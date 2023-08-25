using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;

namespace Networking
{
    public class TransformInterpolator : MonoBehaviour
    {
        [SerializeField]
        private Transform interpolationTarget;

        [SerializeField]
        private Action Position;
        private Vector3 currentPosition;
        private Vector3 previousPosition;

        [SerializeField]
        private Action Rotation;
        private Quaternion currentRotation;
        private Quaternion previousRotation;

        private void OnEnable()
        {
            ElympicsSystem.Tick += UpdateTargets;
        }

        private void OnDisable()
        {
            ElympicsSystem.Tick -= UpdateTargets;
        }

        private void Update()
        {
            if (!ElympicsSystem.IsClient)
            {
                return;
            }

            var t = ElympicsSystem.ElympicsTimeSinceLastTick;
            t /= ElympicsSystem.ElympicsTickDuration;

            switch(Position)
            {
                case Action.Interpolate:
                    transform.position = Vector3.Lerp(previousPosition, currentPosition, t);
                    break;
                case Action.Snap:
                    transform.position = interpolationTarget.position;
                    break;
                case Action.SnapLocal:
                    transform.localPosition = interpolationTarget.localPosition;
                    break;
                case Action.Zero:
                    transform.position = Vector3.zero;
                    break;   
            }

            switch (Rotation)
            {
                case Action.Interpolate:
                    transform.rotation = Quaternion.Slerp(previousRotation, currentRotation, t);
                    break;
                case Action.Snap:
                    transform.rotation = interpolationTarget.rotation;
                    break;
                case Action.Zero:
                    transform.rotation = Quaternion.identity;
                    break;
            }
        }

        private void UpdateTargets()
        {
            if (Position == Action.Interpolate)
            {
                previousPosition = currentPosition;
                currentPosition = interpolationTarget.position;
            }

            if (Rotation == Action.Interpolate)
            {
                previousRotation = currentRotation;
                currentRotation = interpolationTarget.rotation;
            }
        }

        public enum Action
        {
            Ignore = 0,
            Snap = 1,
            SnapLocal = 2,
            Interpolate = 3,
            Zero = 4,
        }
    }
}