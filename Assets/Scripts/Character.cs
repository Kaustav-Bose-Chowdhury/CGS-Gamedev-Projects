using Unity.VisualScripting;
using UnityEngine;

public class Character : MonoBehaviour
{
    public float moveForce;
    public float sprintForce;
    public float maxHealth;
    public float attackDamage;

    public Object obj;

    private Rigidbody2D rb;
    private Animator anim;
    private float currentHealth;

    public Character()
    {
        currentHealth=maxHealth;
        rb=obj.GetComponent<Rigidbody2D>();
        anim=obj.GetComponent<Animator>();
    }

    public void Move(Vector2 direction)
    {
        rb.AddForce(moveForce*direction);
        anim.SetFloat("X",direction.x);
        anim.SetFloat("Y",direction.y);
        anim.SetBool("IsMoving",true);
    }

    public void takeDamage(float damage)
    {
        if (currentHealth > 0)
        {
            currentHealth-=damage;
            anim.SetTrigger("IsHurt");
        }
        if (currentHealth <= 0)
        {
            anim.SetTrigger("IsDead");
        }
    }

/*
    public void OnDrawGizmosSelected()
    {
        
    }
*/

    public void deSpawn()
    {
        Object.Destroy(obj);
    }

    public void Attack()
    {
        anim.SetTrigger("IsAttacking");
    }
}