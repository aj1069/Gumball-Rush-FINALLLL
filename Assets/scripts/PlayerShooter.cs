using UnityEngine;

public class PlayerShooter : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform gunTransform;
    public float fireCooldown = 0.25f;
    public float targetRange = 15f; // How far the gun can "see" enemies

    private float nextFireTime = 0f;

    public void TryShoot()
    {
        if (Time.time < nextFireTime) return;
        nextFireTime = Time.time + fireCooldown;

        Vector2 dir = GetShootDirection();
        
        GameObject bullet = Instantiate(bulletPrefab, gunTransform.position, Quaternion.identity);
        bullet.GetComponent<Bullet>().Init(dir);
    }

    Vector2 GetShootDirection()
    {
        Transform target = FindNearestEnemyToRight();
        
        // If it finds an enemy, aim at it. Otherwise, shoot straight right.
        if (target != null)
            return (target.position - gunTransform.position).normalized;
        
        return Vector2.right;
    }

    Transform FindNearestEnemyToRight()
    {
        // Finds all colliders within the target range
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, targetRange);
        Transform best = null;
        float bestDist = Mathf.Infinity;

        foreach (var hit in hits)
        {
            // Only target enemies to the RIGHT of the player
            Vector2 toEnemy = hit.transform.position - transform.position;
            if (toEnemy.x <= 0) continue; 
            
            // Check if it has the Enemy tag
            if (hit.CompareTag("Enemy"))
            {
                float d = toEnemy.sqrMagnitude;
                if (d < bestDist) 
                { 
                    bestDist = d; 
                    best = hit.transform; 
                }
            }
        }
        return best;
    }
}