using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D.IK;

namespace Visuals
{
    public class Character : MonoBehaviour
    {
        /// <summary>
        /// true => left; false => right
        /// </summary>
        private bool characterOrientation;

        [SerializeField]
        private LimbSolver2D ArmLLimb;
        [SerializeField]
        private LimbSolver2D ArmRLimb;

        [SerializeField]
        private Transform TargetNear;
        [SerializeField]
        private Transform TargetFar;

        [SerializeField]
        private Transform ArmL;
        [SerializeField]
        private Transform ArmR;
        
        [SerializeField]
        private float armOffset;

        [SerializeField]
        private SpriteRenderer weaponSprite;

        [SerializeField]
        private SpriteRenderer characterSprite;

        private float weaponX;

        private void Awake()
        {
            weaponX = weaponSprite.transform.localPosition.x;   
        }

        public void HandleOrientation(float dirX)
        {
            var orientation = dirX < 0;

            if (characterOrientation != orientation)
            {
                ArmLLimb.flip = !orientation;
                ArmRLimb.flip = !orientation;

                ArmLLimb.GetChain(0).target = orientation ? TargetNear : TargetFar;
                ArmRLimb.GetChain(0).target = !orientation ? TargetNear : TargetFar;

                var armLPos = ArmL.transform.position;
                var armRPos = ArmR.transform.position;

                armLPos.z = orientation ? armOffset : -armOffset;
                armRPos.z = !orientation ? armOffset : -armOffset;

                ArmL.transform.position = armLPos;
                ArmR.transform.position = armRPos;

                weaponSprite.flipX = !orientation;
                weaponSprite.transform.localEulerAngles = orientation ? new Vector3(0f, 0f, 180f) : Vector3.zero;

                var weaponPos = weaponSprite.transform.localPosition;
                weaponPos.x = orientation ? -weaponX : weaponX;
                weaponSprite.transform.localPosition = weaponPos;

                characterSprite.flipX = orientation;

                characterOrientation = orientation;
            }
        }
    }
}
