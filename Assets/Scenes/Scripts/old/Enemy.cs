using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour {
	// Start is called before the first frame update

	private SpriteRenderer sr;
	[SerializeField]
	private float timer;
	[SerializeField]
	private float takeDamageDuration;
	private float lastTakeDamageTime;

	[Header("Enemy Settings")]
	[SerializeField]
	private float moveSpeed;
	[SerializeField]
	private float takeDamage;

	void Start() {
		sr = GetComponent<SpriteRenderer>();

	}

	// Update is called once per frame
	void Update() {
		//if (timer > 0) {
		//	timer = timer - Time.deltaTime;
		//	if (timer <= 0) {
		//		TurnWhite();
		//		timer = 0;
		//	}
		//}

		if (Time.time >= (lastTakeDamageTime + takeDamageDuration)){
			TurnWhite();
		}

	}

	public virtual void TakeDamage(float? damage) {
		// 处理敌人受到伤害的逻辑
		Debug.Log(this.name + "take" + damage + " damage!");
		TurnRed();
		//timer = takeDamageDuration;

		//Invoke(nameof(TurnWhite), 0.2f); // 0.2秒后调用TurnWhite方法
		lastTakeDamageTime = Time.time;
	}

	public void TurnWhite() {
		// 处理敌人变红的逻辑
		sr.color = Color.white;
	}


	public void TurnRed() {
		// 处理敌人变红的逻辑
		sr.color = Color.red;
	}
}
