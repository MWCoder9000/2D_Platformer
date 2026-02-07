using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Buffers;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public Rigidbody2D rb;
    public float moveSpeed = 10f;
    public float jumpForce = 10f;
    PlayerInput playerInput;
    InputAction moveAction;
    InputAction jumpAction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb=GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        Movement();
    }
    void OnEnable()
    {
        playerInput = GetComponent<PlayerInput>() ;
        var map = playerInput.currentActionMap;

        moveAction = map.FindAction("Move", true);
        jumpAction = map.FindAction("Jump", true);
    }
    void Movement()
    {
        rb.linearVelocityX = moveAction.ReadValue<Vector2>().x * moveSpeed;
        if(rb.linearVelocityX<0)
        {
            this.GetComponent<SpriteRenderer>().flipX = true;
        }
        if(rb.linearVelocityX > 0)
        {
            this.GetComponent<SpriteRenderer>().flipX = false;
        }
        if (jumpAction.IsPressed() && rb.linearVelocityY == 0)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }
}
