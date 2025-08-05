using UnityEngine;

public class BasicEnemy : Enemy
{
    private void onTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            player.TakeDamage();
        }
    }
}