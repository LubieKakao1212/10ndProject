using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InputProvider : MonoBehaviour
{
    //private Vector2 movement = Vector2.zero;
    //public Vector2 Movement => movement;
    PlayerControls input = null;
    private float currentMovementX;
    public float Movement => currentMovementX;
    public bool Jump { get; set; }

    private void Awake ()
    {
        input = new PlayerControls();
        input.Enable();
        input.Player.LeftRight.performed += (ctx) => currentMovementX = ctx.ReadValue<float>();
        input.Player.LeftRight.canceled += (ctx) => currentMovementX = 0;

        input.Player.Jump.started += (ctx) => Jump = true; //NOTE: jesli kiepsko dziala zamienic started na cos innego
    }

    private void Update()
    {
		//Debug.Log(Movement);
    }

    /*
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
    */
}
