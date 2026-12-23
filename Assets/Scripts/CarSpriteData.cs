using UnityEngine;

[CreateAssetMenu(fileName ="CarSpriteData", menuName = "Game/CarSpriteData")]
public class CarSpriteData : ScriptableObject
{
    public Sprite[] carSprites;
    public Sprite GetCarSprite()
    {
        return carSprites[Random.Range(0, carSprites.Length)];
    } 

}
