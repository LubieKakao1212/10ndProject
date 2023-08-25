using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[SerializeField]
public class CopyLocalTransform : MonoBehaviour
{
    [SerializeField]
    private Transform source;

    [SerializeField]
    private bool position;

    [SerializeField]
    private bool rotation;

    [SerializeField]
    private bool scale;
    
    private void Update()
    {
        var t = transform;
        if (position)
        {
            t.localPosition = source.localPosition;
        }

        if (rotation)
        {
            t.localRotation = source.localRotation;
        }

        if (scale)
        {
            t.localScale = source.localScale;
        }
    }

}
