using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerEffectsController : MonoBehaviour
{
    [SerializeField] private PlayerController pc;
    [SerializeField] private ParticleSystem dust;
    [SerializeField] private ParticleSystem wallDust;
    [SerializeField] private SpriteRenderer spriteRenderer;

    [SerializeField] private int totalFlashCount = 4;
    [SerializeField] private float flashInterval = 0.05f;

    private Coroutine flashCoroutine;
    private WaitForSeconds flashWait;

    private void Awake()
    {
        flashWait = new WaitForSeconds(flashInterval);

        if (pc == null) pc = GetComponent<PlayerController>();
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnEnable()
    {
        if (pc != null)
        {
            pc.OnJumped += PlayDustParticles;
            pc.OnLanded += PlayDustParticles;
            pc.OnWallSlide += PlayWallDustParticles;
            pc.OnHit += StartHitFlash;
        }   
    }

    private void OnDisable()
    {
        if(pc != null)
        {
            pc.OnJumped -= PlayDustParticles;
            pc.OnLanded -= PlayDustParticles;
            pc.OnWallSlide -= PlayWallDustParticles;
            pc.OnHit -= StartHitFlash;
        }    
    }

    private void PlayDustParticles()
    {
        if(dust != null)
        {
            if (dust.isPlaying)
            {
                dust.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            }

            dust.Play();
        }
    }

    private void PlayWallDustParticles()
    {
        wallDust.Play();
    }

     private void StartHitFlash()
    {
        if(flashCoroutine != null)
        {
            StopCoroutine(flashCoroutine);
            spriteRenderer.enabled = true;
        }

        flashCoroutine = StartCoroutine(HitFlashSequence());
    }

    private IEnumerator HitFlashSequence()
    {
        for(int i = 0; i < totalFlashCount; i++)
        {
            spriteRenderer.enabled = false;
            yield return flashWait;

            spriteRenderer.enabled = true;
            yield return flashWait;
        }

        spriteRenderer.enabled = true;
        flashCoroutine = null;

    }
}

