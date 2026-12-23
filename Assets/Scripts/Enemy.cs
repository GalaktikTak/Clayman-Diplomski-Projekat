using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Animator), typeof(Damagable))]
public abstract class Enemy : MonoBehaviour
{
    [Header("Base Enemy Settings")]
    public float baseSpeed = 4f;

    [Header("Base Knockback Settings")]
    public float knockbackForceX = 4f;
    public float knockbackForceY = 3f;
    public float knockbackDuration = 0.2f;

    protected Rigidbody2D rb;
    protected Animator animator;
    protected Damagable damagable;
    protected TouchingDirections touchingDirections;

    private bool _facingRight = false;
    private bool _isAlive = true;

    protected bool isKnockbackActive = false;

    public bool FacingRight
    {
        get { return _facingRight; }
        set
        {
            if(_facingRight != value)
            {
                _facingRight = value;
                transform.Rotate(0f, 180f, 0f);
            }
        }
    }

    public bool IsAlive
    {
        get { return _isAlive; }
        set
        {
            _isAlive = value;
            animator.SetBool(AnimationStrings.isAlive, value);
        }
    }

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        damagable = GetComponent<Damagable>();
        touchingDirections = GetComponent<TouchingDirections>();
    }

    protected virtual void OnEnable()
    {
        if(damagable != null)
        {
            damagable.OnDamaged += HandleHitReaction;
            damagable.OnDeath += HandleDeath;
        }
    }

    protected virtual void OnDisable()
    {
        if (damagable != null)
        {
            damagable.OnDamaged -= HandleHitReaction;
            damagable.OnDeath -= HandleDeath;
        }
    }

    protected virtual void HandleHitReaction(int currentHealt, Transform attackerTransform)
    {
        isKnockbackActive = true;
        animator.SetTrigger(AnimationStrings.hit);

        rb.velocity = Vector2.zero;

        float knockbackDirection = (attackerTransform.position.x > transform.position.x) ? -1f : 1f;

        Vector2 forceVector = new Vector2(knockbackDirection * knockbackForceX, knockbackForceY);
        rb.AddForce(forceVector, ForceMode2D.Impulse);

        StartCoroutine(KnockbackRecoveryRoutine());
    }
    private IEnumerator KnockbackRecoveryRoutine()
    {
        yield return new WaitForSeconds(knockbackDuration);
        isKnockbackActive = false;
    }

    protected virtual void HandleDeath()
    {
        StopAllCoroutines();
        isKnockbackActive = false;
        IsAlive = false;
        rb.velocity = new Vector2(0f, rb.velocity.y);
        animator.SetTrigger(AnimationStrings.death);
    }
}
