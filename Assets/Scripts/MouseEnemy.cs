using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MouseEnemy : Enemy
{
    [Header("Mouse Specific Sensors")]
    public DetectionZone cliffCheck;
    public DetectionZone attackZone;

    [Header("Behavior Variation Settings")]
    [SerializeField] private float minTurnDelay = 0.1f;
    [SerializeField] private float maxTurnDelay = 0.5f;
    private bool isTurning = false;

    private bool _hasTarget;
    private float workingSpeed;

    public bool HasTarget
    {
        get { return _hasTarget; }
        set
        {
            _hasTarget = value;
            animator.SetBool(AnimationStrings.hasTarget, value);
        }
    }

    public float AttackCooldown
    {
        get { return animator.GetFloat(AnimationStrings.attackCooldown); }
        set { animator.SetFloat(AnimationStrings.attackCooldown, Mathf.Max(value, 0)); }
    }

    protected override void Awake()
    {
        base.Awake();
        workingSpeed = baseSpeed;
    }

    private void Update()
    {
        if (!IsAlive) return;

        if (isKnockbackActive)
        {
            workingSpeed = 0f;
            return;
        }

        // Check if flipping is needed and make sure a turn is not already in progress
        bool needsToFlip = touchingDirections.onWall || cliffCheck.collisions.Count == 0;
        if (needsToFlip && !isTurning)
        {
            FacingRight = !FacingRight;
        }

        HasTarget = attackZone.collisions.Count > 0;

        if (HasTarget && AttackCooldown <= 0)
            workingSpeed = 0f;
        else
            workingSpeed = FacingRight ? -baseSpeed : baseSpeed;

        if (AttackCooldown > 0)
        {
            AttackCooldown -= Time.deltaTime;
        }
    }

    private void FixedUpdate()
    {
        if (IsAlive && !isKnockbackActive)
        {
            rb.velocity = new Vector2(workingSpeed, rb.velocity.y);
        }
    }

    private IEnumerator TurnDelayRoutine()
    {
        isTurning = true;

        // Add a randomized delay before turning around
        float delay = Random.Range(minTurnDelay, maxTurnDelay);
        yield return new WaitForSeconds(delay);

        FacingRight = !FacingRight;

        isTurning = false;
    }
}