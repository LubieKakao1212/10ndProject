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
        movement.OnJump += TriggerJump;
    }

    private void Update()
    {
        animator.SetFloat("SpeedY", rigid.velocity.y);
    }

    private void TriggerJump()
    {
        animator.SetTrigger("Jump");
    }
}
