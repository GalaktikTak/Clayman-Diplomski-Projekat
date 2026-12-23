using UnityEngine;

public class DeathZone : MonoBehaviour
{
    [SerializeField] private int damage = 10;
    [SerializeField] private Transform respawnCheckpoint;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        collision.GetComponent<Damagable>().OnHit(damage, transform);

        if (respawnCheckpoint != null)
        {
            Rigidbody2D rb = collision.GetComponent<Rigidbody2D>();
            if (rb != null) rb.velocity = Vector2.zero;

            collision.transform.position = respawnCheckpoint.position;
        }
    }
}