using System.Collections.Generic;
using UnityEngine;

public class RepeatBackdrop : MonoBehaviour
{
    [SerializeField] private GameObject backdropPrefab;
    [SerializeField] private Transform player;
    [SerializeField] private Camera cam;

    [Header("Chunk Loading Settings")]
    [Tooltip("How many backdrop chunks to load on the left and right of the player.")]
    [SerializeField] private int viewDistance = 2;

    private float backdropWidth;
    private float xOffset = 15f;
    private float yOffset = 4.7f;

    
    private Dictionary<int, GameObject> activeBackdrops = new Dictionary<int, GameObject>();

    void Start()
    {
        SpriteRenderer[] renderers = backdropPrefab.GetComponentsInChildren<SpriteRenderer>();
        Bounds bounds = renderers[0].bounds;
        foreach (SpriteRenderer r in renderers)
        {
            bounds.Encapsulate(r.bounds);
        }
        backdropWidth = bounds.size.x;
    }

    void Update()
    {
        if (player == null) return;

        float relativePlayerX = player.position.x - (transform.position.x + xOffset);
        int currentChunkIndex = Mathf.RoundToInt(relativePlayerX / backdropWidth);

        List<int> keysToRemove = new List<int>();
        foreach (var kvp in activeBackdrops)
        {
            if (Mathf.Abs(kvp.Key - currentChunkIndex) > viewDistance)
            {
                Destroy(kvp.Value); 
                keysToRemove.Add(kvp.Key);
            }
        }

        
        foreach (int key in keysToRemove)
        {
            activeBackdrops.Remove(key);
        }

       
        for (int i = currentChunkIndex - viewDistance; i <= currentChunkIndex + viewDistance; i++)
        {
            if (!activeBackdrops.ContainsKey(i))
            {
                SpawnBackdrop(i);
            }
        }
    }

    private void SpawnBackdrop(int index)
    {
        Vector3 pos = new Vector3(transform.position.x + (index * backdropWidth) + xOffset,
                                  transform.position.y + yOffset,
                                  transform.position.z);

        GameObject backdropInstance = Instantiate(backdropPrefab, pos, Quaternion.identity, transform);

       
        ParallaxEffect[] parallaxScripts = backdropInstance.GetComponentsInChildren<ParallaxEffect>();
        foreach (ParallaxEffect parallax in parallaxScripts)
        {
            parallax.followTarget = player;
            parallax.cam = cam;
        }

        
        activeBackdrops.Add(index, backdropInstance);
    }
}
