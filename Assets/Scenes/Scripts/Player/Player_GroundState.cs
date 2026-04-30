using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 玩家在地面上的状态，包含玩家在地面上时的行为逻辑，例如跳跃
/// </summary>
public class Player_GroundState : EntityState {
    public Player_GroundState(Player player, StateMachine stateMachine, string stateName) : base(player, stateMachine, stateName) {
    }

    public override void Enter() {
        base.Enter();
        player.SetVelocity(0, 0);
    }

    public override void Update() {
        base.Update();

        if (player.rb.velocity.y < 0 && (!player.groundCheck.isGrounded)) {
            stateMachine.ChangeState(player.fallState);
        }

        if (player.inputSetting.Player.Jump.WasPressedThisFrame()) {
            stateMachine.ChangeState(player.jumpState);
        }
    }
}
