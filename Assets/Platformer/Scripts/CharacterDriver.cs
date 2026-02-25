using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterDriver : MonoBehaviour
{
    public float walkSpeed = 4f;
    public float runSpeed = 8f;
    public float groundAcceleration = 15f;
    public float maxFallSpeed = 8f;

    public float apexHeight = 4.5f;
    public float apexTime = 0.5f;
    
    public TextMeshProUGUI coinsText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI gameOverText;

    private Vector2 _velocity;
    private CharacterController _controller;
    private Quaternion _facingRight;
    private Quaternion _facingLeft;
    private Animator _animator;
    private int _coins = 0;
    private int _score = 0;
    private float _powerUpTime = 0;
    private bool _powerUpActive = false;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        _controller = GetComponent<CharacterController>();
        _animator = GetComponent<Animator>();
        _facingRight = Quaternion.Euler(0f, 90f, 0f);
        _facingLeft = Quaternion.Euler(0f, 270f, 0f);
    }

    // Update is called once per frame
    void Update()
    {
        //manages power up
        if ((int)_powerUpTime > 0 && _powerUpActive)
        {
            _powerUpTime -= Time.deltaTime;
        }
        else if (_powerUpActive && (int)_powerUpTime <= 0)
        {
            _powerUpTime = 0;
            DeactivePowerUp();
        }
        
        //sets direction of movement
        float direction = 0f;
        if (Keyboard.current.dKey.isPressed) 
            direction += 1f;
        if (Keyboard.current.aKey.isPressed) 
            direction += -1f;
        //keeps track of jumps and held jumps
        bool jumpPressedThisFrame = Keyboard.current.spaceKey.wasPressedThisFrame;
        bool jumpHeld = Keyboard.current.spaceKey.isPressed;
        bool sprintHeld = Keyboard.current.leftShiftKey.isPressed;

        float gravityModifier = 1f;

        if (_controller.isGrounded)
        {
            if (direction != 0f)
            {
                //allows for more snappy direction changes
                if (Mathf.Sign(direction) != Mathf.Sign(_velocity.x))
                    _velocity.x = 0f;

                if (sprintHeld)
                {
                    //move!
                    _velocity.x += direction * groundAcceleration * Time.deltaTime;
                    _velocity.x = Mathf.Clamp(_velocity.x, -runSpeed, runSpeed);
                }
                else
                {
                    //move!
                    _velocity.x += direction * groundAcceleration * Time.deltaTime;
                    _velocity.x = Mathf.Clamp(_velocity.x, -walkSpeed, walkSpeed);
                }
                
                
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
            
            //allows for more snappy direction changes
            if (Mathf.Sign(direction) != Mathf.Sign(_velocity.x))
                _velocity.x = 0f;
            
            if (sprintHeld)
            {
                //move!
                _velocity.x += direction * groundAcceleration * Time.deltaTime;
                _velocity.x = Mathf.Clamp(_velocity.x, -runSpeed, runSpeed);
            }
            else
            {
                //move!
                _velocity.x += direction * groundAcceleration * Time.deltaTime;
                _velocity.x = Mathf.Clamp(_velocity.x, -walkSpeed, walkSpeed);
            }
                
            //basically a condensed if/else
            transform.rotation = (direction > 0f) ? _facingRight : _facingLeft;

        }

        float gravity = 2f * apexHeight / (apexTime * apexTime);
        _velocity.y -= gravity * gravityModifier * Time.deltaTime;
        _velocity.y = Mathf.Clamp(_velocity.y, -maxFallSpeed, maxFallSpeed);
        
        float deltaX = _velocity.x * Time.deltaTime;
        float deltaY = _velocity.y * Time.deltaTime;
        
        Vector3 deltaPosition = new(deltaX, deltaY, 0f);
        CollisionFlags collisions = _controller.Move(deltaPosition);
        if((collisions & CollisionFlags.Above) != 0)
            _velocity.y = -1f;
        if((collisions & CollisionFlags.Sides) != 0)
            _velocity.x = 0f;
        
        _animator.SetFloat("Speed",Mathf.Abs(_velocity.x));
        _animator.SetBool("Grounded", _controller.isGrounded);
    }

    void IncreaseCoins()
    {
        _coins++; 
        coinsText.text = "  x" + _coins.ToString("D3");
    }

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.gameObject.CompareTag("Question Block") && hit.normal == Vector3.down)
        {
            _score += 100;
            scoreText.text = _score.ToString("D6");
            IncreaseCoins();
            //set the tag so player can only get one coin per question block
            hit.gameObject.tag = "Untagged";
        }
        else if (hit.gameObject.CompareTag("Brick") && hit.normal == Vector3.down)
        {
            _score += 100;
            scoreText.text = _score.ToString("D6");
            Destroy(hit.gameObject);
        }
        else if (hit.gameObject.CompareTag("Obstacle"))
        {
            gameOverText.gameObject.SetActive(true);
            //destroys itself if gameOver
            Destroy(gameObject);
        }
        else if (hit.gameObject.CompareTag("Goal") && !gameOverText.gameObject.activeSelf)
        {
            gameOverText.SetText("LEVEL COMPLETE");
            gameOverText.gameObject.SetActive(true);
        }
        else if (hit.gameObject.CompareTag("Power Up") && !_powerUpActive)
        {
            //activates a speed power up!
            ActivatePowerUp();
            Destroy(hit.gameObject);
        }
    }

    void DeactivePowerUp()
    {
        _powerUpActive = false;
        walkSpeed = 4f;
        runSpeed = 8f;
    }

    void ActivatePowerUp()
    {
        _powerUpActive = true;
        _powerUpTime = 10;
        walkSpeed = 6f;
        runSpeed = 12f;
    }
}
