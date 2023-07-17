using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    PlayerControls input = null;
    private float currentMovementX;
    private Rigidbody2D rb;

    [SerializeField]
    private float walkingSpeed = 0.5f;

    private void Awake ()
    {
        rb = GetComponent<Rigidbody2D>();
        input = new PlayerControls();
    }

    private void FixedUpdate()
    {
        //Debug.Log(currentMovementX);
        rb.velocity = new Vector2(currentMovementX * walkingSpeed, rb.velocity.y);
    }

    private void OnLeftRightPerformed(InputAction.CallbackContext value)
    {
        currentMovementX = value.ReadValue<float>();
    }

    private void OnLeftRightCancelled(InputAction.CallbackContext value)
    {
        currentMovementX = 0;
    }

    private void OnEnable()
    {
        input.Enable();
        input.Player.LeftRight.performed += OnLeftRightPerformed;
        input.Player.LeftRight.canceled += OnLeftRightCancelled;
    }

    private void OnDisable()
    {
        input.Disable();
        input.Player.LeftRight.performed -= OnLeftRightPerformed;
        input.Player.LeftRight.canceled -= OnLeftRightCancelled;
    }
}
