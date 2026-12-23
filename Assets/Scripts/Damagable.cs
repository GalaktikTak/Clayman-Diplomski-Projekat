using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

public class Damagable : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;

    [Header("Invincibility Settings")]
    public float invincibilityDuration = 0.5f;
    [SerializeField] private bool isInvincible = false;
    private bool isDead = false;

    public event Action<int, Transform> OnDamaged;
    public event Action OnDeath;

    void Start()
    {
        if (gameObject.CompareTag("Player") && GameManager.Instance != null)
        {
            maxHealth = GameManager.Instance.maxHealth;
            currentHealth = GameManager.Instance.currentHealth;
        }
        else
        {
            currentHealth = maxHealth; 
        }
    }

    public void ResetHealth()
    {
        currentHealth = maxHealth;
        isDead = false;
        isInvincible = false;

        if (gameObject.CompareTag("Player") && GameManager.Instance != null)
        {
            GameManager.Instance.UpdateHealth(currentHealth, maxHealth);
        }
        OnDamaged?.Invoke(currentHealth, null);
    }

    public void OnHit(int damage, Transform attackerTransform)
    {
        
        if (isDead || isInvincible) return;

        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        if (gameObject.CompareTag("Player") && GameManager.Instance != null)
        {
            GameManager.Instance.UpdateHealth(currentHealth, maxHealth);
        }

        OnDamaged?.Invoke(currentHealth, attackerTransform);

        if (currentHealth <= 0)
        {
            isDead = true;
            if (gameObject.CompareTag("Player")) ResetHealth();
            OnDeath?.Invoke();
        }
        else if (invincibilityDuration > 0f)
        {
            StartCoroutine(BecomeInvincible());
        } 

    }

    private IEnumerator BecomeInvincible()
    {
        isInvincible = true;
        yield return new WaitForSeconds(invincibilityDuration);
        isInvincible = false;
    }
}