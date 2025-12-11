using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    public float moveSpeed=5f;
    public float sprintSpeed=20f;
    public Vector2 X_bound=new Vector2(-10,10);
    public Vector2 Y_bound=new Vector2(-10,10);
    //private RigidBody2D rb;
    private Vector2 moveInput;
    private Animator animator;
    
    public void OnMove(InputValue value)
    {
        moveInput=value.Get<Vector2>();
        Debug.Log("Moving");
    }

    public void OnLook(InputValue value)
    {
        Vector2 val=value.Get<Vector2>();
        Debug.Log("Looking in "+val.x+" "+val.y);
    }

    public void OnSprint(InputValue value)
    {
        float val=value.Get<float>();
        Debug.Log("Sprint "+val);
    }

    public void OnAttack(InputValue value)
    {
        float val=value.Get<float>();
        Debug.Log("Attack "+val);
    }

    public void OnInteract(InputValue value)
    {
        float val=value.Get<float>();
        Debug.Log("Interact "+val);
    }

    public void OnCrouch(InputValue value)
    {
        float val=value.Get<float>();
        Debug.Log("Crouch "+val);
    }

    public void OnJump(InputValue value)
    {
        float val=value.Get<float>();
        Debug.Log("Jump "+val);
    }

    public void OnPrevious(InputValue value)
    {
        float val=value.Get<float>();
        Debug.Log("Previous "+val);
    }

    public void OnNext(InputValue value)
    {
        float val=value.Get<float>();
        Debug.Log("Next "+val);
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //rb=GetComponent<RigidBody2D>();
        animator=GetComponent<Animator>();
        //takes the animator component from the input given in script and converts it to a variable
    }

    // Update is called once per frame
    void Update()
    {   
        bool cond1 = transform.position.x < X_bound.y || moveInput.x <= 0;
        bool cond2 = transform.position.x > X_bound.x || moveInput.x >= 0;
        bool cond3 = transform.position.y < Y_bound.y || moveInput.y <= 0;
        bool cond4 = transform.position.y > Y_bound.x || moveInput.y >= 0;
        if(cond1 && cond2 && cond3 && cond4)
        {   
            if(Input.GetKey(KeyCode.LeftShift))
            {
                transform.position += (Vector3)moveInput * sprintSpeed * Time.deltaTime;
            }
            else
            {
                transform.position += (Vector3)moveInput * moveSpeed * Time.deltaTime;
            }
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
