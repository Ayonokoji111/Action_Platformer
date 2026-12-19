using System.Numerics;
using Unity.VisualScripting;
using System.Collections.Generic;
using UnityEngine;
using System.Collections;

public class Entity : MonoBehaviour //: MonoBehaviour	Inherits Unity's MonoBehaviour class
{
    protected Animator anim;
    private float xInput;
    [Header("Movement details")]
    [SerializeField]protected float moveSpeed = 8f; //able 2 modify variable moveSpeed
    [SerializeField]private float jumpforce = 8;
    protected Rigidbody2D rb;
    [Header("Collision details")]
    [SerializeField]private float groundCheckDistance=1.5f;
    [SerializeField]private bool facingRight = true;
    [SerializeField]private bool isGround;
    [SerializeField]private LayerMask whatIsGround;
    private Collider2D playerCollider;
    //public Collider2D[] enemyColliders;
    protected bool canMove = true;
    private bool canJump = true;
    [SerializeField]protected float attackRadius;
    [SerializeField]protected Transform attackPoint;
    [SerializeField]protected LayerMask whatIsTarget;

    protected int facingdirection = 1;
    [SerializeField]private int maxHealth =1;
    [SerializeField]private int currentHealth;
    [SerializeField]private Material damageMaterial;
    [SerializeField]private float damageFeedbackDuration = 0.2f;
    private Coroutine damageFeedbackCoroutine;

    protected Collider2D coll;
    protected SpriteRenderer sr;


    private void Awake()
    {
        anim = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody2D>();
        Debug.Log("RigidBody2D do exist in player script");
        playerCollider = GetComponent<Collider2D>();
        coll = GetComponent<Collider2D>();
        sr = GetComponentInChildren<SpriteRenderer>();
        currentHealth = maxHealth;
       
    }
    protected virtual void Update()
    {
        HandleCollision();
        HandleInput();
        HandleMovement();
        HandleAnimations();
        HandleFlip();
        
    }
    public void DamageTargets()
    {
       Collider2D[] enemyColliders = Physics2D.OverlapCircleAll(attackPoint.position,attackRadius, whatIsTarget);

       foreach (Collider2D enemy in enemyColliders)
       {
            Entity entityTarget = enemy.GetComponent<Entity>();
            entityTarget.TakeDamage();
            
       }
    }

    private void TakeDamage()
    {
        currentHealth = currentHealth - 1;
        PlayDamageFeedback();
        if(currentHealth <= 0)
        {
            Die();
        }
    }

    private void PlayDamageFeedback()
    {
        if (damageFeedbackCoroutine!=null)
            StopCoroutine(damageFeedbackCoroutine);
        StartCoroutine(damageFeedbackCo());
    }

    private IEnumerator damageFeedbackCo()
    {
        Material originalMat = sr.material;
        sr.material = damageMaterial;
        yield return new WaitForSeconds(damageFeedbackDuration);
        sr.material = originalMat;
    }

    protected virtual void Die()
    {
        anim.enabled = false;
        coll.enabled = false;
        rb.gravityScale = 12;
        rb.linearVelocity = new UnityEngine.Vector2(rb.linearVelocity.x, 15);
    }

    public void EnableMovementAndJump(bool enable)
    {
        canMove = enable;
        canJump = enable;
    }
    private void Jump()
    { 
        Debug.Log("Jump function was called!");
        Debug.Log("Grounded status: " + isGround);
        if(isGround && canJump){
            //Debug.Log("Key Space is hold");
            rb.linearVelocity = new UnityEngine.Vector2(rb.linearVelocity.x,jumpforce);
        } else
        {
            Debug.Log("Cannot jump because player is not grounded!");
        }
    }

    protected virtual void HandleMovement()
    {
        if(canMove)
            rb.linearVelocity = new UnityEngine.Vector2(xInput*moveSpeed,rb.linearVelocity.y);//moving in x-axis 
        //while preserving the vertical velocity
        else
        {
            rb.linearVelocity = new UnityEngine.Vector2(0,rb.linearVelocity.y);
        }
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
        else if(Input.GetKeyDown(KeyCode.Q))
            HandleAttack();
        else
            Debug.Log("Jump function not called");
    }

    protected virtual void HandleAttack()
    {
        if (isGround && Input.GetKeyDown(KeyCode.Q))
            anim.SetTrigger("attack");
    }
    protected void HandleAnimations()
    {
        //bool isMoving = Mathf.Abs(rb.linearVelocity.x) > 0.01f; //chks if x velocity is zero
        anim.SetFloat("xVelocity", rb.linearVelocity.x);
        anim.SetBool("isGrounded", isGround);// the condition name given in unity is also isMoving
        anim.SetFloat("yVelocity", rb.linearVelocity.y);
    }

    protected void HandleFlip()
    {
        if(rb.linearVelocity.x > 0 && facingRight==false)
            Flip();
        else if(rb.linearVelocity.x < 0 && facingRight == true)
            Flip();
    }
    protected virtual void HandleCollision()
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
        facingdirection = facingdirection * -1;
    }
    private void OnDrawGizmos()
    {
        if (attackPoint == null)
            return;
        Collider2D col = GetComponent<Collider2D>();
        if (col == null) return;
        Gizmos.color = Color.green;
        UnityEngine.Vector2 origin = new UnityEngine.Vector2(col.bounds.center.x,col.bounds.min.y); //bounds gives you the world-space bounding box of your collider.
        Gizmos.DrawLine(origin, origin + UnityEngine.Vector2.down*groundCheckDistance);
        Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
    }

}
