using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    [SerializeField] private Button hostButton;
    [SerializeField] private Button clientButton;

    [SerializeField] private GameObject buttonGroup;

    void Start()
    {
        hostButton.onClick.AddListener(BindHostButton);
        clientButton.onClick.AddListener(BindClientButton);
    }

    private void BindHostButton()
    {
        if (NetworkManager.Singleton.StartHost())
            NetworkManager.Singleton.SceneManager.LoadScene("Base", LoadSceneMode.Single);
    }

    private void BindClientButton()
    {
        NetworkManager.Singleton.StartClient();
    }
}
