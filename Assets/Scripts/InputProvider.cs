using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InputProvider : MonoBehaviour
{
    //private Vector2 movement = Vector2.zero;
    //public Vector2 Movement => movement;
    [SerializeField] private Camera cameraReference = null;
    PlayerControls input = null;
    private float currentMovementX;
    public float Movement => currentMovementX;
    public bool Jump { get; set; }
    public bool Fire1 { get; set; }
    public bool Fire2 { get; set; }
    public Vector3 mouseGlobalPosition;

    private void Awake ()
    {
        cameraReference = cameraReference == null ? Camera.main : cameraReference;
        input = new PlayerControls();
        input.Enable();
        input.Player.LeftRight.performed += (ctx) => currentMovementX = ctx.ReadValue<float>();
        input.Player.LeftRight.canceled += (ctx) => currentMovementX = 0;

        input.Player.Jump.started += (ctx) => Jump = true; //NOTE: jesli kiepsko dziala zamienic started na cos innego

        input.Player.MousePosition.performed += (ctx) => 
        {
            var temp = ctx.ReadValue<Vector2>();
            mouseGlobalPosition.x = temp.x;
            mouseGlobalPosition.y = temp.y;
            mouseGlobalPosition.z = 0;
            mouseGlobalPosition = cameraReference.ScreenToWorldPoint(mouseGlobalPosition);
        };
        input.Player.MousePosition.canceled += (ctx) => mouseGlobalPosition = Vector3.zero;

        input.Player.PrimaryFire.performed += (ctx) => Fire1 = true;  //NOTE: do broni semi-auto mozna pogrzebac w inpucie, na razie wszystko jest full-auto
        input.Player.PrimaryFire.canceled += (ctx) => Fire1 = false;
        input.Player.SecondaryFire.performed += (ctx) => Fire2 = true;
        input.Player.SecondaryFire.canceled += (ctx) => Fire2 = false;
    }

    private void Update()
    {
		//mouseGlobalPosition = Input.mousePosition;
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
