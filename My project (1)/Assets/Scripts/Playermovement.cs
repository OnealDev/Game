using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
     public float moveSpeed = 5f;     // How fast the player moves left/right
     public float jumpForce = 10f;    // Force of the jump
     private Rigidbody2D rb;          // Reference to the Rigidbody2D
     private bool isGrounded;         // To check if player is on the ground

     void Start()
     {
          rb = GetComponent<Rigidbody2D>();
     }

     void Update()
     {
          // --- Move left/right ---
          float move = Input.GetAxis("Horizontal");
          rb.linearVelocity = new Vector2(move * moveSpeed, rb.linearVelocity.y);


          // --- Jump ---
          if (Input.GetButtonDown("Jump") && isGrounded)
          {
               rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
          }
     }

     // --- Detect ground collisions ---
     private void OnCollisionEnter2D(Collision2D collision)
     {
          if (collision.gameObject.CompareTag("Ground"))
          {
               isGrounded = true;
          }
     }

     private void OnCollisionExit2D(Collision2D collision)
     {
          if (collision.gameObject.CompareTag("Ground"))
          {
               isGrounded = false;
          }
     }
}
