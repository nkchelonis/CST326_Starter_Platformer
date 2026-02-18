using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterDriver : MonoBehaviour
{
    public float walkSpeed = 5f;
    public float runSpeed = 10f;
    public float groundAcceleration = 15f;

    public float apexHeight = 4.5f;
    public float apexTime = 0.5f;

    private Vector2 _velocity;
    private CharacterController _controller;
    private Quaternion _facingRight;
    private Quaternion _facingLeft;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _controller = GetComponent<CharacterController>();
        _facingRight = Quaternion.identity;
        _facingLeft = Quaternion.Euler(0f, 180f, 0f);
    }

    // Update is called once per frame
    void Update()
    {
        float direction = 0f;
        if (Keyboard.current.dKey.isPressed) 
            direction += 1f;
        if (Keyboard.current.aKey.isPressed) 
            direction += -1f;
        bool jumpPressedThisFrame = Keyboard.current.spaceKey.wasPressedThisFrame;
        bool jumpHeld = Keyboard.current.spaceKey.isPressed;

        float gravityModifier = 1f;

        if (_controller.isGrounded)
        {
            if (direction != 0f)
            {
                //allows for more snappy direction changes
                if (Mathf.Sign(direction) != Mathf.Sign(_velocity.x))
                    _velocity.x = 0f;
            
                //move!
                _velocity.x += direction * groundAcceleration * Time.deltaTime;
                _velocity.x = Mathf.Clamp(_velocity.x, -walkSpeed, walkSpeed);
                
                //basically a condensed if/else
                transform.rotation = (direction > 0f) ? _facingRight : _facingLeft;
            }
            else
            {
                _velocity.x = Mathf.MoveTowards(_velocity.x, 0f, groundAcceleration * Time.deltaTime);
            }

            //instantaneous velocity added to jump
            if (jumpPressedThisFrame)
                _velocity.y = 2f * apexHeight / apexTime;
        }
        else  //not grounded aka in the air
        {
            if(!jumpHeld)
                gravityModifier = 2f;
            
        }

        float gravity = 2f * apexHeight / (apexTime * apexTime);
        _velocity.y -= gravity * gravityModifier * Time.deltaTime;
        
        float deltaX = _velocity.x * Time.deltaTime;
        float deltaY = _velocity.y * Time.deltaTime;
        
        Vector3 deltaPosition = new(deltaX, deltaY, 0f);
        CollisionFlags collisions = _controller.Move(deltaPosition);
        if((collisions & CollisionFlags.CollidedAbove) != 0)
            _velocity.y = -1f;
        if((collisions & CollisionFlags.CollidedSides) != 0)
            _velocity.x = 0f;
        
        
    }
}
