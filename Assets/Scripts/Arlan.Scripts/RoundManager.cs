using System.Collections;
using TMPro;
using Unity.Netcode;
using UnityEngine;

public class RoundManager : NetworkBehaviour
{
    public static RoundManager Instance { get; private set; }

    [SerializeField] private Transform hostSpawnPoint;
    [SerializeField] private Transform clientSpawnPoint;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private float nextRoundDelay = 3f;

    // Only the server changes these values; both players receive the score.
    private readonly NetworkVariable<int> hostWins = new NetworkVariable<int>();
    private readonly NetworkVariable<int> clientWins = new NetworkVariable<int>();
    private readonly NetworkVariable<bool> matchStarted = new NetworkVariable<bool>();
    private readonly NetworkVariable<bool> roundActive = new NetworkVariable<bool>();
    private readonly NetworkVariable<bool> matchFinished = new NetworkVariable<bool>();

    public bool CanPlay => IsSpawned && roundActive.Value;
    public bool MatchFinished => IsSpawned && matchFinished.Value;
    public bool HostWon => hostWins.Value >= 2;

    private void Awake()
    {
        Instance = this;
    }

    public override void OnNetworkSpawn()
    {
        if (scoreText != null) scoreText.transform.parent.gameObject.SetActive(true);
        if (!IsServer) return;
        ResetMatch();
        NetworkManager.OnClientDisconnectCallback += OnPlayerDisconnected;
    }

    public override void OnNetworkDespawn()
    {
        StopAllCoroutines();
        if (IsServer) NetworkManager.OnClientDisconnectCallback -= OnPlayerDisconnected;
        if (scoreText != null) scoreText.transform.parent.gameObject.SetActive(false);
    }

    public override void OnDestroy()
    {
        if (Instance == this) Instance = null;
        base.OnDestroy();
    }

    private void Update()
    {
        if (!IsSpawned) return;

        // Wait until both player objects have been created before starting.
        if (IsServer && !matchStarted.Value && NetworkManager.ConnectedClientsList.Count == 2)
        {
            foreach (NetworkClient client in NetworkManager.ConnectedClientsList)
                if (client.PlayerObject == null) return;

            matchStarted.Value = true;
            StartRound();
        }

        UpdateScoreText();
    }

    public void PlayerDied(PlayerHealth player)
    {
        if (!IsServer || !CanPlay || !player.IsDead) return;

        // Close the round first so another hit cannot award a second point.
        roundActive.Value = false;
        if (player.OwnerClientId == Unity.Netcode.NetworkManager.ServerClientId) clientWins.Value++;
        else hostWins.Value++;

        matchFinished.Value = hostWins.Value >= 2 || clientWins.Value >= 2;
        if (!matchFinished.Value) StartCoroutine(NextRound());
    }

    private IEnumerator NextRound()
    {
        yield return new WaitForSeconds(nextRoundDelay);
        StartRound();
    }

    private void StartRound()
    {
        foreach (ObjectSpawner spawner in FindObjectsByType<ObjectSpawner>(FindObjectsSortMode.None))
            spawner.ResetObjects();

        // New player objects reset health, movement and held items together.
        foreach (NetworkClient client in NetworkManager.ConnectedClientsList)
        {
            Transform spawnPoint = client.ClientId == Unity.Netcode.NetworkManager.ServerClientId
                ? hostSpawnPoint : clientSpawnPoint;

            if (client.PlayerObject != null) client.PlayerObject.Despawn();
            GameObject player = Instantiate(NetworkManager.NetworkConfig.PlayerPrefab,
                spawnPoint.position, spawnPoint.rotation);
            player.GetComponent<NetworkObject>().SpawnAsPlayerObject(client.ClientId);
        }

        roundActive.Value = true;
    }

    private void OnPlayerDisconnected(ulong clientId)
    {
        StopAllCoroutines();
        ResetMatch();
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    public void RequestRematchRpc()
    {
        if (!matchFinished.Value) return;
        ResetMatch();
    }
    private void ResetMatch()
    {
        hostWins.Value = 0;
        clientWins.Value = 0;
        matchStarted.Value = false;
        roundActive.Value = false;
        matchFinished.Value = false;
    }

    private void UpdateScoreText()
    {
        if (scoreText == null) return;

        string score = $"P1 (Host)  {hostWins.Value} : {clientWins.Value}  P2 (Client)";
        string status;
        if (!matchStarted.Value) status = "Waiting for opponent...";
        else if (matchFinished.Value)
            status = hostWins.Value >= 2 ? "Player 1 wins the match!" : "Player 2 wins the match!";
        else if (!roundActive.Value) status = "Next round...";
        else status = $"Round {hostWins.Value + clientWins.Value + 1} / 3";

        scoreText.text = score + "\n" + status;
    }
}
