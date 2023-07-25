using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu]
public class Tool : ScriptableObject
{
    public ToolAction primary;
    public ToolAction secondary;
    public float fireRate;
}