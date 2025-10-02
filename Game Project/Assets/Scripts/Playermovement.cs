using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
     public float moveSpeed = 5f;
     public float jumpForce = 10f;
     private Rigidbody2D rb;
     private bool isGrounded;

     void Start()
     {
          rb = GetComponent<Rigidbody2D>();
     }

     void Update()
     {
          float move = 0f;

          // --- Left/Right Movement with Arrow Keys ---
          if (Input.GetKey(KeyCode.LeftArrow))
               move = -1f;
          else if (Input.GetKey(KeyCode.RightArrow))
               move = 1f;

          rb.linearVelocity = new Vector2(move * moveSpeed, rb.linearVelocity.y);

          // --- Jump with Up Arrow ---
          if (Input.GetKeyDown(KeyCode.UpArrow) && isGrounded)
          {
               rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
          }
     }

     private void OnCollisionEnter2D(Collision2D collision)
     {
          if (collision.gameObject.CompareTag("Ground"))
               isGrounded = true;
     }

     private void OnCollisionExit2D(Collision2D collision)
     {
          if (collision.gameObject.CompareTag("Ground"))
               isGrounded = false;
     }
}
