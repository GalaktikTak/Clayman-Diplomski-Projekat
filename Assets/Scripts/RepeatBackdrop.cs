/*using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RepeatBackdrop : MonoBehaviour
{
    [SerializeField] GameObject backdropPrefab;
    [SerializeField] int repeatCount = 5;
    [SerializeField] private Transform player;
    [SerializeField] private Camera cam;

    private float backdropWidth;
    private float xOffset = 15f;
    private float yOffset = 4.7f;

    void Start()
    {
        SpriteRenderer[] renderers = backdropPrefab.GetComponentsInChildren<SpriteRenderer>();
        Bounds bounds = renderers[0].bounds;
        foreach (SpriteRenderer r in renderers)
            bounds.Encapsulate(r.bounds);
        backdropWidth = bounds.size.x;

        for(int i = 0; i < repeatCount; i++)
        {
            Vector3 pos = new Vector3(transform.position.x + i * backdropWidth + xOffset,
                                      transform.position.y + yOffset,
                                      transform.position.z);
            GameObject backdropInstance = Instantiate(backdropPrefab, pos, Quaternion.identity, transform);

            ParallaxEffect[] parallaxScripts = backdropInstance.GetComponentsInChildren<ParallaxEffect>();
            foreach (ParallaxEffect parallax in parallaxScripts)
            {
                parallax.followTarget = player;
                parallax.cam = cam;
            }
        }
    }

    
}*/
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

    // Tracks spawned backdrops by their index position
    private Dictionary<int, GameObject> activeBackdrops = new Dictionary<int, GameObject>();

    void Start()
    {
        // 1. Calculate the width of the backdrop prefab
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

        // 2. Calculate which chunk index the player is currently standing in
        float relativePlayerX = player.position.x - (transform.position.x + xOffset);
        int currentChunkIndex = Mathf.RoundToInt(relativePlayerX / backdropWidth);

        // 3. Cleanup: Find and Destroy backdrops that are too far away
        List<int> keysToRemove = new List<int>();
        foreach (var kvp in activeBackdrops)
        {
            if (Mathf.Abs(kvp.Key - currentChunkIndex) > viewDistance)
            {
                Destroy(kvp.Value); // Despawn the GameObject
                keysToRemove.Add(kvp.Key);
            }
        }

        // Remove the destroyed backdrops from our tracking dictionary
        foreach (int key in keysToRemove)
        {
            activeBackdrops.Remove(key);
        }

        // 4. Spawn: Create backdrops within the view distance if they don't exist yet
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

        // Hook up the parallax scripts to the newly spawned chunk
        ParallaxEffect[] parallaxScripts = backdropInstance.GetComponentsInChildren<ParallaxEffect>();
        foreach (ParallaxEffect parallax in parallaxScripts)
        {
            parallax.followTarget = player;
            parallax.cam = cam;
        }

        // Add to dictionary so we know it's currently active in the scene
        activeBackdrops.Add(index, backdropInstance);
    }
}