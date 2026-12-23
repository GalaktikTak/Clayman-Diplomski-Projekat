using System.Collections;
using UnityEngine;

[RequireComponent(typeof(HoppingMouseEnemy))]
public class HoppingMouseEnemy : Enemy
{
    [Header("Hopping Settings")]
    [SerializeField] private float hopForceX = 3.5f;
    [SerializeField] private float hopForceY = 3.5f;
    [SerializeField] private float timeBetweenHops = 1.2f;

    [Header("Charging Settings")]
    [SerializeField] private float detectionRange = 5f;
    [SerializeField] private float sprintSpeed = 6f;
    [SerializeField] private float sprintDuration = 2f;
    [SerializeField] private float sprintCooldown = 3f;
    [SerializeField] private LayerMask playerLayer;

    [Header("Ledge & Flip Settings")]
    [SerializeField] private Transform ledgeCheckPoint;
    [SerializeField] private float ledgeCheckDistance = 2f;
    [SerializeField] private float flipCooldown = 0.2f;

    private enum MouseState { Hopping, Crouching, Sprinting }
    private MouseState currentState = MouseState.Hopping;
    private Coroutine activeBehaviorRoutine;

    private float lastFlipTime;
    private float lastSprintEndTime = -999f;

    protected override void OnEnable()
    {
        base.OnEnable();
        currentState = MouseState.Hopping;
        activeBehaviorRoutine = StartCoroutine(HopRoutine());

    }

    protected override void OnDisable()
    {
        base.OnDisable();
        StopAllCoroutines();
    }

    private void Update()
    {
        if (!IsAlive) return;

        if (animator != null && touchingDirections != null)
        {
            animator.SetBool(AnimationStrings.onGround, touchingDirections.OnGround);
        }

        if (isKnockbackActive)
        {
            if (activeBehaviorRoutine != null)
            {
                StopCoroutine(activeBehaviorRoutine);
                activeBehaviorRoutine = StartCoroutine(HopRoutine());
                currentState = MouseState.Hopping;
            }
            return;
        }

        if (touchingDirections != null && touchingDirections.OnGround)
        {
            if (currentState == MouseState.Hopping && DetectPlayer() && Time.time >= lastSprintEndTime + sprintCooldown)
            {
                SwitchToSprintSequence();
                return;
            }

            if (currentState == MouseState.Hopping)
            {
                HandlePatrolFlipping();
            }
        }
    }

    private IEnumerator HopRoutine()
    {
        while (IsAlive)
        {
            yield return new WaitForSeconds(timeBetweenHops);

            if (IsAlive && !isKnockbackActive && touchingDirections != null && touchingDirections.OnGround && currentState == MouseState.Hopping)
            {
                if (animator != null)
                {
                    animator.SetTrigger(AnimationStrings.hop);
                }
            }
        }
    }

    private void SwitchToSprintSequence()
    {
        if (activeBehaviorRoutine != null)
        {
            StopCoroutine(activeBehaviorRoutine);
        }
        activeBehaviorRoutine = StartCoroutine(ChargeSequenceRoutine());
    }

    private IEnumerator ChargeSequenceRoutine()
    {
        currentState = MouseState.Crouching;
        rb.velocity = Vector2.zero;

        if (animator != null)
        {
            animator.SetTrigger(AnimationStrings.crouchToSprint);
        }

        yield return new WaitForSeconds(0.4f);

        currentState = MouseState.Sprinting;
        if (animator != null)
        {
            animator.SetBool(AnimationStrings.isSprinting, true);
        }

        float sprintTimer = 0f;
        float xDirection = FacingRight ? 1f : -1f;

        while (sprintTimer < sprintDuration && IsAlive && !isKnockbackActive)
        {
            if (!IsGroundAhead())
            {
                break;
            }

            rb.velocity = new Vector2(xDirection * sprintSpeed, rb.velocity.y);
            sprintTimer += Time.deltaTime;
            yield return null;
        }

        lastSprintEndTime = Time.time;

        if (animator != null)
        {
            animator.SetBool(AnimationStrings.isSprinting, false);
        }

        rb.velocity = Vector2.zero;
        currentState = MouseState.Hopping;
        activeBehaviorRoutine = StartCoroutine(HopRoutine());
    }

    public void ExecuteHopForce()
    {
        if (!IsAlive || isKnockbackActive || currentState != MouseState.Hopping) return;

        float xDirection = FacingRight ? 1f : -1f;

        rb.velocity = Vector2.zero;

        Vector2 hopForce = new Vector2(xDirection * hopForceX, hopForceY);
        rb.AddForce(hopForce, ForceMode2D.Impulse);
    }

    private void HandlePatrolFlipping()
    {
        bool hitWall = touchingDirections.onWall;
        bool overLedge = !IsGroundAhead();

        if ((hitWall || overLedge) && Time.time >= lastFlipTime + flipCooldown)
        {
            FacingRight = !FacingRight;
            lastFlipTime = Time.time;
        }
    }

    private bool DetectPlayer()
    {
        Vector2 raycastDir = FacingRight ? Vector2.right : Vector2.left;

        RaycastHit2D hit = Physics2D.Raycast(
            transform.position,
            raycastDir,
            detectionRange,
            playerLayer
        );

        return hit.collider != null;
    }

    private bool IsGroundAhead()
    {
        if (ledgeCheckPoint == null || touchingDirections == null) return true;

        RaycastHit2D hit = Physics2D.Raycast(
            ledgeCheckPoint.position,
            Vector2.down,
            ledgeCheckDistance,
            touchingDirections.contactFilter.layerMask
        );

        return hit.collider != null;
    }

    protected override void HandleHitReaction(int currentHealth, Transform attackerTransform)
    {
        base.HandleHitReaction(currentHealth, attackerTransform);

        currentState = MouseState.Hopping;
        if (animator != null)
        {
            animator.SetBool(AnimationStrings.isSprinting, false);
        }

        if (activeBehaviorRoutine != null)
        {
            StopCoroutine(activeBehaviorRoutine);
            activeBehaviorRoutine = StartCoroutine(HopRoutine());
        }
    }

    protected override void HandleDeath()
    {
        base.HandleDeath();
        currentState = MouseState.Hopping;
    }

    private void OnDrawGizmosSelected()
    {
        if (ledgeCheckPoint != null)
        {
            Gizmos.color = Color.red;
            Vector3 startPos = ledgeCheckPoint.position;
            Vector3 endPos = startPos + (Vector3.down * ledgeCheckDistance);

            Gizmos.DrawLine(startPos, endPos);

            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(endPos, 0.05f);
        }
    }
}