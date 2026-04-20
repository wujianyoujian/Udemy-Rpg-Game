using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimation : MonoBehaviour {

	private Player player;

	void Start() {
		player = GetComponentInParent<Player>();
	}

	// Update is called once per frame
	void Update() {

	}

	private void CheckAttack1ToEnemies() {
 		player.GetAttack1Targets();
	}


	private void DisabledPlayerMoveAndJump() {
		player.SetPlayerCanMoveAndJump(false);
	}

	private void EnablePlayerMoveAndJump() {
		player.SetPlayerCanMoveAndJump(true);
	}


}
