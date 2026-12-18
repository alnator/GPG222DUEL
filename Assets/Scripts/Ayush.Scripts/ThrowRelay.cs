using UnityEngine;

public class ThrowRelay : MonoBehaviour
{
    [SerializeField] private PlayerPickup pickup;

    public void Release()
    {
        pickup.Release();
    }
}