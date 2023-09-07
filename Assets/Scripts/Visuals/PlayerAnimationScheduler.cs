using Elympics;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimationScheduler : ElympicsMonoBehaviour, IInitializable
{
    [SerializeField]
    private CharacterAnimations animations;
    [SerializeField]
    private PlayerMovement movement;

    public void Initialize()
    {
        movement.OnJump += () =>
        {
            if (Elympics.IsServer)
            {
                ScheduleJump();
            }
        };
    }

    [ElympicsRpc(ElympicsRpcDirection.ServerToPlayers)]
    public void ScheduleJump()
    {
        animations.TriggerJump();
    }

}
