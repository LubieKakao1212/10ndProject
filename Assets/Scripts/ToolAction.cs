using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public abstract class ToolAction : ScriptableObject
{
    public void Execute(ToolHandler handler)
    {
        Action();
    }

    protected abstract void Action();
}
