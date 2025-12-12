using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    public float moveForce=10f;
    public float sprintForce=30f;

    private InputSystem_Actions controls;
    private Rigidbody2D rb;
    private Vector2 moveInput;
    private Animator animator;
    
    public void OnMove(InputValue value)
    {
        moveInput=value.Get<Vector2>();
    }
 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb=GetComponent<Rigidbody2D>();
        animator=GetComponent<Animator>();
        //takes the animator component from the input given in script and converts it to a variable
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

    // Update is called once per frame
    void Update()
    {   
        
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
