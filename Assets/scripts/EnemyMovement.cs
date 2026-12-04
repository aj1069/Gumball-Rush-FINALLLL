using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public float speed = 5f; 
    private Transform playerTransform;
    private Rigidbody2D rb;

    void Start()
    {
        // Find the player
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }

        // Get the Rigidbody component
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (playerTransform != null && rb != null)
        {
            // Calculate the direction from the enemy to the player
            Vector2 direction = (playerTransform.position - transform.position).normalized;

            // Move the enemy's physics velocity in that direction
            rb.linearVelocity = direction * speed;
        }
    }
}