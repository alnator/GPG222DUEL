using Unity.Netcode;
using UnityEngine;

public class PickupObject : NetworkBehaviour
{
    [SerializeField] private int damage = 10;
    [SerializeField] private float pullSpeed = 12f;
    [SerializeField] private int maxThrows = 3;

    private readonly NetworkVariable<ulong> holderId = new NetworkVariable<ulong>();
    private readonly NetworkVariable<bool> isHeld = new NetworkVariable<bool>();
    public bool IsHeld => isHeld.Value;

    private Rigidbody rb;
    private Collider objectCollider;
    private Transform holdPoint;
    private int amountThrows;
    private PlayerHealth thrower;
    private bool canDamage;

    private Transform localHand;
    private Vector3 localPosition;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        objectCollider = GetComponent<Collider>();
    }

    public override void OnNetworkSpawn()
    {
        isHeld.OnValueChanged += OnHeldChanged;
        ApplyHeldState(isHeld.Value);
    }

    public override void OnNetworkDespawn()
    {
        isHeld.OnValueChanged -= OnHeldChanged;
    }

    private void OnHeldChanged(bool previous, bool current)
    {
        ApplyHeldState(current);
        if (!current) localHand = null;
    }

    private void ApplyHeldState(bool held)
    {
        rb.isKinematic = !IsServer || held;
        objectCollider.enabled = !held;
    }

    public bool TryPickup(Transform point)
    {
        if (!IsServer || isHeld.Value || point == null) return false;
        CancelInvoke(nameof(DespawnSelf));
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        holdPoint = point;
        holderId.Value = point.GetComponentInParent<NetworkObject>().NetworkObjectId;
        isHeld.Value = true;
        ApplyHeldState(true);
        return true;
    }

    private void FixedUpdate()
    {
        if (!IsServer || !isHeld.Value || holdPoint == null) return;
        rb.MovePosition(Vector3.MoveTowards(rb.position, holdPoint.position, pullSpeed * Time.fixedDeltaTime));
    }

    private void LateUpdate()
    {
        if (IsServer || !isHeld.Value) return;

        if (localHand == null)
        {
            if (!NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(holderId.Value, out NetworkObject holder)) return;
            localHand = holder.GetComponent<PlayerPickup>().HandHoldPoint;
            localPosition = transform.position;
        }

        localPosition = Vector3.MoveTowards(localPosition, localHand.position, pullSpeed * Time.deltaTime);
        transform.position = localPosition;
    }

    public void Throw(Vector3 impulse)
    {
        if (!IsServer || !isHeld.Value) return;

        thrower = holdPoint != null ? holdPoint.GetComponentInParent<PlayerHealth>() : null;
        canDamage = thrower != null;
        holdPoint = null;
        isHeld.Value = false;
        ApplyHeldState(false);

        if (thrower != null)
        {
            foreach (Collider c in thrower.GetComponents<Collider>())
                Physics.IgnoreCollision(objectCollider, c, true);
            Invoke(nameof(StopIgnoringThrower), 0.3f);
        }

        rb.AddForce(impulse, ForceMode.Impulse);
        Invoke(nameof(DespawnSelf), 3f);
    }

    private void DespawnSelf()
    {
        if (IsServer && IsSpawned) NetworkObject.Despawn();
    }

    private void StopIgnoringThrower()
    {
        if (thrower == null) return;
        foreach (Collider c in thrower.GetComponents<Collider>())
            Physics.IgnoreCollision(objectCollider, c, false);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!IsServer || !canDamage) return;

        PlayerHealth target = collision.collider.GetComponentInParent<PlayerHealth>();
        if (target != null && target == thrower) return;

        canDamage = false;
        if (target != null) target.TakeDamage(damage);
    }

    public void ThrowsCount()
    {
        amountThrows++;
        if (amountThrows >= maxThrows) NetworkObject.Despawn();
    }
}