using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Tool
{
    [CreateAssetMenu]
    public class Tool : ScriptableObject
    {
        public ToolAction primary;
        public ToolAction secondary;
        public float fireRate;

        public void PrimaryAction(ToolHandler handler, Vector2 target, int ownerIx)
        {
            //Debug.Log("test1 " + primary);
            //Debug.Log("test2 " + secondary);
            if (!primary)
            {
                Debug.Log("OMGWTFBBQ null Tool, you tool!");
                return;
            }
            primary.Execute(handler, target, ownerIx);
        }

        public void SecondaryAction(ToolHandler handler, Vector2 target, int ownerIx)
        {
            //Debug.Log("test1 " + primary);
            //Debug.Log("test2 " + secondary);
            if (!secondary)
            {
                Debug.Log("OMGWTFBBQ null Tool, you tool!");
                return;
            }
            secondary.Execute(handler, target, ownerIx);
        }
    }
}