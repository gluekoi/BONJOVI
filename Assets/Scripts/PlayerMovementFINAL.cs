using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;

public class PlayerMovementFINAL : MonoBehaviour
{
    private CharacterController characterController;

    public float moveSpeed = 20f, rotationSpeed = 5f;

    private float rotationY;

    private float rotationX;

    public float lookSpeed = 0.5f;

    public Transform cameraTransform;

    private float lookUp = 0f;



    private InputAction moveAction;
    private InputAction lookAction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        characterController = GetComponent<CharacterController>();
        moveAction = InputSystem.actions.FindAction("Move");
        lookAction = InputSystem.actions.FindAction("Look");
    }

    // Update is called once per frame
    /*public void Move(Vector3 movementVector)
    {
        Vector3 moveY = transform.forward * movementVector.y;
        //Vector3 moveX = transform.right * movementVector.x; // move on x axis
        Vector3 move = moveY; //+ moveX; 
        move = move * moveSpeed * Time.deltaTime;
        move.y = 0.0f;

        

      
        
       
        characterController.Move(move); // calls the move function inside character controller
    }
    
    public void Rotate(Vector3 lookVector) 
    {
        rotationY += Input.GetAxis("Horizontal") * lookVector.x * rotationSpeed * Time.deltaTime;  //rotate character on y axis
        rotationX += -lookVector.y * RotationSpeed * Time.deltaTime;  //rotate character on x axis
        rotationX = Mathf.Clamp(rotationX, -50f, 50f); // limit range of rotation on x axis
        transform.localEulerAngles = new Vector3(0, rotationY, 0); // 

    }*/

    private void Update()
    {
        Vector2 moveInput = moveAction.ReadValue<Vector2>();
        Vector2 lookInput = lookAction.ReadValue<Vector2>();

        // 1. Rotate player on Y-axis (combining horizontal input + mouse X)
        float keyboardTurn = moveInput.x * rotationSpeed * Time.deltaTime;
        float mouseTurn = lookInput.x * lookSpeed;
        transform.Rotate(0f, keyboardTurn + mouseTurn, 0f);

        // 2. Pitch camera up/down on X-axis and clamp to avoid flipping
        lookUp -= lookInput.y * lookSpeed;
        lookUp = Mathf.Clamp(lookUp, -50f, 50f);
        cameraTransform.localRotation = Quaternion.Euler(lookUp, 0f, 0f);

        // 3. Move forward/backward relative to player's facing direction
        Vector3 moveDirection = transform.forward * moveInput.y;
        characterController.Move(moveDirection * moveSpeed * Time.deltaTime);


    }
    /*public void Rotate(Vector2 lookVector)
    {
        rotationY +=  lookVector.x * lookSpeed * Time.deltaTime;  //rotate character on y axis
        rotationX += -lookVector.y * lookSpeed * Time.deltaTime;  //rotate character on x axis
        //rotationX = Mathf.Clamp(rotationX, -50f, 50f); // limit range of rotation on x axis
        transform.localEulerAngles = new Vector3(rotationX, , 0); // 

    }*/


}
