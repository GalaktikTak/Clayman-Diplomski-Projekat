/*using System.Collections;
using UnityEngine;

public class SmoothCamera2D : MonoBehaviour
{
    public static SmoothCamera2D Instance { get; private set; }

    [Header("Target Tracking")]
    [Tooltip("Drag the player (Clayman) GameObject here.")]
    [SerializeField] private Transform target;

    [Tooltip("The camera's position relative to the player. Note: Z must be negative (e.g., -10) to see the level!")]
    [SerializeField] private Vector3 offset = new Vector3(0f, 2f, -10f);

    [Header("Horizontal Smoothing")]
    [Tooltip("How smoothly the camera tracks left and right movements.")]
    [SerializeField] private float xSmoothSpeed = 5f;

    [Header("Vertical Smoothing Gears")]
    [Tooltip("Loose tracking while the player is moving upward (prevents jump jitter).")]
    [SerializeField] private float jumpUpSmoothSpeed = 2f;

    [Tooltip("Aggressive tracking while falling so the player can see hazards below.")]
    [SerializeField] private float fallDownSmoothSpeed = 8f;

    [Tooltip("Standard tracking speed when running along flat surfaces.")]
    [SerializeField] private float groundedYSmoothSpeed = 5f;

    [Header("Tracking Transition Speed")]
    [Tooltip("How gently the camera shifts gears between jumping and falling speeds. Lower values mean smoother apexes.")]
    [SerializeField] private float speedShiftAcceleration = 10f;

    private Rigidbody2D targetRb;
    private float currentYSmoothSpeed;
    private float targetYSmoothSpeed;

    private Vector3 shakeOffset = Vector3.zero;

    public void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        if (target != null)
        {
            targetRb = target.GetComponent<Rigidbody2D>();
        }

        // Initialize our tracking speed to standard grounded settings on startup
        currentYSmoothSpeed = groundedYSmoothSpeed;
        targetYSmoothSpeed = groundedYSmoothSpeed;
    }

    private void FixedUpdate()
    {
        if (target == null) return;

        // 1. Calculate the ideal target position including our custom offset
        Vector3 targetPosition = target.position + offset;

        // 2. Select the ideal target tracking speed based on player's physics state
        if (targetRb != null)
        {
            if (targetRb.velocity.y > 0.1f)
            {
                // Ascending: Use loose vertical speed
                targetYSmoothSpeed = jumpUpSmoothSpeed;
            }
            else if (targetRb.velocity.y < -0.1f)
            {
                // Descending: Use tight vertical speed
                targetYSmoothSpeed = fallDownSmoothSpeed;
            }
            else
            {
                // Flat movement or stationary: Use default speed
                targetYSmoothSpeed = groundedYSmoothSpeed;
            }
        }
        else
        {
            targetYSmoothSpeed = groundedYSmoothSpeed;
        }

        // 3. Smoothly blend our active speed toward our target speed over time.
        // This eliminates the harsh mechanical snap right at the apex of a jump!
        currentYSmoothSpeed = Mathf.MoveTowards(
            currentYSmoothSpeed,
            targetYSmoothSpeed,
            speedShiftAcceleration * Time.fixedDeltaTime
        );

        // 4. Smoothly calculate the new camera position along each axis independently
        float newX = Mathf.Lerp(transform.position.x, targetPosition.x, xSmoothSpeed * Time.fixedDeltaTime);
        float newY = Mathf.Lerp(transform.position.y, targetPosition.y, currentYSmoothSpeed * Time.fixedDeltaTime);

        // 5. Apply the final coordinates back to the transform (maintaining the correct target Z depth)
        transform.position = new Vector3(newX, newY, targetPosition.z) + shakeOffset;
    }

    public void Shake(float duration, float magnitude)
    {
        StopAllCoroutines();
        StartCoroutine(ShakeRoutine(duration, magnitude));
    }

    private IEnumerator ShakeRoutine(float duration, float magnitude)
    {
        float elapsed = 0f;
        
        while(elapsed < duration)
        {
            Vector2 randomPoint = Random.insideUnitCircle * magnitude;
            shakeOffset = new Vector3(randomPoint.x, randomPoint.y, 0f);

            elapsed += Time.deltaTime;
            yield return null;
        }

        shakeOffset = Vector3.zero;
        
    }

    /// <summary>
    /// Public helper method allowing you to dynamically assign a new tracking target at runtime
    /// (e.g., if switching characters or managing cutscenes).
    /// </summary>
    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
        if (target != null)
        {
            targetRb = target.GetComponent<Rigidbody2D>();
        }
    }
}*/

using UnityEngine;
using Cinemachine;

public class SmoothCamera2D : MonoBehaviour
{
    public static SmoothCamera2D Instance { get; private set; }

    [SerializeField] private CinemachineVirtualCamera virtualCamera;
    [SerializeField] private CinemachineImpulseSource impulseSource;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        if(impulseSource == null)
        {
            impulseSource = GetComponent<CinemachineImpulseSource>();
        }
    }

    public void Shake(float force = 1f)
    {
        if(impulseSource != null)
        {
            impulseSource.GenerateImpulse(force);
        }
    }

    public void SetTarget(Transform newTarget)
    {
        if(virtualCamera != null)
        {
            virtualCamera.Follow = newTarget;
        }
    }
}