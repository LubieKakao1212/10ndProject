using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Elympics;

public class PlayerMovement : MonoBehaviour
{
    [Header("Parameters:")]
    [SerializeField] private float walkingSpeed = 5.0f;
	[SerializeField] private float acceleration = 50.0f;
    private Rigidbody2D rb;


    private void Awake ()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void ProcessMovement(float sideMovementValue) //ta funkcja bedzie w przyszlosci dodawac komponent wertykalny przy skakaniu
    {
        //Debug.Log("input3 " + sideMovementValue);
        ApplyMovement(sideMovementValue);
    }

    public void ApplyMovement(float movementDirection)
    {
        Vector2 appliedForce = new Vector2(movementDirection * acceleration, 0);
        Debug.Log("input4 " + movementDirection);
        rb.AddForce(appliedForce, ForceMode2D.Force);
    }
/*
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
    }*/
}
