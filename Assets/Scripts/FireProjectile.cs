using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireProjectile : MonoBehaviour
{
    public GameObject projectilePrefab;
    public Transform launchPosition;
    public AmmoManager ammoManager;

    private void Awake()
    {
        ammoManager = GetComponent<AmmoManager>();
    }

    public void Fire()
    {
        // Spawn the projectile inheriting the Player's exact current rotation
        Instantiate(projectilePrefab, launchPosition.position, transform.rotation);
    }
}