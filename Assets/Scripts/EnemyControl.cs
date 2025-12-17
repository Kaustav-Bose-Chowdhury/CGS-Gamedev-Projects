using Unity.VisualScripting;
using UnityEngine;

public class EnemyControl : MonoBehaviour
{
    public float max_distance=10f;
    public float min_distance=1f;
    public float move_force=5f;
    public Transform target;
    public float max_health=20f;
    public float attack_damage=5f;
    public float attack_cooldown=1f;

    private float nextAttackTime=0f;

    
    private float current_health;

    private Animator anim;
    private Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        target=GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();
        anim=GetComponent<Animator>();
        rb=GetComponent<Rigidbody2D>();
        current_health=max_health;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (Vector2.Distance(target.position, transform.position) >= max_distance)
        {
            anim.SetBool("IsMoving",false);
            anim.SetBool("IsAttacking",false);
            Stroll();
        }
        else if(Vector2.Distance(target.position, transform.position) >= min_distance)
        {
            Vector2 direction=(target.position-transform.position).normalized;
            rb.AddForce(direction*move_force);
            anim.SetBool("IsMoving",true);
            anim.SetBool("IsAttacking",false);
            anim.SetFloat("X",direction.x);
            anim.SetFloat("Y",direction.y);
        }
        else
        {
            anim.SetBool("IsMoving",false);
            anim.SetBool("IsAttacking",true);
            attack();
        }
    }

    void Stroll()
    {

    }

    public void take_damage(float damage)
    {
        current_health-=damage;
        Color cl=GetComponent<SpriteRenderer>().color;
        GetComponent<SpriteRenderer>().color=new Color(cl.r,cl.g-5,cl.b-5);
        if (current_health <= 0)
        {
            anim.SetBool("IsDead",true);
            GetComponent<Collider2D>().enabled=false;
            enabled=false;
        }
    }

    public void attack()
    {   if(Time.fixedTime>=nextAttackTime){
            target.GetComponent<PlayerControl>().takeDamage(attack_damage);
            nextAttackTime=Time.fixedTime+attack_cooldown;
        }
    }
}
