using System.Collections;
using UnityEngine;

public class WaspEnemy : Enemy
{
    [Header("Wasp Settings")]
    [SerializeField] private float flightSpeed = 3f;
    [SerializeField] private float patrolDistance = 3f;

    [Header("Bobbing Settings")]
    [SerializeField] private float bobFrequency = 5f;
    [SerializeField] private float bobAmplitude = 2f;

    [Header("Combat & Detection Settings")]
    [SerializeField] private float detectionRange = 5f;
    [SerializeField] private float windUpDuration = 0.4f;
    [SerializeField] private float swoopSpeed = 7f;
    [SerializeField] private float returnSpeed = 4f;
    [SerializeField] private float attackCooldown = 2f;

    private Vector2 startPosition;
    private float leftBound;
    private float rightBound;
    private int moveDirection = -1;

    private Transform playerTransform;

    // Wasp States
    private enum WaspState { Patrol, WindingUp, Swooping, Returning }
    private WaspState currentState = WaspState.Patrol;

    private Vector2 targetSwoopPosition;
    private float stateTimer = 0f;
    private float cooldownTimer = 0f;

    protected override void Awake()
    {
        base.Awake();
    }

    private void Start()
    {
        IsAlive = true;
        startPosition = transform.position;
        leftBound = startPosition.x - patrolDistance;
        rightBound = startPosition.x + patrolDistance;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
        }
    }

    private void Update()
    {
        if (!IsAlive) return;
        if (isKnockbackActive) return;

        if (cooldownTimer > 0f)
        {
            cooldownTimer -= Time.deltaTime;
        }

        switch (currentState)
        {
            case WaspState.Patrol:
                CheckForPlayer();
                HandlePatrolMovement();
                break;

            case WaspState.WindingUp:
                HandleWindUpState();
                break;

            case WaspState.Swooping:
                HandleSwoopMovement();
                break;

            case WaspState.Returning:
                HandleReturnMovement();
                break;
        }
    }

    private void CheckForPlayer()
    {
        if (playerTransform == null) return;
        if (cooldownTimer > 0f) return;

        float distanceToPlayer = Vector2.Distance(transform.position, playerTransform.position);

        if (distanceToPlayer <= detectionRange)
        {
            StartWindUp();
        }
    }

    private void StartWindUp()
    {
        currentState = WaspState.WindingUp;
        stateTimer = windUpDuration;

        FacingRight = (playerTransform.position.x > transform.position.x);
        rb.velocity = Vector2.zero;

        if (animator != null)
        {
            animator.SetTrigger(AnimationStrings.windUp);
        }
    }

    private void HandleWindUpState()
    {
        rb.velocity = Vector2.zero;
        stateTimer -= Time.deltaTime;

        if (stateTimer <= 0f)
        {
            StartSwoop();
        }
    }

    private void StartSwoop()
    {
        currentState = WaspState.Swooping;
        targetSwoopPosition = playerTransform.position;
        FacingRight = (targetSwoopPosition.x > transform.position.x);
    }

    private void HandleSwoopMovement()
    {
        FacingRight = (targetSwoopPosition.x > transform.position.x);

        transform.position = Vector2.MoveTowards(transform.position, targetSwoopPosition, swoopSpeed * Time.deltaTime);
        rb.velocity = Vector2.zero;

        // When it reaches the player's target location, switch to returning home and trigger the return animation immediately!
        if (Vector2.Distance(transform.position, targetSwoopPosition) < 0.2f)
        {
            currentState = WaspState.Returning;

            if (animator != null)
            {
                animator.SetTrigger(AnimationStrings.returnTrigger);
            }
        }
    }

    private void HandleReturnMovement()
    {
        // Face the direction of home while returning
        float directionToHome = startPosition.x - transform.position.x;
        if (Mathf.Abs(directionToHome) > 0.05f)
        {
            FacingRight = (directionToHome > 0);
        }

        transform.position = Vector2.MoveTowards(transform.position, startPosition, returnSpeed * Time.deltaTime);
        rb.velocity = Vector2.zero;

        // When it gets back home, resume patrolling and start cooldown
        if (Vector2.Distance(transform.position, startPosition) < 0.2f)
        {
            currentState = WaspState.Patrol;
            cooldownTimer = attackCooldown;
            moveDirection = FacingRight ? 1 : -1;
        }
    }

    private void HandlePatrolMovement()
    {
        float targetVelocityX = moveDirection * flightSpeed;
        float targetVelocityY = Mathf.Sin(Time.time * bobFrequency) * bobAmplitude;

        rb.velocity = new Vector2(targetVelocityX, targetVelocityY);

        if (transform.position.x >= rightBound)
        {
            moveDirection = -1;
            FacingRight = false;
        }
        else if (transform.position.x <= leftBound)
        {
            moveDirection = 1;
            FacingRight = true;
        }
    }
}