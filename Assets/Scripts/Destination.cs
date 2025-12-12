using UnityEngine;

public class Destination : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Box")
        {
            Debug.Log("Triggered");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
