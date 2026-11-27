using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class playerControllerScript : MonoBehaviour
{
    public Rigidbody2D rb;

    public Animator anim;

    [Header("Movement")]
    [SerializeField] private float moveSpeed;
    [SerializeField] private float jumpForce;

    [Header("Collision")]

    [SerializeField] private Transform groundCheck;

    [SerializeField] private float groundCheckRadius;

    [SerializeField] private LayerMask groundCheckLayerMask;

    private bool isGrounded;


    private bool isFacingRight = true;

    private float xInput;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        xInput = Input.GetAxisRaw("Horixzontal");

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Jump();
        }
        FlipController();
        CollisionCheck();
        AnimatorController();
    }
    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(xInput * moveSpeed, rb.linearVelocityY);
    }

    private void Jump()
    {
        if (isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocityX, jumpForce);
        }
    }

    private void Flip()
    {
        isFacingRight = !isFacingRight;
        transform.Rotate(0, 180, 0);
    }

    private void FlipController()
    {
        if (rb.linearVelocityX > 0 && !isFacingRight)
        {
            Flip();
        }
        else if (rb.linearVelocityX < 0 && isFacingRight)
        {
            Flip();
        }
    }
    private void AnimatorController()
    {
        bool isMoving = rb.linearVelocityX != 0;

        anim.SetBool("isMoving", isMoving);
    }

    private void CollisionCheck()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundCheckLayerMask);
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}