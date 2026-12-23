using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Shockwave : MonoBehaviour
{
    [Header("Shockwave Settings")]
    [SerializeField] private float speed = 8f;
    [SerializeField] private int damage = 1;

    private Vector2 moveDirection = Vector2.left;

    public void Setup(Vector2 direction)
    {
        moveDirection = direction.normalized;

        if (moveDirection.x < 0)
        {
            Vector3 scale = transform.localScale;
            scale.x = Mathf.Abs(scale.x) * -1;
            transform.localScale = scale;
        }

    }

    public void DestoryShockwave()
    {
        Destroy(gameObject);
    }

    private void Update()
    {
        transform.Translate(moveDirection * speed * Time.deltaTime, Space.World);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Damagable damagable = collision.GetComponent<Damagable>();
        if (damagable != null && collision.CompareTag("Player"))
        {
            damagable.OnHit(damage, transform);
            Destroy(gameObject);
        }
    }
}
