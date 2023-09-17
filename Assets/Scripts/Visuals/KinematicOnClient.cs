using Elympics;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KinematicOnClient : ElympicsMonoBehaviour, IInitializable
{
    [SerializeField]
    private Rigidbody2D rb;

    public void Initialize()
    {
        if (Elympics.IsClient)
        {
            rb.isKinematic = true;
        }
    }
}
