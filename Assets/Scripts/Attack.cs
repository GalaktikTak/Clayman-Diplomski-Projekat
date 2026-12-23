using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Attack : MonoBehaviour
{
    public int damage;
    Damagable damagable;
    
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        damagable = collision.GetComponent<Damagable>();
        if (damagable != null)
        {
            damagable.OnHit(damage, transform);
        }
    }
}
