using System.Runtime.CompilerServices;
using UnityEngine;
using UnityPipeline.System.Reflection.Metadata;
public class Entity_AnimationEvents : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private Entity entity;
    private void Awake()
    {
        entity = GetComponentInParent<Entity>();
    }

    public void DamageTargets() => entity.DamageTargets();
    private void DisableMovementAndJump()
    {
        //Debug.Log("Attack Started");
        //will call a method ffrom 'Player' script that method should movement of the player game object 
        entity.EnableMovementAndJump(false); 
    }
    private void EnableMovementAndJump() => entity.EnableMovementAndJump(true); 

    public void FinishAttack()
    {   
        if (entity is Enemy enemy)
            enemy.FinishAttack();
    }
    
}
