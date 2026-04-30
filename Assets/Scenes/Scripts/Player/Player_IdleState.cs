using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_IdleState : Player_GroundState {
    public Player_IdleState(Player player, StateMachine stateMachine, string stateName) : base(player, stateMachine, stateName) {
    }

    public override void Update() {
        base.Update();

        if (player.moveDirection.x != 0) {
            stateMachine.ChangeState(player.moveState);
        }
    }
}
