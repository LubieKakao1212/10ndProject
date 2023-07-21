using Elympics;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class GrappleHandler : ElympicsMonoBehaviour, IUpdatable
{
    [field: SerializeField]
    public ElympicsFloat TargetLength { get; private set; } = new ElympicsFloat(2.5f);

    [SerializeField]
    protected ElympicsFloat grappleForce = new ElympicsFloat(1f);

    [SerializeField]
    protected ElympicsFloat grappleMaxForce = new ElympicsFloat(1f);

    [SerializeField]
    protected ElympicsFloat gravityFalloffRadius = new ElympicsFloat(2f);

    [SerializeField]
    protected ElympicsFloat targetSpeed = new ElympicsFloat(5f);

    [field: SerializeField]
    public ElympicsVector2 TargetPos { get; private set; } = new ElympicsVector2(new Vector2(0f, 5f));

    [SerializeField]
    protected ElympicsBool isGrappled = new ElympicsBool(true);

    [SerializeField]
    private Rigidbody2D rigid;

    [SerializeField]
    private float breakForce = 10f;

    public void ElympicsUpdate()
    {
        if (isGrappled.Value)
        {
            var pos = rigid.position;

            var targetPos = this.TargetPos.Value;
            var posDelta = targetPos - pos;

            var distance = posDelta.magnitude;

            targetPos = Vector2.LerpUnclamped(targetPos, pos, TargetLength.Value / distance);
            
            var force = targetPos - pos;

            var fMag = force.magnitude;
            var magnitude = Mathf.Min(targetSpeed.Value, fMag * 5f);

            if (fMag > breakForce)
            {
                magnitude = fMag * 5f;
            }

            var targetVelocity = force.normalized * magnitude;
            var velocityDelta = targetVelocity - rigid.velocity;

            var vDeltaMag = velocityDelta.magnitude;

            velocityDelta = (velocityDelta / vDeltaMag) * Mathf.Min(vDeltaMag * grappleForce.Value, grappleMaxForce.Value);

            force = velocityDelta;

            /*force *= grappleForce.Value;

            var cosTheta = Vector2.Dot(Physics2D.gravity.normalized, posDelta) / distance;

            var gravityRadius = gravityFalloffRadius.Value;

            var gravityOffset = 1f - Mathf.Abs(cosTheta);

            gravityOffset = -gravityOffset * Mathf.Min(distance / gravityRadius, 1f) + 1f;

            force -= Physics2D.gravity * rigid.gravityScale * gravityOffset;
*/
            rigid.AddForce(force, ForceMode2D.Force);
        }
    }
}
