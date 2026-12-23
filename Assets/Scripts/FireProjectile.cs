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
        Instantiate(projectilePrefab, launchPosition.position, transform.rotation);
    }
}
