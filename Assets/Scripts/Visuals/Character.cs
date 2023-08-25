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
        private Transform ArmL;
        [SerializeField]
        private Transform ArmR;


        [SerializeField]
        private float armOffset;

        public void HandleOrientation(float dirX)
        {
            var orientation = dirX < 0;

            if (characterOrientation != orientation)
            {
                ArmLLimb.flip = !orientation;
                ArmRLimb.flip = !orientation;

                var armLPos = ArmL.transform.position;
                var armRPos = ArmR.transform.position;

                armLPos.z = orientation ? armOffset : -armOffset;
                armRPos.z = !orientation ? armOffset : -armOffset;

                ArmL.transform.position = armLPos;
                ArmR.transform.position = armRPos;

                characterOrientation = orientation;
            }
        }
    }
}
