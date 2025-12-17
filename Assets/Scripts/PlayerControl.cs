using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControl : MonoBehaviour
{
    public float moveForce=10f;
    public float sprintForce=30f;
    public float maxHealth=100f;

    public float attackDamage=10f;
    public float attackRadius=1.5f;
    public float attackCooldown=0.5f;
    private float nextAttackTime=0f;

    public float specialAttackDamage=15f;
    public float specialAttackRadius=3f;
    public float specialAttackCooldown=3f;
    private float nextSpecialAttackTime=0f;
    public LayerMask enemyLayer;

    private float currentHealth;

    private InputSystem_Actions controls;
    private Rigidbody2D rb;
    private Vector2 moveInput;
    private Animator animator;
    
    public void OnMove(InputValue value)
    {
        moveInput=value.Get<Vector2>();
    }

    public void OnAttack(InputValue val)
    {
        if(Time.fixedTime>=nextAttackTime){
            animator.SetTrigger("IsAttacking");
            Collider2D[] colliders=Physics2D.OverlapCircleAll(transform.position,attackRadius,enemyLayer);
            if (colliders.Length != 0)
            {
                int n=Random.Range(0,colliders.Length);
                colliders[n].GetComponent<EnemyControl>().take_damage(attackDamage);
            }
            nextAttackTime=Time.fixedTime+attackCooldown;
        }
    }

    public void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(transform.position,specialAttackRadius);
    }

    public void OnSweepAttack(InputValue val)
    {
        if(Time.fixedTime>=nextSpecialAttackTime){
            animator.SetTrigger("IsAttacking");
            Collider2D[] colliders=Physics2D.OverlapCircleAll(transform.position,specialAttackRadius,enemyLayer);
            if(colliders.Length!=0){
                foreach(Collider2D collider in colliders){
                    collider.GetComponent<EnemyControl>().take_damage(specialAttackDamage);
                }
            }
            nextSpecialAttackTime=Time.fixedTime+specialAttackCooldown;
        }
    }

    public void takeDamage(float damage)
    {
        currentHealth-=damage;
        Color cl=GetComponent<SpriteRenderer>().color;
        GetComponent<SpriteRenderer>().color=new Color(cl.r,cl.g-5,cl.b-5);
        if (currentHealth <= 0)
        {
            animator.SetBool("IsDead",true);
            GetComponent<BoxCollider2D>().enabled=false;
            enabled=false;
        }
    }
 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb=GetComponent<Rigidbody2D>();
        animator=GetComponent<Animator>();
        //takes the animator component from the input given in script and converts it to a variable
        currentHealth=maxHealth;
    }

    void Awake()
    {
        controls = new InputSystem_Actions();
    }

    void OnEnable()
    {
        controls.Enable();
    }

    void OnDisable()
    {
        controls.Disable();
    }

    void FixedUpdate()
    {
        if (controls.Player.Sprint.IsPressed())
        {
            rb.AddForce(moveInput*sprintForce);
        }
        else
        {
            rb.AddForce(moveInput*moveForce);
        }
        bool Is_Running=moveInput.sqrMagnitude > 0.01f;
        animator.SetBool("Is_Running",Is_Running);
        //if we are not moving then we are not setting x and y as it retains the previous value
        if (Is_Running)
        {
            animator.SetFloat("X",moveInput.x);
            animator.SetFloat("Y",moveInput.y);
        }
    }
}
