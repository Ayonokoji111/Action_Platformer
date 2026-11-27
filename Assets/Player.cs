using UnityEngine;

public class Player : MonoBehaviour //: MonoBehaviour	Inherits Unity's MonoBehaviour class
{
    private Animator anim;
    private float xInput;
    [SerializeField]private float moveSpeed = 5f; //able 2 modify variable moveSpeed
    [SerializeField]private float jumpforce = 8;
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        Debug.Log("RigidBody2D do exist in player script");
        anim = GetComponentInChildren<Animator>();
    }
    private void Update()
    {
        HandleInput();
        HandleMovement();
        HandleAnimations();
        
    }
    private void Jump(){ 
        Debug.Log("Key Space is hold");
        rb.linearVelocity = new Vector2(rb.linearVelocity.x,jumpforce);
    }

    private void HandleMovement()
    {
        rb.linearVelocity = new Vector2(xInput*moveSpeed,rb.linearVelocity.y);//moving in x-axis 
        //while preserving the vertical velocity
    }

    private void HandleInput()
    {
        xInput = Input.GetAxisRaw("Horizontal");
        Debug.Log(xInput);
         if (Input.GetKeyDown(KeyCode.Space))
            Jump();
        else if(Input.GetKeyDown(KeyCode.UpArrow))
            Jump();
        else
            Debug.Log("Jump function not called");
    }

    private void HandleAnimations()
    {
        bool isMoving = rb.linearVelocity.x != 0; //chks if x velocity is zero
        anim.SetBool("isMoving", isMoving);// the condition name given in unity is also isMoving
    }

    private void Flip()
    {
        
    }
}
