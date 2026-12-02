using UnityEngine;
using System.Collections;
using Unity.Netcode;

public class EnemySpawner : NetworkBehaviour
{
    private Collider col;
    [SerializeField] private NetworkObject[] enemiesToSpawn;
    [SerializeField] private float spawnCooldown = 0.5f;

    [SerializeField] private int maxAmount = 300;
    [SerializeField] private int spawnedAmount = 0;

    void Awake() => col = GetComponent<Collider>();
    public override void OnNetworkSpawn()
    {
        if (!IsServer || enemiesToSpawn.Length == 0)
            return;

        StartCoroutine(SpawnCo());
    }

    IEnumerator SpawnCo()
    {   
        while(spawnedAmount <= maxAmount)
        {
            NetworkObject randomSpawn = enemiesToSpawn[Random.Range(0, enemiesToSpawn.Length)];
            Vector3 randomSpawnPoint = new(
                Random.Range(col.bounds.min.x, col.bounds.max.x),
                col.bounds.center.y,
                Random.Range(col.bounds.min.z, col.bounds.max.z));

            NetworkObject instance = Instantiate(randomSpawn, randomSpawnPoint, Quaternion.identity);
            instance.Spawn(true);
            spawnedAmount++;

            yield return new WaitForSeconds(spawnCooldown);
        }
    }
}