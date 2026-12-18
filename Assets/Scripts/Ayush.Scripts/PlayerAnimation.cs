using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAnimation : NetworkBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private FirstPersonMovement movement;

    private void Update()
    {
        if (!IsOwner) return;

        Keyboard key = Keyboard.current;
        bool moving = key.wKey.isPressed || key.aKey.isPressed || key.sKey.isPressed || key.dKey.isPressed;

        if (moving)
            animator.SetFloat("Speed", 1f);
        else
            animator.SetFloat("Speed", 0f);

        bool grounded = Physics.Raycast(transform.position, Vector3.down, 1.5f, ~0, QueryTriggerInteraction.Ignore);
        animator.SetBool("IsGrounded", grounded);
        animator.SetBool("IsClimbing", movement.IsClimbing);
    }
}