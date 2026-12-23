using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarSpawnerTrigger : MonoBehaviour
{
    [SerializeField]
    GameObject carSpawner;
    bool activated = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        CarSpanwer spawner = carSpawner.GetComponent<CarSpanwer>();
        if(spawner != null && !activated)
        {
            spawner.SpawnCar();
            activated = true;
        }

        Destroy(gameObject);
    }

    
}
