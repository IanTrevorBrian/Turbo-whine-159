using System.Collections;
using System.Collections.Generic;
using UnityEngine; //Without this, Unity-specific stuff wouldnt work. Tells C# that you want to use Unity built-in classes (like MonoBehaviour, Rigidbody2D, Input, Vector2.

public class PlayerController : MonoBehaviour
{
    public float jumpforce = 10f; //controls how strong the jump is
    private Rigidbody2D rb; //Stores a reference to the players Rigidbody2D
    private bool isGrounded = true; //Tracks whether the player is touching the ground,prevents double-jumping and starts as true so the player can jump immediately



    // Start is called before the first frame update and runs once when the game starts
    void Start()
    {
        rb = GetComponent<Rigidbody2D>(); //Finds the Rigidbody2D attached to the same GameObject and stores it in rb so you dont have to keep searching for it.
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded) //player pressed the spacebar this frame. If both are true it instantly pushes the player upward
        {
            rb.velocity = Vector2.up * jumpforce;
            isGrounded = false;
        }
    }

    private void onCollisionEnter2D (Collision2D collision) //Called automatically when the player collides with something
    {
        if (collision.gameObject.CompareTag("Ground")) //Checks if the object hit has the tag "Ground". If true, Allows jumping again
        {
            isGrounded = true;
        }
    }
}

    
