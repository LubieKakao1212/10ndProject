using Elympics;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Timeline.Actions;
using UnityEngine;

namespace Networking
{
    public class OnlyLocal : ElympicsMonoBehaviour
    {
        [SerializeField]
        private Ownership availableFor;

        [SerializeField]
        private GameObject[] affectedObjects;

        private void Awake()
        {
            if (IsPredictableForMe)
            {
                if (availableFor == Ownership.PredictabeOnly || Elympics.IsClient)
                {
                    return;
                }
            }
            foreach (var obj in affectedObjects)
            {
                obj.SetActive(false);
            }
        }

        public enum Ownership 
        { 
            PredictabeOnly,
            LocalClientOnly
        }
    }
}
