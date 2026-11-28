using System.Numerics;
using UnityEngine;

public class Player : MonoBehaviour //: MonoBehaviour	Inherits Unity's MonoBehaviour class
{
    private Animator anim;
    private float xInput;
    [Header("Movement details")]
    [SerializeField]private float moveSpeed = 8f; //able 2 modify variable moveSpeed
    [SerializeField]private float jumpforce = 8;
    private Rigidbody2D rb;
    [Header("Collision details")]
    [SerializeField]private float groundCheckDistance=1.5f;
    [SerializeField]private bool facingRight = true;
    [SerializeField]private bool isGround;
    [SerializeField]private LayerMask whatIsGround;
    private Collider2D playerCollider;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        Debug.Log("RigidBody2D do exist in player script");
        playerCollider = GetComponent<Collider2D>();
        anim = GetComponentInChildren<Animator>();
    }
    private void Update()
    {
        HandleCollision();
        HandleInput();
        HandleMovement();
        HandleAnimations();
        HandleFlip();
        
    }
    private void Jump()
    { 
        Debug.Log("Jump function was called!");
        Debug.Log("Grounded status: " + isGround);
        if(isGround){
            Debug.Log("Key Space is hold");
            rb.linearVelocity = new UnityEngine.Vector2(rb.linearVelocity.x,jumpforce);
        } else
        {
            Debug.Log("Cannot jump because player is not grounded!");
        }
    }

    private void HandleMovement()
    {
        rb.linearVelocity = new UnityEngine.Vector2(xInput*moveSpeed,rb.linearVelocity.y);//moving in x-axis 
        //while preserving the vertical velocity
    }

    private void HandleInput()
    {
        Debug.Log("HandleInput is running");
        xInput = Input.GetAxisRaw("Horizontal");
        Debug.Log(xInput);
         if (Input.GetKeyDown(KeyCode.Space))
            Jump();
        else if(Input.GetKeyDown(KeyCode.UpArrow))
            Jump();
        else if (Input.GetKeyDown(KeyCode.W))
        {
            Debug.Log("W DETECTED!");
            Jump();
        }
        else
            Debug.Log("Jump function not called");
    }

    private void HandleAnimations()
    {
        //bool isMoving = Mathf.Abs(rb.linearVelocity.x) > 0.01f; //chks if x velocity is zero
        anim.SetFloat("xVelocity", rb.linearVelocity.x);
        anim.SetBool("isGrounded", isGround);// the condition name given in unity is also isMoving
        anim.SetFloat("yVelocity", rb.linearVelocity.y);
    }

    private void HandleFlip()
    {
        if(rb.linearVelocity.x > 0 && facingRight==false)
            Flip();
        else if(rb.linearVelocity.x < 0 && facingRight == true)
            Flip();
    }
    private void HandleCollision()
    {
        //playerCollider.bounds.center.x → horizontal centre of the collider.
        //playerCollider.bounds.min.y → bottom edge of the collider (the feet).
        UnityEngine.Vector2 rayOrigin = new UnityEngine.Vector2(playerCollider.bounds.center.x,playerCollider.bounds.min.y);
        isGround = Physics2D.Raycast(rayOrigin, UnityEngine.Vector2.down, groundCheckDistance, whatIsGround);
    }
    private void Flip()
    {
        facingRight = !facingRight;
        UnityEngine.Vector3 scale = transform.localScale; //transform.localScale retrieves the scale of the current GameObject relative to its parent.
        scale.x *= -1;
        transform.localScale = scale;
    }
    private void OnDrawGizmos()
    {
        Collider2D col = GetComponent<Collider2D>();
        if (col == null) return;
        Gizmos.color = Color.green;
        UnityEngine.Vector2 origin = new UnityEngine.Vector2(col.bounds.center.x,col.bounds.min.y); //bounds gives you the world-space bounding box of your collider.
        Gizmos.DrawLine(origin, origin + UnityEngine.Vector2.down*groundCheckDistance);
    }

}
