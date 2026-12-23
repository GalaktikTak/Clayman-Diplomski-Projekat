using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using System;
public class PlayerController : MonoBehaviour
{
    [Header("Movement Stats")]
    public float speed = 3f;
    public float jumpImpulse = 5f;
    public float fallMultiplier = 2.5f;
    public float lowJumpMultiplier = 1.5f;

    [Header("Knockback Settings")]
    public float knockbackForceX = 4f;
    public float knockbackForceY = 3f;
    public float knockbackDuration = 0.25f;

    public Rigidbody2D rb;
    private SpriteRenderer sr;
    private Animator animator;
    private AmmoManager ammoManager;
    private Damagable damagable;
    private TouchingDirections touchingDirections;

    [SerializeField]
    private ParticleSystem dust;

    private float playerInput;
    private bool isJumpPressed; 
    private bool _isCrouching = false;
    private bool _facingRight = true;

    [Header("Jump Buffer Settings")]
    [SerializeField] private float jumpBufferTime = 0.15f;
    private float jumpBufferCounter;

    [Header("Coyote Time Settings")]
    [SerializeField] private float coyoteTime = 0.15f;
    private float coyoteCounter;

    [Header("Wall Slide Settings")]
    [SerializeField] float wallSlideSpeed = 1.5f;
    bool isWallSliding = false;

    [Header("Wall Jump Settings")]
    [SerializeField] float wallJumpForceX = 6f;
    [SerializeField] float wallJumpForceY = 6f;
    [SerializeField] float wallJumpDuration = 0.2f;
    float wallJumpTimeCounter;
    bool isWallJumping = false;

    [SerializeField] private Transform spawnPoint;
    
    private bool _isKnockbackActive = false;
    private bool isGrounded = true;
    private bool wasGrounded = true;

    public event Action OnJumped;
    public event Action OnLanded;
    public event Action OnHit;
    public event Action OnWallSlide;
    public event Action OnPunch;
    public event Action OnShoot;

    private FadeRemoveBehaviourPlayer removeBehavior;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        touchingDirections = GetComponent<TouchingDirections>();
        animator = GetComponent<Animator>();
        ammoManager = GetComponent<AmmoManager>();
        damagable = GetComponent<Damagable>();
        sr = GetComponent<SpriteRenderer>();
        removeBehavior = animator.GetBehaviour<FadeRemoveBehaviourPlayer>();
    }

    private void OnEnable()
    {
        damagable.OnDamaged += HandleHitReaction;
        damagable.OnDeath += HandleDeath;
        removeBehavior.OnFadeFinish += RespawnAtLocation;
    }

    private void OnDisable()
    {
        damagable.OnDamaged -= HandleHitReaction;
        damagable.OnDeath -= HandleDeath;
        removeBehavior.OnFadeFinish -= RespawnAtLocation;
    }

    public bool CanMove => animator.GetBool(AnimationStrings.canMove);
    public bool CanShoot => animator.GetBool(AnimationStrings.canShoot);
    public bool CanJump => animator.GetBool(AnimationStrings.canJump);

    public float PlayerInput => playerInput; //public getter to tell tutorial movement happened
    public bool IsJumpPressed => isJumpPressed; //public getter to tell tutorial movement happened

    public float CurrentSpeed
    {
        get
        {
            if (IsKnockbackActive) return 0f;

            if (CanMove && !touchingDirections.onWall)
                return speed;
            return 0f;
        }
    }

    public bool IsCrouching
    {
        get { return _isCrouching; }
        set
        {
            _isCrouching = value;
            animator.SetBool(AnimationStrings.isCrouching, _isCrouching);
        }
    }

    public bool FacingRight
    {
        get { return _facingRight; }
        private set
        {
            if (_facingRight != value)
            {
                _facingRight = value;
                transform.Rotate(0f, 180f, 0f);
            }
        }
    }

    public bool IsKnockbackActive
    {
        get { return _isKnockbackActive; }
        set
        {
            _isKnockbackActive = value;
            animator.SetBool(AnimationStrings.isKnockbackActive, value);
        }
    }

    void Update()
    {
        if(wallJumpTimeCounter > 0f)
        {
            wallJumpTimeCounter -= Time.deltaTime;
            if (wallJumpTimeCounter <= 0f)
                isWallJumping = false;
        }

        if(jumpBufferCounter > 0f)
        {
            jumpBufferCounter -= Time.deltaTime;
        }

        if (touchingDirections.OnGround)
        {
            coyoteCounter = coyoteTime; //coyoteTime = 0.15f
        }
        else
        {
            coyoteCounter -= Time.deltaTime;
        }

        if (IsKnockbackActive) return;

        if(!isWallSliding)
            if (playerInput > 0 && !FacingRight)
                FacingRight = true;
            else if (playerInput < 0 && FacingRight)
                FacingRight = false;
    }

    private void FixedUpdate()
    {
        CheckWallSlideState();

        if (jumpBufferCounter > 0f && coyoteCounter > 0 && CanJump && !IsKnockbackActive)
        {
            rb.velocity = new Vector2(rb.velocity.x, 0f);
            rb.AddForce(Vector2.up * jumpImpulse, ForceMode2D.Impulse);

            animator.SetTrigger(AnimationStrings.jump);
            OnJumped?.Invoke();

            jumpBufferCounter = 0f;
            coyoteCounter = 0f;
        }

        if(CanMove && !IsKnockbackActive && !isWallJumping)
        {
            float targetXVelocity = CurrentSpeed * playerInput;
            float targetYVelocity = rb.velocity.y;

            if (isWallSliding)
            {
                targetYVelocity = Mathf.Clamp(rb.velocity.y, -wallSlideSpeed, float.MaxValue);
            }

            rb.velocity = new Vector2(targetXVelocity, targetYVelocity);
        }

        animator.SetFloat("yVelocity", rb.velocity.y);

        if (rb.velocity.y < 0)
        {
            rb.velocity += Vector2.up * Physics2D.gravity.y * fallMultiplier * Time.fixedDeltaTime;
        }
        else if (rb.velocity.y > 0 && !isJumpPressed)
        {
            rb.velocity += Vector2.up * Physics2D.gravity.y * lowJumpMultiplier * Time.fixedDeltaTime;
        }

        HandlePlayerLanding();
    }

    public void Move(InputAction.CallbackContext context)
    {
        playerInput = context.ReadValue<Vector2>().x;
        animator.SetBool(AnimationStrings.isMoving, playerInput != 0);
    }

    public void Jump(InputAction.CallbackContext context)
    {
        if (context.started)  isJumpPressed = true;
        if (context.canceled) isJumpPressed = false;

        if(context.started && !IsKnockbackActive)
        {
            if (isWallSliding)
            {
                isWallJumping = true;
                wallJumpTimeCounter = wallJumpDuration;

                float kickDirection = FacingRight ? -1f : 1f;

                rb.velocity = new Vector2(kickDirection * wallJumpForceX, wallJumpForceY);

                FacingRight = !FacingRight;

                animator.SetTrigger(AnimationStrings.jump);
                OnJumped?.Invoke();

                jumpBufferCounter = 0f;
                coyoteCounter = 0f;
            }else
            {
                jumpBufferCounter = jumpBufferTime;
            }
        }
    }

    public void Attack(InputAction.CallbackContext context)
    {
        if (context.started && CanShoot && !IsKnockbackActive && ammoManager.CurrentAmmo > 0)
        {
            animator.SetTrigger(AnimationStrings.shootAttack);

            ammoManager.Shoot();
            rb.velocity = new Vector2(0, rb.velocity.y);
            OnShoot?.Invoke();
        }
    }

    public void PunchAttack(InputAction.CallbackContext context)
    {
        if (context.started && !IsKnockbackActive) { 
            animator.SetTrigger(AnimationStrings.punch);
            OnPunch?.Invoke();
        }
    }

    public void Crouch(InputAction.CallbackContext context)
    {
        if (IsKnockbackActive) return;

        if (context.performed && touchingDirections.OnGround)
        {
            IsCrouching = true;
            rb.velocity = new Vector2(0, rb.velocity.y);
        }
        else if (context.canceled)
        {
            IsCrouching = false;
        }
    }

    private void HandleHitReaction(int currentHealth, Transform attackerTransform)
    {
        IsKnockbackActive = true;

        animator.SetTrigger(AnimationStrings.hit);
        rb.velocity = Vector2.zero; 

        OnHit?.Invoke();

        if(attackerTransform != null) { 
            float knockbackDirection = (attackerTransform.position.x > transform.position.x) ? -1f : 1f;
            
            Vector2 forceVector = new Vector2(knockbackDirection * knockbackForceX, knockbackForceY);
            rb.AddForce(forceVector, ForceMode2D.Impulse);

            StartCoroutine(KnockbackRecoveryRoutine());
        }
    }

    private IEnumerator KnockbackRecoveryRoutine()
    {
        yield return new WaitForSeconds(knockbackDuration);
        IsKnockbackActive = false;
    }

    private void HandleDeath()
    {
        animator.SetTrigger(AnimationStrings.death);
    }

    //called when the player fades out
    public void RespawnAtLocation()
    {
        transform.position = spawnPoint.position;
        damagable.ResetHealth();
        rb.velocity = Vector2.zero;
        animator.SetTrigger(AnimationStrings.respawn);
        sr.color = new Color(sr.color.r, sr.color.g, sr.color. b, 1.0f);
        IsKnockbackActive = false;
        CameraManager.Instance.RespawnCamera();
    }
    
    public void HandlePlayerLanding()
    {
        isGrounded = touchingDirections.OnGround;

        if(isGrounded && !wasGrounded)
        {
            OnLanded?.Invoke();
        }

        wasGrounded = isGrounded;
    }

    private void CheckWallSlideState()
    {
        if (touchingDirections.onWall && !touchingDirections.OnGround)
        {
            isWallSliding = true;
            OnWallSlide?.Invoke();
        }
        else
        {
            isWallSliding = false;
        }

        animator.SetBool(AnimationStrings.isWallSilding, isWallSliding);
    }
}