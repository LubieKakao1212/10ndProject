using Elympics;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GrappleHandler : ElympicsMonoBehaviour, IUpdatable
{
    [SerializeField]
    protected ElympicsFloat targetLength = new ElympicsFloat(2.5f);

    [SerializeField]
    protected ElympicsFloat grappleForce = new ElympicsFloat(1f);

    [field: SerializeField]
    public ElympicsVector2 targetPos { get; private set; } = new ElympicsVector2(new Vector2(0f, 5f));

    [SerializeField]
    protected ElympicsBool isGrappled = new ElympicsBool(true);

    [SerializeField]
    private Rigidbody2D rigid;

    public void ElympicsUpdate()
    {
        if (isGrappled.Value)
        {
            var pos = (Vector2)rigid.position;
            var posDelta = targetPos.Value - pos;
            rigid.AddForce(posDelta * grappleForce.Value);
        }
    }
}
