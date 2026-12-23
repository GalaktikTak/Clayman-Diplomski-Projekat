using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarSpanwer : MonoBehaviour
{
    [SerializeField] GameObject carPrefab;
    public CarSpriteData spriteData;
    public Camera cam;
    private float xOffset = 30f, fixedY = 2.8f;

    private Vector3 SpawnPosition => new Vector3(xOffset + cam.transform.position.x, fixedY, 0f);

    public void SpawnCar()
    {
        GameObject car = Instantiate(carPrefab, SpawnPosition, Quaternion.identity);
        SpriteRenderer sr = car.GetComponent<SpriteRenderer>();
        sr.sprite = spriteData.GetCarSprite();
    }
}
