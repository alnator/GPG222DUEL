using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class PlayerAnimation : NetworkBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private OwnerNetworkAnimator networkAnimator;

    public override void OnNetworkSpawn()
    {
        if (!IsOwner) return;

        foreach (Renderer r in animator.GetComponentsInChildren<Renderer>())
            r.shadowCastingMode = ShadowCastingMode.ShadowsOnly;
    }

    private void Update()
    {
        if (!IsOwner) return;

        Keyboard key = Keyboard.current;
        bool moving = key.wKey.isPressed || key.aKey.isPressed || key.sKey.isPressed || key.dKey.isPressed;
        if (moving)
            animator.SetFloat("Speed", 1f);
        else
            animator.SetFloat("Speed", 0f);

        if (Mouse.current.leftButton.wasPressedThisFrame)
            networkAnimator.SetTrigger("Throw");

    }
}