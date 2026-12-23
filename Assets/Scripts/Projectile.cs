using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float projectileSpeed = 5f;
    public int damage = 10;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        // transform.right automatically points Left (-1) or Right (1) 
        // based on the rotation inherited from the player
        rb.velocity = new Vector2(transform.right.x * projectileSpeed, rb.velocity.y);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Damagable damagable = collision.GetComponent<Damagable>();

        if (damagable != null)
        {
            damagable.OnHit(damage, transform);
            Destroy(gameObject);
        }
    }
}