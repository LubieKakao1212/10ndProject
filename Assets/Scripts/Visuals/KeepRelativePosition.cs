using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeepRelativePosition : MonoBehaviour
{
    [SerializeField] Transform target;

    private Vector3 relativePos;

    private void Start()
    {
        relativePos = transform.position - target.position;
    }

    private void Update()
    {
        transform.position = target.position + relativePos;
        transform.rotation = Quaternion.identity;
    }
}
