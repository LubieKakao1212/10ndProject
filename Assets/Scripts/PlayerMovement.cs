using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Elympics;
using System;

public class PlayerMovement : MonoBehaviour
{
    public event Action OnJump;

    //[SerializeField] private Collider2D GroundChecker = null;
    [Header("Parameters:")]
    [SerializeField] private float walkingSpeed = 5.0f;
	[SerializeField] private float acceleration = 50.0f;
    [SerializeField] private float jumpForce = 50.0f;
    [SerializeField] private byte maxJumps = 2;
    private byte remainingJumps; //WIP
    [SerializeField] private Rigidbody2D rb;


    private void Awake ()
    {
        remainingJumps = maxJumps;
        Debug.Log("Bro do you even Awake!?");
        //rb = GetComponent<Rigidbody2D>();
    }

    public void ProcessMovement(float sideMovementValue, bool jump) //ta funkcja bedzie w przyszlosci dodawac komponent wertykalny przy skakaniu
    {
        if(!gameObject.activeInHierarchy)
        {
            return;
        }
        //heldItemPivot.right = mousePos - heldItemPivot.position;
        //Debug.Log("input3 " + sideMovementValue);
        if(jump)
        {
            if(remainingJumps > 0)//z nieznanego mi powodu warunek (remainingJumps) wywala blad
            {
                remainingJumps--;
            }
            else
            {
                jump = false;
            }
        }
        ApplyMovement(sideMovementValue, jump);
    }

    public void ApplyMovement(float movementDirection, bool jump)//NOTE: jesli jump sie buguje to prawdopodobnie ma to cos wspulnego z tym jak input jest procesowany w InputProvider.cs
    {
        rb.AddForce(Vector2.right * CalculateForce(movementDirection), ForceMode2D.Impulse); //lewo prawo (zapytac sie czy nie lepiej jest uzyc Impulse)

        
        if(jump)//skok
        {
            var vel = rb.velocity;
            vel.y = 0;
            rb.velocity = vel;
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            OnJump?.Invoke();
        }

    }

    private float CalculateForce(float movementDirection)
    {
        var targetVelocity = movementDirection * walkingSpeed;
        //Debug.Log(gameObject.name);
        var speedDelta = (targetVelocity - rb.velocity.x);
        var s = Mathf.Sign(speedDelta);
        //Prevents deceleration when both directions are the same and |target| velocity is less than |currentVelocity| 
        if(s != Mathf.Sign(targetVelocity)) {
        return 0;
        }
        speedDelta = s * Mathf.Min(Mathf.Abs(speedDelta), acceleration);
        return speedDelta;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        List<ContactPoint2D> contacts = new List<ContactPoint2D>();
        int check = collision.GetContacts(contacts);
        foreach(ContactPoint2D contact in contacts)
        {
            if(contact.point.y <= transform.position.y) // warunek do poprawy, lepiej zeby bylo z jakims offsetem (contact.point.y <= transform.position.y - offset)
            {
                remainingJumps = maxJumps;
                break;
            }
        }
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
