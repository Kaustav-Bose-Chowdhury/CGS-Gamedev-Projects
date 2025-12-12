using System;
using UnityEngine;
using UnityEngine.UIElements;

public class Wall : MonoBehaviour
{
    private BoxCollider2D wallCollider;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        wallCollider = GetComponent<BoxCollider2D>();
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.tag == "Player")
        {
            wallCollider.isTrigger = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
