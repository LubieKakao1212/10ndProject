using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class PlayerGrappleMovement : MonoBehaviour
{
    [SerializeField]
    private Rigidbody2D rigid;

    public GrappleControls input;

    [SerializeField]
    private float forceAmount;

    [SerializeField]
    private float lengthChangeSpeed;

    [SerializeField]
    private GrappleHandler grapple;

    void Awake()
    {
        input = new GrappleControls();
        input.Enable();
    }

    private void FixedUpdate()
    {
        var force = input.Grapple.Movement.ReadValue<Vector2>();

        rigid.AddForce(force * forceAmount, ForceMode2D.Force);

        grapple.TargetLength.Value += input.Grapple.Length.ReadValue<float>() * Time.fixedDeltaTime * lengthChangeSpeed;
    }
}
