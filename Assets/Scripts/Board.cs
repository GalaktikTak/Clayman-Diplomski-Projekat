using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Board : MonoBehaviour
{
    private Damagable damagable;
    private Animator animator;

    [SerializeField] float shakeDuration = 0.15f;
    [SerializeField] float shakeMagnitude = 0.1f;

    Vector3 originalLocalPosition;
    Coroutine shakeCoroutine;

    private void OnEnable()
    {
        damagable.OnDamaged += Hit;
        damagable.OnDeath += KnockDown;
    }

    private void OnDisable()
    {
        damagable.OnDamaged -= Hit;
        damagable.OnDeath -= KnockDown;
    }

    private void Awake()
    {
        damagable = GetComponent<Damagable>();
        animator = GetComponent<Animator>();
    }

    void Start()
    {
        animator.enabled = false;
        originalLocalPosition = transform.localPosition;
    }

    private void KnockDown()
    {
        animator.enabled = true;
    }

    private void Hit(int currentHealth, Transform attackerTransform)
    {
        if (shakeCoroutine != null)
        {
            StopCoroutine(shakeCoroutine);
        }
        shakeCoroutine = StartCoroutine(HitShake());
    }

    private IEnumerator HitShake()
    {
        float elapsed = 0f;

        while (elapsed < shakeDuration)
        {
            Vector2 randomOffset = UnityEngine.Random.insideUnitCircle * shakeMagnitude;
            transform.localPosition = originalLocalPosition + new Vector3(randomOffset.x, randomOffset.y, 0f);

            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = originalLocalPosition;
        shakeCoroutine = null;
    }


    private void SlamBoard()
    {
        if(SmoothCamera2D.Instance != null)
        {
            SmoothCamera2D.Instance.Shake(0.3f);
        }
    }
}
