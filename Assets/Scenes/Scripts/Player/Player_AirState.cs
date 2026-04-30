using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// 空中状态，包含玩家在空中时的行为逻辑处理
/// </summary>
public class Player_AirState : EntityState {
    public Player_AirState(Player player, StateMachine stateMachine, string stateName) : base(player, stateMachine, stateName) {
    }

    public override void Update() {
        base.Update();
        // 空中不可以随意移动
        if (player.moveDirection.x != 0) {
            player.SetVelocity(player.airDrag * player.moveSpeed * player.moveDirection.x, player.rb.velocity.y);
        }
    }
}
