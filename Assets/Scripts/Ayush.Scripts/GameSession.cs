using TMPro;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using UnityEngine;

public class GameSession : MonoBehaviour
{
    [SerializeField] private TempMenu tempMenu;
    [SerializeField] private TMP_Text joinCodeText;
    [SerializeField] private TMP_InputField joinCodeInput;
    [SerializeField] private int maxClients = 3;

    async void Start()
    {
        var options = new InitializationOptions();
        options.SetProfile("player" + Random.Range(0, 100000));
        await UnityServices.InitializeAsync(options);
        await AuthenticationService.Instance.SignInAnonymouslyAsync();
        Debug.Log("Signed in: " + AuthenticationService.Instance.PlayerId);
    }

    public async void HostWithRelay()
    {
        var allocation = await RelayService.Instance.CreateAllocationAsync(maxClients);
        string code = await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);
        joinCodeText.text = "Join code: " + code;
        NetworkManager.Singleton.GetComponent<UnityTransport>()
            .SetRelayServerData(AllocationUtils.ToRelayServerData(allocation, "dtls"));
        tempMenu.StartHost();
    }

    public async void JoinWithRelay()
    {
        var allocation = await RelayService.Instance.JoinAllocationAsync(joinCodeInput.text.Trim());
        NetworkManager.Singleton.GetComponent<UnityTransport>()
            .SetRelayServerData(AllocationUtils.ToRelayServerData(allocation, "dtls"));
        tempMenu.StartClient();
    }
}