using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterAnimations : MonoBehaviour
{
    [SerializeField]
    private Animator animator;

    [SerializeField]
    private Rigidbody2D rigid;

    [SerializeField]
    private PlayerMovement movement;

    private void Awake()
    {
        //movement.OnJump += TriggerJump;
        movement.IsGrounded.ValueChanged += (vOld, vNew) =>
        {
            animator.SetBool("Grounded", vNew);
        };
    }

    private void Update()
    {
        var vel = rigid.velocity;
        var speedX = Mathf.Abs(vel.x);
        animator.SetFloat("SpeedX", speedX);
        animator.SetFloat("VelocityY", vel.y);
    }

    public void TriggerJump()
    {
        animator.SetTrigger("Jump");
    }
}
