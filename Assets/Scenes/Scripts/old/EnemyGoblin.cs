using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyGoblin : Enemy {
	public override void TakeDamage(float? damage) {
		Debug.Log("this is Goblin was take damage");
	}
}
