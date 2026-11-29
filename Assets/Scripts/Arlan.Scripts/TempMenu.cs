using Unity.Netcode;
using UnityEngine;


public class TempMenu : NetworkBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Transform hostSpawnPoint;
    [SerializeField] private Transform clientSpawnPoint;
    public void StartClient()
    {
        NetworkManager.Singleton.NetworkConfig.ConnectionApproval = true;
        if (NetworkManager.Singleton.StartClient() && panel != null)
            panel.SetActive(false);
        
    }
    public void StartHost()
    {
        NetworkManager.Singleton.ConnectionApprovalCallback = ApproveConnection;
        NetworkManager.Singleton.NetworkConfig.ConnectionApproval = true;
        if (NetworkManager.Singleton.StartHost() && panel != null)
            panel.SetActive(false);
    }
    public void QuitGame()
    {
        Application.Quit();
    }
    void ApproveConnection(NetworkManager.ConnectionApprovalRequest request, NetworkManager.ConnectionApprovalResponse response)
    {
        // A duel only has room for the host and one opponent.
        response.Approved = NetworkManager.Singleton.ConnectedClientsIds.Count < 2;
        if (!response.Approved)
        {
            response.Reason = "The duel already has two players.";
            return;
        }
        response.CreatePlayerObject = true;
        Transform spawnPoint = request.ClientNetworkId == NetworkManager.ServerClientId
            ? hostSpawnPoint : clientSpawnPoint;
        if (spawnPoint != null)
        {
            response.Position = spawnPoint.position;
            response.Rotation = spawnPoint.rotation;
        }
        Debug.Log($"Client ID: {request.ClientNetworkId}, spawn: {response.Position}");
    }
}
