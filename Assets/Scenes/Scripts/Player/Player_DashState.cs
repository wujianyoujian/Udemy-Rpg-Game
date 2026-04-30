using System.Collections;
using System.Collections.Generic;
using UnityEditor.Callbacks;
using UnityEngine;

public class Player_DashState : EntityState {

    private float currentTime;
    private int currentFace;
    private float originGravityScale;

    public Player_DashState(Player player, StateMachine stateMachine, string stateName) : base(player, stateMachine, stateName) {
    }

    public override void Enter() {
        base.Enter();
        currentTime = player.dashDuration;
        originGravityScale = player.rb.gravityScale;

        player.rb.gravityScale = 0;

        // 确定当前冲刺方向
        if (player.wallCheck.isWallCheck) {
            currentFace = -player.facingDirection;
            player.PlayerFlip(currentFace);
        } else {
            currentFace = player.facingDirection;
        }
    }

    public override void Update() {
        base.Update();
        if (currentTime > 0) {
            currentTime -= Time.deltaTime;
            player.SetVelocity(currentFace * player.dashSpeed, 0);
        }

        if (player.wallCheck.isWallCheck) {
            stateMachine.ChangeState(player.fallState);
        }

        if (currentTime <= 0) {
            if (player.groundCheck.isGrounded) {
                stateMachine.ChangeState(player.idleState);
            }
            stateMachine.ChangeState(player.fallState);
        }
    }

    public override void Exit() {
        base.Exit();
        player.SetVelocity(0, 0);
        player.rb.gravityScale = originGravityScale;
    }

}
