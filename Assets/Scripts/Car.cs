using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Car : MonoBehaviour
{

    [SerializeField]
    private float moveSpeed = 10f;
    private Rigidbody2D rb;
    private AudioSource audioSource;
    
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
    }

    private void Start()
    {
        audioSource.Play();
    }


    void FixedUpdate()
    {
        rb.MovePosition(rb.position + Vector2.left * moveSpeed * Time.fixedDeltaTime);
        
    }

    private void OnBecameInvisible()
    {
        Destroy(gameObject);
    }

    
    
}
