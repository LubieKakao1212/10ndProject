using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Tool
{
    [CreateAssetMenu]
    public abstract class ToolAction : ScriptableObject
    {
        //public float alpha;
        public abstract void Execute(ToolHandler handler, Vector2 target, int ownerIx);

        //protected abstract void Action();
    }
}