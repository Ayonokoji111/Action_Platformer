using UnityEngine;

public class Enemy : Entity
{
    private int groundMask;

    private void Start()
    {
        groundMask = LayerMask.GetMask("Ground");
    }

    private bool playerDetected;
    private bool isAttacking;
    protected override void Update()
    {
       //HandleMovement(facingdirection);
       HandleCollision();
       HandleAnimations();
       HandleAttack();

    }
    private void FixedUpdate()
    {
        if (!coll.enabled) return;

        int direction = 0;
        if (!playerDetected && canMove)
        {
            if (HasFloorAhead(facingdirection)) direction = facingdirection;
            else if (HasFloorAhead(-facingdirection)) direction = -facingdirection;
        }

        rb.linearVelocity = new Vector2(direction * moveSpeed, rb.linearVelocity.y);
        Vector2 centerBeforeTurn = transform.TransformPoint(coll.offset);
        HandleFlip();
        // The capsule is off-center. Keep its feet in place when mirroring the sprite.
        Vector2 centerAfterTurn = transform.TransformPoint(coll.offset);
        if (centerBeforeTurn != centerAfterTurn)
            rb.position += centerBeforeTurn - centerAfterTurn;
    }

    private bool HasFloorAhead(int direction)
    {
        Bounds bounds = coll.bounds;
        float step = moveSpeed * Time.fixedDeltaTime + 0.05f;
        var foot = new Vector2(bounds.center.x + direction * (bounds.extents.x + step), bounds.min.y + 0.15f);
        return Physics2D.Raycast(foot, Vector2.down, 0.35f, groundMask);
    }

    protected override void HandleAttack()
    {
       if (playerDetected && !isAttacking)
        {
            isAttacking = true;
            Debug.Log("PLAYER DETECTED — ATTACK TRIGGERED!");
            anim.SetTrigger("attack");
        }
    }

    public void FinishAttack()
    {
        isAttacking = false;
    }
    protected override void HandleCollision()
    {
        base.HandleCollision();
        playerDetected = Physics2D.OverlapCircle(attackPoint.position, attackRadius, whatIsTarget)!=null;
    }

}