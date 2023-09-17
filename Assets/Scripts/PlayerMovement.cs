using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Elympics;
using System;

public class PlayerMovement : MonoBehaviour, IObservable
{
    public event Action OnJump;

    //[SerializeField] private Collider2D GroundChecker = null;
    [Header("Parameters:")]
    [SerializeField] private float walkingSpeed = 5.0f;
	[SerializeField] private float acceleration = 50.0f;
    [SerializeField] private float jumpForce = 50.0f;
    [SerializeField] private byte maxJumps = 2;
    [SerializeField] private LayerMask terrainMask = 0;
    private byte remainingJumps; //WIP
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Transform raycastOrigin = null;
    [SerializeField] private float raycastLength = 0.3f;

    public ElympicsBool IsGrounded { get; } = new ElympicsBool();

    private void Awake ()
    {
        remainingJumps = maxJumps;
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
        if(jump)//skok
        {
            rb.velocity *= Vector2.right;
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            OnJump?.Invoke();
        }

        if(movementDirection == 0)
            return;


        bool quickfix = false;
        Vector2 sumaricVector = Vector2.zero;
        var grounded = false;
        //raycasting
        var raycount = 5;
        for (int i = 0; i < raycount; i++)
        {
            float theta = (float)i / raycount;

            var hit = Physics2D.Raycast(raycastOrigin.position, new Vector2(Mathf.Cos(theta), -Mathf.Sin(theta)), raycastLength, terrainMask);

            if(hit.collider)
            {
                grounded = true;
                sumaricVector += hit.normal;
            }

            /*hits[i] =  // it just works, trsut me i'm (almost) an engineer. (PS, dodac maske)
            
            sumaricVector += hits[i].normal;
            var hit = ;*/
        }
        /*hits[3] = Physics2D.Raycast(raycastOrigin.position, new Vector2(-1, 0), raycastLength, terrainMask);
        sumaricVector += hits[3].normal;
        hits[4] = Physics2D.Raycast(raycastOrigin.position, new Vector2(1, 0), raycastLength, terrainMask);
        sumaricVector += hits[4].normal;*/

        IsGrounded.Value = grounded;

        sumaricVector = sumaricVector.normalized;
        if(sumaricVector == Vector2.zero)
        {
            sumaricVector = Vector2.right;
        }
        else
        {
            sumaricVector = new Vector2(sumaricVector.y, -sumaricVector.x);
        }
        //Debug.Log("sumaric vector = " + sumaricVector);
        if(Vector2.Angle(sumaricVector, Vector2.up) < 30)
        {
            quickfix = true;
            sumaricVector = Vector2.zero;
        }

        rb.AddForce(sumaricVector * CalculateForce(movementDirection), ForceMode2D.Impulse); //lewo prawo (zapytac sie czy nie lepiej jest uzyc Impulse)
        if(quickfix)
        {
            rb.velocity = new Vector2(0, rb.velocity.y);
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

    void OnCollisionStay2D(Collision2D collision)
    {
        remainingJumps = maxJumps;
        /*if (collision.collider.tag == Tags.Terrain)
        {
            remainingJumps = maxJumps;
        }*/

        /*int check = collision.GetContacts(contacts);
        //List<ContactPoint2D> contacts = new List<ContactPoint2D>();
        foreach(ContactPoint2D contact in contacts)
        {
            if(contact.point.y <= transform.position.y) // warunek do poprawy, lepiej zeby bylo z jakims offsetem (contact.point.y <= transform.position.y - offset)
            {
                remainingJumps = maxJumps;
                break;
            }
        }*/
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
