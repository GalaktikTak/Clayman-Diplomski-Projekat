using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AmmoManager : MonoBehaviour
{
    [Header("Ammo Settings")]
    [SerializeField] private int maxAmmo = 5;

    public int CurrentAmmo { get; private set; }
    public int MaxAmmo => maxAmmo; 

    public static event Action<int, int> OnAmmoChanged;

    void Start()
    {
        if (GameManager.Instance != null)
        {
            maxAmmo = GameManager.Instance.maxAmmo;
            CurrentAmmo = GameManager.Instance.currentAmmo;
        }
        else
        {
            CurrentAmmo = 0;
        }

        OnAmmoChanged?.Invoke(CurrentAmmo, maxAmmo);
    }

    private void OnEnable()
    {
        AmmoEvents.OnPickUpEvent += Reload;
    }

    private void OnDisable()
    {
        AmmoEvents.OnPickUpEvent -= Reload;
    }

    public void Shoot()
    {
        if (CurrentAmmo > 0)
        {
            CurrentAmmo--;

            OnAmmoChanged?.Invoke(CurrentAmmo, maxAmmo);
            if (GameManager.Instance != null)
            {
                GameManager.Instance.UpdateAmmo(CurrentAmmo, maxAmmo);
            }
        }
        else
        {
            Debug.Log("No Ammo.");
        }
    }

    public void Reload(int ammoValue)
    {
        CurrentAmmo = Mathf.Min(CurrentAmmo + ammoValue, MaxAmmo);

        OnAmmoChanged?.Invoke(CurrentAmmo, maxAmmo);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.UpdateAmmo(CurrentAmmo, maxAmmo);
        }
    }
}