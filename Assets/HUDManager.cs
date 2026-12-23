using UnityEngine;
using UnityEngine.UI;

public class HUDManager : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Image healthBarFill;
    [SerializeField] private Image[] ammoPips;

    [Header("Target References")]
    [SerializeField] private Damagable playerDamagable;

    private void Awake()
    {
        if (playerDamagable == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerDamagable = player.GetComponent<Damagable>();
            }
        }
    }

    private void OnEnable()
    {
        AmmoManager.OnAmmoChanged += UpdateAmmoUI;

        if (playerDamagable != null)
        {
            playerDamagable.OnDamaged += UpdateHealthUIFromEvent;
        }
    }

    private void OnDisable()
    {
        AmmoManager.OnAmmoChanged -= UpdateAmmoUI;

        if (playerDamagable != null)
        {
            playerDamagable.OnDamaged -= UpdateHealthUIFromEvent;
        }
    }

    private void Start()
    {
        if (playerDamagable == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerDamagable = player.GetComponent<Damagable>();
                if (playerDamagable != null)
                {
                    playerDamagable.OnDamaged -= UpdateHealthUIFromEvent;
                    playerDamagable.OnDamaged += UpdateHealthUIFromEvent;
                }
            }
        }

        UpdateHealthDisplay();

        if (GameManager.Instance != null)
        {
            UpdateAmmoUI(GameManager.Instance.currentAmmo, GameManager.Instance.maxAmmo);
        }
    }

    public void UpdateAmmoUI(int currentAmmo, int maxAmmo)
    {
        for (int i = 0; i < ammoPips.Length; i++)
        {
            if (ammoPips[i] != null)
            {
                ammoPips[i].gameObject.SetActive(i < currentAmmo);
            }
        }
    }

    private void UpdateHealthUIFromEvent(int currentHealth, Transform attacker)
    {
        UpdateHealthDisplay();
    }

    private void UpdateHealthDisplay()
    {
        if (healthBarFill == null) return;

        if (GameManager.Instance != null && GameManager.Instance.maxHealth > 0)
        {
            healthBarFill.fillAmount = (float)GameManager.Instance.currentHealth / GameManager.Instance.maxHealth;
        }
        else if (playerDamagable != null && playerDamagable.maxHealth > 0)
        {
            healthBarFill.fillAmount = (float)playerDamagable.currentHealth / playerDamagable.maxHealth;
        }
    }
}