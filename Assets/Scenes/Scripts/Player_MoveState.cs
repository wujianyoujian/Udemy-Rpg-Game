using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_MoveState : EntityState {
	public Player_MoveState(Player player, StateMachine stateMachine, string stateName) : base(player, stateMachine, stateName) {
	}

	public override void Update() {
		base.Update();

		if (player.moveValue.x == 0) {
			stateMachine.ChangeState(player.idleState);
		}

		player.SetVelocity(player.moveValue.x * player.moveSpeed, player.rb.velocity.y);

		if (player.moveValue.x > 0) {
			player.PlayerFilp(1);
		} else {
			player.PlayerFilp(player.moveValue.x < 0 ? -1 : player.transform.localScale.x);
		}
	}
}
