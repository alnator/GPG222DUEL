using Unity.Netcode;
using UnityEngine;

public class SupplyDrone : NetworkBehaviour
{
    [SerializeField] private Transform[] rotors;
    [SerializeField] private GameObject beam;
    [SerializeField] private Transform dropPoint;
    [SerializeField] private GameObject orbPrefab;
    [SerializeField] private float speed = 8f;
    [SerializeField] private float rotorSpeed = 1500f;
    [SerializeField] private float beamDistance = 15f;

    private readonly NetworkVariable<bool> beamOn = new NetworkVariable<bool>();
    private Vector3 endPoint;
    private Vector3 dropSpot;
    private bool dropped;

    public void Setup(Vector3 end, Vector3 drop)
    {
        endPoint = end;
        dropSpot = drop;
    }

    private void Update()
    {
        foreach (Transform rotor in rotors)
            rotor.Rotate(0f, rotorSpeed * Time.deltaTime, 0f);

        beam.SetActive(beamOn.Value);

        if (!IsServer || !IsSpawned) return;

        transform.position = Vector3.MoveTowards(transform.position, endPoint, speed * Time.deltaTime);

        Vector3 flat = transform.position - dropSpot;
        flat.y = 0f;

        if (!dropped)
        {
            beamOn.Value = flat.magnitude < beamDistance;

            if (flat.magnitude < 0.5f)
            {
                dropped = true;
                beamOn.Value = false;
                GameObject orb = Instantiate(orbPrefab, dropPoint.position, Quaternion.identity);
                orb.GetComponent<NetworkObject>().Spawn(true);
            }
        }

        if (transform.position == endPoint)
            NetworkObject.Despawn();
    }
}