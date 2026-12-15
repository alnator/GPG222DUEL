using Unity.Netcode;
using UnityEngine;

public class PlayerHealth : NetworkBehaviour
{
    public NetworkVariable<int> Health = new NetworkVariable<int>(100);
    public bool IsDead => Health.Value <= 0;
    public bool CanPlay => !IsDead && (RoundManager.Instance == null || RoundManager.Instance.CanPlay);

    private Renderer[] playerRenderers;
    private Collider[] playerColliders;
    private Color[] originalColors;
    private Animator animator;

    private void Awake()
    {
        playerRenderers = GetComponentsInChildren<Renderer>();
        playerColliders = GetComponents<Collider>();
        animator = GetComponentInChildren<Animator>();

        originalColors = new Color[playerRenderers.Length];
        for (int i = 0; i < playerRenderers.Length; i++)
            originalColors[i] = playerRenderers[i].material.color;
    }

    public override void OnNetworkSpawn()
    {
        Health.OnValueChanged += OnHealthChanged;
        ApplyDeathState();
    }

    public override void OnNetworkDespawn()
    {
        Health.OnValueChanged -= OnHealthChanged;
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
        for (int i = 0; i < playerRenderers.Length; i++)
            playerRenderers[i].material.color = originalColors[i];
    }

    private void ApplyDeathState()
    {
        foreach (Collider playerCollider in playerColliders)
            playerCollider.enabled = !IsDead;

        if (animator != null) animator.SetBool("IsDead", IsDead);
    }
}