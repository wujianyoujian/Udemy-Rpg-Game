using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_MoveState : Player_GroundState {
    public Player_MoveState(Player player, StateMachine stateMachine, string stateName) : base(player, stateMachine, stateName) {
    }

    public override void Update() {
        base.Update();

        if (player.moveDirection.x == 0) {
            stateMachine.ChangeState(player.idleState);
        }

        player.SetVelocity(player.moveDirection.x * player.moveSpeed, player.rb.velocity.y);

    }
}
