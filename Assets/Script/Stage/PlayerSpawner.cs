using Unity.Netcode;
using Unity.VisualScripting;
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
        if (NetworkManager.Singleton.ConnectedClients[clientId].PlayerObject != null)
            return;

        Transform point = spawnPoints[nextSpawnIndex % spawnPoints.Length];
        nextSpawnIndex++;

        NetworkObject player = Instantiate(playerPrefab, point.position, point.rotation);
        player.SpawnAsPlayerObject(clientId, destroyWithScene: true);
    }
}