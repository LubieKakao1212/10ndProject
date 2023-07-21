using Elympics;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class GrappleHandler : ElympicsMonoBehaviour, IUpdatable
{
    [SerializeField]
    protected ElympicsFloat targetLength = new ElympicsFloat(2.5f);

    [SerializeField]
    protected ElympicsFloat grappleForce = new ElympicsFloat(1f);

    [SerializeField]
    protected ElympicsFloat gravityFalloffRadius = new ElympicsFloat(2f);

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
            var pos = rigid.position;

            var targetPos = this.targetPos.Value;
            var posDelta = targetPos - pos;
            
            var distance = posDelta.magnitude;

            targetPos = Vector2.LerpUnclamped(targetPos, pos, targetLength.Value / distance);

            var force = targetPos - pos;

            force *= grappleForce.Value;

            var cosTheta = Vector2.Dot(Physics2D.gravity.normalized, posDelta) / distance;

            var gravityRadius = gravityFalloffRadius.Value;

            var gravityOffset = 1f - Mathf.Abs(cosTheta);

            gravityOffset = -gravityOffset * Mathf.Min(distance / gravityRadius, 1f) + 1f;

            //var c = Mathf.Abs(Mathf.Cos(theta));

            force -= Physics2D.gravity * rigid.gravityScale * gravityOffset;

            rigid.AddForce(force);
        }
    }
}
