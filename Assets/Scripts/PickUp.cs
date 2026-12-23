using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.Events;

public enum PickUpType
{
    Ammo,
    Card
}
public class PickUp : MonoBehaviour
{
    public PickUpType type;
    public int pickUpValue = 5;
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        switch (type)
        {
            case PickUpType.Ammo:
                AmmoEvents.OnPickUpEvent?.Invoke(pickUpValue);
                break;
            case PickUpType.Card:
                CardEvents.OnPickUpEvent?.Invoke();
                break;
        }
        
        Destroy(gameObject);
    }
}
