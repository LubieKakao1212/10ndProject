using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GrappleVisuals : MonoBehaviour
{
    [SerializeField]
    private GrappleHandler grapple;

    [SerializeField]
    private LineRenderer line;

    void Start()
    {
        line.positionCount = 2;
        line.SetPosition(1, grapple.TargetPos.Value);
/*
        grapple.targetPos.ValueChanged += (vOld, vNew) => line.SetPosition(1, vNew);*/
    }

    void Update()
    {
        line.SetPosition(0, transform.position);
        line.SetPosition(1, grapple.TargetPos.Value);
    }
}
