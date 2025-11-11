using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    private Rigidbody2D rb;
    private SpriteRenderer sprite;
    private Animator anim;
    private Vector2 dir;
    public float moveSpeed = 1f;
    public float jumpSpeed = 1f;
    private bool isGrounded = false;
    private bool isClimbing = false;
    private bool isJumping = false;
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
    }

    private void Update()
    {
        if (Input.GetButtonDown("Jump"))
        {
            dir = Vector2.up * jumpSpeed;
            //isJumping = true;
        }
        else
        {
            dir += Physics2D.gravity* Time.deltaTime;
        
        }
        dir.x = Input.GetAxis("Horizontal") * moveSpeed;
        if (isGrounded == true)
        {
            dir.y = Mathf.Max(dir.y, -1f);
        }
        if (isClimbing == true)
        {
            dir.y = Input.GetAxis("Vertical") * moveSpeed;
            if(dir.y != 0)
                anim.SetBool("isClimbing", true);
        }
        else if (isClimbing == false)
        {
            anim.SetBool("isClimbing", false);
        }

        if (dir.x > 0)
        {
            sprite.flipX = false;
            anim.SetBool("isMoving", true);
        }
        else if (dir.x < 0)
        {
            sprite.flipX = true;
            anim.SetBool("isMoving", true);
        }
        else
        {
            anim.SetBool("isMoving", false);
        }
    }

    private void FixedUpdate()
    {
        rb.MovePosition(rb.position + dir * Time.fixedDeltaTime);
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;

        }
        else if (other.gameObject.CompareTag("Barrel"))
        {
            RestartLevel();
        }
        else if(other.gameObject.CompareTag("Princess"))
        {
            LoadNextLevel();
        }
        

    }
    
    private void OnTriggerEnter2D(Collider2D other) 
    {
        if (other.gameObject.CompareTag("Ladder"))
        {
            isClimbing = true;

        }

    }
    private void OnCollisionExit2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;

        }
        

    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Ladder"))
        {
            isClimbing = false;

        }
    }

    private void RestartLevel()
    {
        SceneManager.LoadScene(0);
    } 
    private void LoadNextLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
    
}
