using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private CharacterController controller;
    private Animator animat;
    private float moveSpeed = 10f;
    private float jumpHeight = 2f;
    private float gravityMagnitude = 9.81f;
    private float yVelocity;

    // Start is called before the first frame update
    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        if(controller.isGrounded && Input.GetKeyDown(KeyCode.Space))
        {
            float power = Mathf.Sqrt(jumpHeight * 1.7f * gravityMagnitude);
            yVelocity = power;
        }

        if(yVelocity < 0f && controller.isGrounded == true)
        {
            yVelocity = -2f;
        }

        else
        {
            yVelocity -= gravityMagnitude * Time.deltaTime;
        }

        float moveX = Input.GetAxis("Horizontal") * moveSpeed;
        float moveZ = Input.GetAxis("Vertical") * moveSpeed;
        Vector3 move = new Vector3(moveX, 0f, moveZ);

        if(move.magnitude > 1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(move);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 10f * Time.deltaTime);        
        }
    
        move.y = yVelocity;
        controller.Move(move * Time.deltaTime);
    
    }
}
