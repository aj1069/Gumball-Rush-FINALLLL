using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    public bool isDead = false;

    // This is for the Red Blocks (Collisions)
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            Die();
        }
    }

    // This is for the Enemies (Triggers)
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            Die();
        }
    }

    void Die()
    {
        if (isDead) return; // Prevent dying twice
        
        isDead = true;
        Debug.Log("Player died! Restarting...");
        
        // Reload the scene to restart
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}