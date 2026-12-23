using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Vase : MonoBehaviour
{
    public GameObject clayPickUpPrefab;
    public Sprite[] damageSprites;
    private int currentSprite = 0;

    [SerializeField] float shakeDuration = 0.15f;
    [SerializeField] float shakeMagnitude = 0.1f;

    Vector3 originalLocalPosition;
    Coroutine shakeCoroutine;

    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private Damagable damagable;

    private void OnEnable()
    {
        if(damagable != null) 
        {
            damagable.OnDamaged += UpdateSprite;
            damagable.OnDeath += PlayDeathAnimation;
        }
    }

    private void OnDisable()
    {
        if (damagable != null)
        {
            damagable.OnDamaged -= UpdateSprite;
            damagable.OnDeath -= PlayDeathAnimation;
        }
    }

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        damagable = GetComponent<Damagable>();
        animator = GetComponent<Animator>();
    }

    private void Start()
    {
        animator.enabled = false;
        originalLocalPosition = transform.localPosition;
    }

    private void UpdateSprite(int currentHealth, Transform attackerTransform)
    {
        
        if(currentSprite >= damageSprites.Length)
            currentSprite = 0;

        if (currentHealth <= 5)
        {
            currentSprite = 3;
        }
        else if (currentHealth <= 10)
        {
            currentSprite = 2;
        }
        else
        {
            currentSprite = 1;
        }

        spriteRenderer.sprite = damageSprites[currentSprite];

        if(shakeCoroutine != null)
        {
            StopCoroutine(shakeCoroutine);
        }
        shakeCoroutine = StartCoroutine(HitShake());
    }
    
    private IEnumerator HitShake()
    {
        float elapsed = 0f;
        
        while(elapsed < shakeDuration)
        {
            Vector2 randomOffset = Random.insideUnitCircle * shakeMagnitude;
            transform.localPosition = originalLocalPosition + new Vector3(randomOffset.x, randomOffset.y, 0f);

            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = originalLocalPosition;
        shakeCoroutine = null;
    }

    private void PlayDeathAnimation()
    {
        animator.enabled = true;
        animator.SetTrigger("break");
    }

    private void SpawnPickUp()
    {
        Instantiate(clayPickUpPrefab, transform.position, Quaternion.identity);
    }
}
