using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 墙面滑动状态
/// </summary>
public class Player_WallSlideState : EntityState {
    public Player_WallSlideState(Player player, StateMachine stateMachine, string stateName) : base(player, stateMachine, stateName) {
    }

    public override void Update() {
        base.Update();

        HandleWallSlide();

        if (player.groundCheck.isGrounded) {
            player.PlayerFlip(-player.facingDirection);
            stateMachine.ChangeState(player.idleState);
        }

        if (!player.wallCheck.isWallCheck) {
            stateMachine.ChangeState(player.fallState);
        }

        if (player.inputSetting.Player.Jump.WasPressedThisFrame()) {
            player.PlayerFlip(-player.facingDirection);
            stateMachine.ChangeState(player.wallJumpState);
        }

    }

    private void HandleWallSlide() {
        if (player.moveDirection.y == -1) {
            player.SetVelocity(player.moveDirection.x, player.rb.velocity.y);
        } else {
            player.SetVelocity(player.moveDirection.x, player.rb.velocity.y * player.wallSlideMultiple);
        }

    }
}
