using System.Collections;
using UnityEngine;

[RequireComponent(typeof(BigMouseEnemy))]
public class BigMouseEnemy : Enemy
{
    public enum BossState { Idle, Jumping, Rolling, Recovery }

    [Header("Boss Core Settings")]
    [SerializeField] private float idleWaitTime = 2.5f;
    [SerializeField] private float recoveryDuration = 1.5f;
    [SerializeField] private Transform playerTransform;

    [Header("Attack 1: Jump & Slam Settings")]
    [SerializeField] private float jumpForceY = 12f;
    [SerializeField] private GameObject shockwavePrefab;
    [SerializeField] private Transform shockwaveSpawnPoint;
    [SerializeField] private float slamShakeMagnitude = 0.3f;

    [Header("Attack 2: Choji Roll Settings")]
    [SerializeField] private float rollSpeed = 7f;
    [SerializeField] private float rollDuration = 2.5f;
    [SerializeField] private float ledgeCheckDistance = 2f;
    [SerializeField] private Transform ledgeCheckPoint;

    [Header("Splitter Settings")]
    [SerializeField] private GameObject smallMousePrefab;
    [SerializeField] private int spawnCount = 5;
    [SerializeField] private float minHorizontalForce = -2f;
    [SerializeField] private float maxHorizontalForce = 2f;
    [SerializeField] private float minVerticalForce = 4f;
    [SerializeField] private float maxVerticalForce = 7f;

    private BossState currentState = BossState.Idle;
    private Coroutine activeBehaviorRoutine;
    private bool useRollNext = false;

    protected override void Awake()
    {
        base.Awake();

        if (playerTransform == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) playerTransform = player.transform;
        }
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        currentState = BossState.Idle;
        activeBehaviorRoutine = StartCoroutine(BossBehaviorLoop());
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
                activeBehaviorRoutine = StartCoroutine(BossBehaviorLoop());
                currentState = BossState.Idle;

                if (animator != null)
                {
                    animator.SetBool(AnimationStrings.isRolling, false);
                }
            }
            return;
        }

        if (currentState == BossState.Idle || currentState == BossState.Recovery)
        {
            LookAtPlayer();
        }
    }

    private IEnumerator BossBehaviorLoop()
    {
        while (IsAlive)
        {
            currentState = BossState.Idle;
            rb.velocity = new Vector2(0f, rb.velocity.y);
            yield return new WaitForSeconds(idleWaitTime);

            if (!IsAlive || isKnockbackActive) break;

            if (useRollNext)
            {
                yield return StartCoroutine(RollAttackRoutine());
            }
            else
            {
                yield return StartCoroutine(JumpSlamRoutine());
            }

            useRollNext = !useRollNext;

            currentState = BossState.Recovery;
            rb.velocity = Vector2.zero;
            yield return new WaitForSeconds(recoveryDuration);
        }
    }

    private IEnumerator JumpSlamRoutine()
    {
        currentState = BossState.Jumping;

        if (animator != null)
        {
            animator.SetTrigger(AnimationStrings.jump);
        }

        yield return new WaitForSeconds(0.2f);

        rb.velocity = new Vector2(0f, jumpForceY);

        yield return new WaitForSeconds(0.2f);

        while (IsAlive && !touchingDirections.OnGround)
        {
            yield return null;
        }

        if (IsAlive)
        {
            OnSlamImpact();
        }
    }

    private IEnumerator RollAttackRoutine()
    {
        currentState = BossState.Rolling;
        rb.velocity = Vector2.zero;

        LookAtPlayer();
        float xDirection = FacingRight ? 1f : -1f;

        if (animator != null)
        {
            animator.SetBool(AnimationStrings.isRolling, true);
        }

        float rollTimer = 0f;

        while (rollTimer < rollDuration && IsAlive && !isKnockbackActive)
        {
            if (!IsGroundAhead())
            {
                break;
            }

            rb.velocity = new Vector2(xDirection * rollSpeed, rb.velocity.y);
            rollTimer += Time.deltaTime;
            yield return null;
        }

        if (animator != null)
        {
            animator.SetBool(AnimationStrings.isRolling, false);
        }

        rb.velocity = Vector2.zero;
    }

    private void OnSlamImpact()
    {
        SpawnShockwave();

        if (SmoothCamera2D.Instance != null)
        {
            SmoothCamera2D.Instance.Shake(slamShakeMagnitude);
        }
    }

    private void SpawnShockwave()
    {
        if (shockwavePrefab == null) return;

        Vector3 spawnPos = shockwaveSpawnPoint != null ? shockwaveSpawnPoint.position : transform.position;
        Vector2 waveDir = FacingRight ? Vector2.right : Vector2.left;

        GameObject waveObj = Instantiate(shockwavePrefab, spawnPos, Quaternion.identity);
        Shockwave waveScript = waveObj.GetComponent<Shockwave>();
        if (waveScript != null)
        {
            waveScript.Setup(waveDir);
        }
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

    private void LookAtPlayer()
    {
        if (playerTransform == null) return;
        FacingRight = playerTransform.position.x > transform.position.x;
    }

    protected override void HandleHitReaction(int currentHealth, Transform attackerTransform)
    {
        base.HandleHitReaction(currentHealth, attackerTransform);

        currentState = BossState.Idle;
        if (animator != null)
        {
            animator.SetBool(AnimationStrings.isRolling, false);
        }

        if (activeBehaviorRoutine != null)
        {
            StopCoroutine(activeBehaviorRoutine);
            activeBehaviorRoutine = StartCoroutine(BossBehaviorLoop());
        }
    }

    #region Death & Splitter Logic
    protected override void HandleDeath()
    {
        base.HandleDeath();

        if (animator != null)
        {
            animator.SetBool(AnimationStrings.isRolling, false);
        }

        FadeRemoveBehaviour fadeScript = animator.GetBehaviour<FadeRemoveBehaviour>();
        if (fadeScript != null)
        {
            fadeScript.OnFadeFinish += SpawnSmallMice;
        }
        else
        {
            SpawnSmallMice();
        }
    }

    private void SpawnSmallMice()
    {
        FadeRemoveBehaviour fadeScript = animator.GetBehaviour<FadeRemoveBehaviour>();
        if (fadeScript != null)
        {
            fadeScript.OnFadeFinish -= SpawnSmallMice;
        }

        if (smallMousePrefab == null) return;

        for (int i = 0; i < spawnCount; i++)
        {
            float randomXPos = Random.Range(-0.8f, 0.8f);
            Vector3 spawnOffset = new Vector3(randomXPos, 0.3f, 0f);

            GameObject newMouse = Instantiate(smallMousePrefab, transform.position + spawnOffset, Quaternion.identity);

            float randomScale = Random.Range(0.85f, 1.15f);
            newMouse.transform.localScale *= randomScale;

            MouseEnemy mouseScript = newMouse.GetComponent<MouseEnemy>();
            if (mouseScript != null)
            {
                mouseScript.baseSpeed *= Random.Range(0.75f, 1.25f);
            }

            Rigidbody2D mouseRb = newMouse.GetComponent<Rigidbody2D>();
            if (mouseRb != null)
            {
                float randomX = Random.Range(minHorizontalForce, maxHorizontalForce);
                float randomY = Random.Range(minVerticalForce, maxVerticalForce);
                mouseRb.AddForce(new Vector2(randomX, randomY), ForceMode2D.Impulse);
            }
        }
    }
    #endregion
}