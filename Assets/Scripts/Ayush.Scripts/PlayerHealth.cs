using Unity.Netcode;
using UnityEngine;

public class PlayerHealth : NetworkBehaviour
{
    public const int MaxHealth = 100;
    public NetworkVariable<int> Health = new NetworkVariable<int>(MaxHealth);
    public bool IsDead => Health.Value <= 0;
    public bool CanPlay => !IsDead && (RoundManager.Instance == null || RoundManager.Instance.CanPlay);

    [SerializeField] private PlayerHealthBar healthBarPrefab;
    private PlayerHealthBar healthBar;
    private Renderer[] playerRenderers;
    private Collider[] playerColliders;

    private void Awake()
    {
        playerRenderers = GetComponentsInChildren<Renderer>();
        playerColliders = GetComponents<Collider>();
    }

    public override void OnNetworkSpawn()
    {
        Health.OnValueChanged += OnHealthChanged;
        ApplyDeathState();

        // Each client creates a HUD only for their own character.
        if (IsClient && IsOwner && healthBarPrefab != null)
        {
            healthBar = Instantiate(healthBarPrefab);
            healthBar.SetHealth(Health.Value);
        }
    }

    public override void OnNetworkDespawn()
    {
        Health.OnValueChanged -= OnHealthChanged;
        if (healthBar != null)
        {
            healthBar.gameObject.SetActive(false);
            Destroy(healthBar.gameObject);
        }
    }

    public void TakeDamage(int amount)
    {
        if (!IsServer || !CanPlay || amount <= 0) return;

        Health.Value = Mathf.Max(0, Health.Value - amount);
        if (IsDead && RoundManager.Instance != null)
            RoundManager.Instance.PlayerDied(this);
    }

    private void OnHealthChanged(int oldValue, int newValue)
    {
        Debug.Log($"{name} health: {oldValue} -> {newValue}");
        if (healthBar != null) healthBar.SetHealth(newValue);
        ApplyDeathState();

        if (newValue < oldValue && newValue > 0)
        {
            foreach (Renderer playerRenderer in playerRenderers)
                playerRenderer.material.color = Color.red;
            Invoke(nameof(ResetColor), 0.15f);
        }
    }

    private void ResetColor()
    {
        foreach (Renderer playerRenderer in playerRenderers)
            playerRenderer.material.color = Color.white;
    }

    private void ApplyDeathState()
    {
        foreach (Renderer playerRenderer in playerRenderers)
            playerRenderer.enabled = !IsDead;

        foreach (Collider playerCollider in playerColliders)
            playerCollider.enabled = !IsDead;
    }
}
