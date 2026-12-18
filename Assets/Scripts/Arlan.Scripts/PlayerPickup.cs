using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerPickup : NetworkBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Transform handHoldPoint;
    [SerializeField] private OwnerNetworkAnimator networkAnimator;
    [SerializeField] private float pickupDistance = 15f;
    [SerializeField] private float throwForce = 25f;

    private PickupObject heldObject;
    private PlayerHealth playerHealth;
    private bool holding;
    private bool throwing;
    public Transform HandHoldPoint => handHoldPoint;

    private void Awake()
    {
        playerHealth = GetComponent<PlayerHealth>();
    }

    public override void OnNetworkDespawn()
    {
        if (IsServer && heldObject != null) heldObject.Throw(Vector3.zero);
    }

    private void Update()
    {
        if (!IsSpawned || !IsOwner) return;

        if (!playerHealth.CanPlay)
        {
            holding = false;
            throwing = false;
            return;
        }

        if (Cursor.lockState != CursorLockMode.Locked) return;

        if (Keyboard.current.eKey.wasPressedThisFrame && !holding)
            BeginPickup();

        if (Mouse.current.leftButton.wasPressedThisFrame && holding && !throwing)
        {
            throwing = true;
            networkAnimator.SetTrigger("Throw");
        }
    }

    private void BeginPickup()
    {
        if (!Physics.Raycast(GetAimRay(), out RaycastHit hit, pickupDistance)) return;

        PickupObject item = hit.collider.GetComponentInParent<PickupObject>();
        if (item == null || item.IsHeld) return;

        PickupRpc(item.NetworkObjectId);
    }

    public void Release()
    {
        if (!IsOwner || !throwing) return;

        throwing = false;
        holding = false;

        Ray ray = GetAimRay();
        Vector3 aimPoint = ray.origin + ray.direction * 100f;
        if (Physics.Raycast(ray, out RaycastHit hit, 100f)) aimPoint = hit.point;

        ThrowRpc(aimPoint);
    }

    private Ray GetAimRay()
    {
        Vector3 start = playerCamera.transform.position + playerCamera.transform.forward * 3.5f;
        return new Ray(start, playerCamera.transform.forward);
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
    private void PickupRpc(ulong requestedObjectId)
    {
        if (heldObject != null || !playerHealth.CanPlay) return;
        if (!NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(requestedObjectId, out NetworkObject obj)) return;

        PickupObject item = obj.GetComponent<PickupObject>();
        if (item == null) return;
        if (Vector3.Distance(transform.position, item.transform.position) > pickupDistance + 5f) return;
        if (!item.TryPickup(handHoldPoint)) return;

        heldObject = item;
        PickupResultRpc();
    }

    [Rpc(SendTo.Owner, InvokePermission = RpcInvokePermission.Server)]
    private void PickupResultRpc()
    {
        holding = true;
        networkAnimator.SetTrigger("Pull");
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
    private void ThrowRpc(Vector3 aimPoint)
    {
        if (heldObject == null || !playerHealth.CanPlay) return;

        Vector3 direction = (aimPoint - handHoldPoint.position).normalized;
        heldObject.Throw(direction * throwForce);
        heldObject.ThrowsCount();
        heldObject = null;
    }
}