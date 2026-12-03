using Unity.Netcode;
using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
    [SerializeField] private NetworkObject playerPrefab;
    [SerializeField] private Transform[] spawnPoints;

    private int nextSpawnIndex;

    void Awake()
    {
        if (NetworkManager.Singleton != null && NetworkManager.Singleton.IsServer)
            NetworkManager.Singleton.SceneManager.OnSceneEvent += OnSceneEvent;
    }

    void OnDestroy()
    {
        if (NetworkManager.Singleton != null && NetworkManager.Singleton.SceneManager != null)
            NetworkManager.Singleton.SceneManager.OnSceneEvent -= OnSceneEvent;
    }

    private void OnSceneEvent(SceneEvent sceneEvent)
    {
        bool loadedThisScene =
            sceneEvent.SceneEventType == SceneEventType.LoadComplete && sceneEvent.SceneName == gameObject.scene.name;

        bool joinedLate = sceneEvent.SceneEventType == SceneEventType.SynchronizeComplete;

        if (loadedThisScene || joinedLate)
            SpawnPlayer(sceneEvent.ClientId);
    }

    private void SpawnPlayer(ulong clientId)
    {
        Transform point = spawnPoints[nextSpawnIndex % spawnPoints.Length];
        nextSpawnIndex++;

        NetworkObject existing = NetworkManager.Singleton.ConnectedClients[clientId].PlayerObject;
        if(existing != null)
        {
            existing.GetComponent<PlayerController>().TeleportRpc(point.position, point.rotation);
            return;
        }

        NetworkObject player = Instantiate(playerPrefab, point.position, point.rotation);
        player.SpawnAsPlayerObject(clientId, destroyWithScene: false);
    }
}