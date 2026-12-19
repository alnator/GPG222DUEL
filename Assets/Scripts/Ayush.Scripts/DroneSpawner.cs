using Unity.Netcode;
using UnityEngine;

public class DroneSpawner : MonoBehaviour
{
    [SerializeField] private GameObject dronePrefab;
    [SerializeField] private Vector2 arenaSize = new Vector2(16f, 16f);
    [SerializeField] private float flyHeight = 12f;
    [SerializeField] private float spawnDistance = 60f;
    [SerializeField] private float delay = 8f;
    [SerializeField] private int maxOrbs = 8;

    private float timer;

    private void Update()
    {
        if (NetworkManager.Singleton == null || !NetworkManager.Singleton.IsServer) return;

        timer += Time.deltaTime;
        if (timer < delay) return;
        timer = 0f;

        if (FindObjectsByType<PickupObject>(FindObjectsSortMode.None).Length >= maxOrbs) return;

        Vector3 drop = transform.position + new Vector3(
            Random.Range(-arenaSize.x / 2f, arenaSize.x / 2f),
            flyHeight,
            Random.Range(-arenaSize.y / 2f, arenaSize.y / 2f));

        float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
        Vector3 direction = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));

        GameObject drone = Instantiate(dronePrefab, drop - direction * spawnDistance, Quaternion.LookRotation(direction));
        drone.GetComponent<SupplyDrone>().Setup(drop + direction * spawnDistance, drop);
        drone.GetComponent<NetworkObject>().Spawn(true);
    }
}