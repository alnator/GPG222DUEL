using Unity.Netcode;
using UnityEngine;

public class MatchEndMenu : MonoBehaviour
{
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject losePanel;
    [SerializeField] private GameObject mainMenu;

    private bool shown;

    private void Start()
    {
        winPanel.SetActive(false);
        losePanel.SetActive(false);
        NetworkManager.Singleton.OnClientStopped += OnStopped;
    }

    private void OnDestroy()
    {
        if (NetworkManager.Singleton != null)
            NetworkManager.Singleton.OnClientStopped -= OnStopped;
    }

    private void Update()
    {
        bool finished = RoundManager.Instance != null && RoundManager.Instance.MatchFinished;
        if (finished == shown) return;
        shown = finished;

        if (finished)
        {
            bool won = RoundManager.Instance.HostWon == NetworkManager.Singleton.IsHost;
            winPanel.SetActive(won);
            losePanel.SetActive(!won);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            winPanel.SetActive(false);
            losePanel.SetActive(false);
        }
    }

    public void Rematch()
    {
        RoundManager.Instance.RequestRematchRpc();
    }

    public void QuitToMenu()
    {
        NetworkManager.Singleton.Shutdown();
    }

    private void OnStopped(bool wasHost)
    {
        shown = false;
        winPanel.SetActive(false);
        losePanel.SetActive(false);
        mainMenu.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}