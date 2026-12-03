using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GoToWaveArea : MonoBehaviour
{
    [SerializeField] private string sceneToLoad = "Stage1";

    private Collider pad;
    private bool loading;

    void Awake() => pad = GetComponent<Collider>();

    void Update()
    {
        NetworkManager network = NetworkManager.Singleton;
        if (loading || network == null || !network.IsServer)
            return;

        if (!AllPlayerOnPad(network))
            return;

        loading = true;
        SceneEventProgressStatus status = network.SceneManager.LoadScene(sceneToLoad, LoadSceneMode.Single);
        
        if (status != SceneEventProgressStatus.Started)
            Debug.LogWarning($"Couldn't load {sceneToLoad}: {status}");
    }

    private bool AllPlayerOnPad(NetworkManager network)
    {
        var clients = network.ConnectedClientsList;
        if (clients.Count == 0)
            return false;

        foreach (NetworkClient client in clients)
        {
            if (client.PlayerObject == null || !IsOnPad(client.PlayerObject.transform.position))
                return false;
        }

        return true;
    }

    private bool IsOnPad(Vector3 position)
    {
        Bounds area = pad.bounds;
        return position.x >= area.min.x &&
            position.x <= area.max.x &&
            position.z >= area.min.z &&
            position.z <= area.max.z;
    }
}