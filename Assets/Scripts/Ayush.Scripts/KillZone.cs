using Unity.Netcode;
using UnityEngine;

public class KillZone : MonoBehaviour
{
    private void Update()
    {
        if (NetworkManager.Singleton == null || !NetworkManager.Singleton.IsServer) return;

        foreach (NetworkClient client in NetworkManager.Singleton.ConnectedClientsList)
        {
            if (client.PlayerObject == null) continue;

            if (client.PlayerObject.transform.position.y < transform.position.y)
                client.PlayerObject.GetComponent<PlayerHealth>().TakeDamage(PlayerHealth.MaxHealth);
        }
    }
}