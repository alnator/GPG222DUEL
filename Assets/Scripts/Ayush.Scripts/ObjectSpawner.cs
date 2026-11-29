using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class ObjectSpawner : NetworkBehaviour
{
    [SerializeField] private GameObject objectPrefab;
    [SerializeField] private int count = 5;
    [SerializeField] private Vector2 areaSize = new Vector2(20, 20);
    private readonly List<NetworkObject> spawnedObjects = new List<NetworkObject>();

    public override void OnNetworkSpawn()
    {
        ResetObjects();
    }

    public void ResetObjects()
    {
        if (!IsServer) return;

        foreach (NetworkObject spawnedObject in spawnedObjects)
            if (spawnedObject != null && spawnedObject.IsSpawned)
                spawnedObject.Despawn();

        spawnedObjects.Clear();

        for (int i = 0; i < count; i++)
        {
            Vector3 offset = new Vector3(
                Random.Range(-areaSize.x / 2, areaSize.x / 2),
                1f,
                Random.Range(-areaSize.y / 2, areaSize.y / 2));

            GameObject obj = Instantiate(objectPrefab, transform.position + offset, Quaternion.identity);
            NetworkObject networkObject = obj.GetComponent<NetworkObject>();
            networkObject.Spawn();
            spawnedObjects.Add(networkObject);
        }
    }
}
