using UnityEngine;

public class Movement : MonoBehaviour
{
    public float speed = 5f;
    public float JumpingSpeed = 6.8f; 
    public float speedIncreaseRate = 0.1f;
    public float maxSpeed = 15f;

    private Rigidbody2D body;
    private PlayerHealth healthScript;
    private float startingX;
    private bool isTouchingGround = false;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        healthScript = GetComponent<PlayerHealth>();
        startingX = transform.position.x;
    }

    void Update()
    {
        if (healthScript != null && !healthScript.isDead)
        {
            // Changed to GetKey so holding it down spams the Jump function
            if (Input.GetKey(KeyCode.Space))
            {
                Jump();
            }
        }
    }

    void FixedUpdate()
    {
        if (healthScript != null && !healthScript.isDead)
        {
            float distanceTraveled = transform.position.x - startingX;
            float currentSpeed = Mathf.Clamp(speed + (distanceTraveled * speedIncreaseRate), speed, maxSpeed);
            body.linearVelocity = new Vector2(currentSpeed, body.linearVelocity.y);
        }
    }

    public void Jump()
    {
        if (isTouchingGround)
        {
            body.linearVelocity = new Vector2(body.linearVelocity.x, JumpingSpeed);
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        isTouchingGround = true;
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        isTouchingGround = false;
    }
}