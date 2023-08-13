using System.Collections;
using System.Collections.Generic;
using TMPro;
using Tool.Projectile;
using UnityEngine;

namespace Tool.Visuals
{
    public class FuseDisplay : MonoBehaviour
    {
        [SerializeField]
        private TextMeshPro Label;

        private void Start()
        {
            GetComponent<IFuseProvider>().FuseChanged += (value) => 
            {
                if (value > 0)
                {
                    Label.text = value.ToString();
                }
                else
                {
                    Label.text = "";
                }
            };
        }
    }
}