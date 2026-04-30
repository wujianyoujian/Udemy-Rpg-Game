using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_WallJumpState : EntityState {
    public Player_WallJumpState(Player player, StateMachine stateMachine, string stateName) : base(player, stateMachine, stateName) {
    }

    public override void Enter() {
        base.Enter();

        player.SetVelocity(player.facingDirection * player.wallJumpSpeed.x, player.wallJumpSpeed.y);
    }

    public override void Update() {
        base.Update();

        if (player.rb.velocity.y < 0) {
            stateMachine.ChangeState(player.fallState);
        }

        if (player.groundCheck.isGrounded) {
            stateMachine.ChangeState(player.idleState);
        }

    }

}
