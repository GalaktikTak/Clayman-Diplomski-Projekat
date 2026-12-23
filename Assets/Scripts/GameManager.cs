using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Persistent Player Stats")]
    public int currentHealth = 100;
    public int maxHealth = 100;
    public int currentAmmo = 0;
    public int maxAmmo = 5;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void UpdateHealth(int newHealth, int newMaxHealth)
    {
        currentHealth = newHealth;
        maxHealth = newMaxHealth;
    }

    public void UpdateAmmo(int newAmmo, int newMaxAmmo)
    {
        currentAmmo = newAmmo;
        maxAmmo = newMaxAmmo;
    }
}