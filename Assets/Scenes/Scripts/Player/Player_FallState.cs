using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_FallState : Player_AirState {
    public Player_FallState(Player player, StateMachine stateMachine, string stateName) : base(player, stateMachine, stateName) {
    }

    public override void Update() {
        base.Update();
        // 假如在地面，进入Idle状态
        if (player.groundCheck.isGrounded) {
            stateMachine.ChangeState(player.idleState);
        }

        if (player.wallCheck.isWallCheck) {
            stateMachine.ChangeState(player.wallSlideState);
        }
    }
}
