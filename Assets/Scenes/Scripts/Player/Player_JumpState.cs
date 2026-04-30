using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_JumpState : Player_AirState {
    public Player_JumpState(Player player, StateMachine stateMachine, string stateName) : base(player, stateMachine, stateName) {
    }

    public override void Enter() {
        base.Enter();
        player.SetVelocity(player.rb.velocity.x, player.jumpForce);
    }

    public override void Update() {
        base.Update();
        if (player.rb.velocity.y < 0) {
            stateMachine.ChangeState(player.fallState);
        }
    }
}
