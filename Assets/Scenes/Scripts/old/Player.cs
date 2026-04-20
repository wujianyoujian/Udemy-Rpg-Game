using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour {

	private Rigidbody2D rb;
	private Animator animator;
	private float inputX;

	// 人物设置
	[Header("Player Move Settings")]
	[SerializeField]
	private float speed = 5f;
	[SerializeField]
	private float jumpForce = 10f;
	[SerializeField]
	private bool canJump = true;
	[SerializeField]
	private bool canMove = true;

	// 攻击设置
	[Header("Attack Setttings")]
	[SerializeField]
	private float attack1Radio = 2f;
	[SerializeField]
	private Transform attackPoint;
	[SerializeField]
	private Collider2D[] attack1Targets;
	[SerializeField]
	private LayerMask EnemyLayerMask;

	// 地面检测
	[Header("Player Ground Check Settings")]
	[SerializeField]
	float distance;
	[SerializeField]
	private LayerMask GroundLayerMask;
	[SerializeField]
	private bool isGrounded;


	// Start is called before the first frame update
	void Start() {
		rb = GetComponent<Rigidbody2D>();
		animator = GetComponentInChildren<Animator>();
	}

	// Update is called once per frame
	void Update() {

		HandleInput();
		HandleAnimtion();
		HandleCollisionCheck();
	}

	// 处理碰撞检测
	private void HandleCollisionCheck() {
		isGrounded = Physics2D.Raycast(transform.position, Vector2.down, distance, GroundLayerMask);
	}

	// 处理动画
	private void HandleAnimtion() {
		if (rb.velocity.x > 0) {
			transform.localScale = new Vector3(1, 1, 1);
		} else if (rb.velocity.x < 0) {
			transform.localScale = new Vector3(-1, 1, 1);
		}

		animator.SetFloat("xVelocity", rb.velocity.x);
		animator.SetFloat("yVelocity", rb.velocity.y);
		animator.SetBool("isGrounded", isGrounded);

	}

	// 处理输入
	private void HandleInput() {
		inputX = Input.GetAxisRaw("Horizontal");
		HandleMoving();

		if (Input.GetKeyDown(KeyCode.Space)) {
			HandleJump();
		}
		if (Input.GetKeyDown(KeyCode.Mouse0)) {
			HandleAttack1();
		}
	}

	// 处理攻击
	private void HandleAttack1() {
		if (isGrounded) {
			animator.SetTrigger("isAttack1");
		}
	}

	// 处理移动
	private void HandleMoving() {
		if (!canMove) {
			rb.velocity = new Vector2(0, rb.velocity.y);
			return;
		}
		rb.velocity = new Vector2(inputX * speed, rb.velocity.y);
	}

	// 处理跳跃
	private void HandleJump() {
		if (!isGrounded || !canJump) {
			return;
		}
		rb.velocity = new Vector2(rb.velocity.x, jumpForce);
	}
	// 设置玩家是否可以移动和跳跃
	public void SetPlayerCanMoveAndJump(bool can) {
		canJump = can;
		canMove = can;
	}

	// 获取攻击范围内的敌人
	public void GetAttack1Targets() {
		attack1Targets = Physics2D.OverlapCircleAll(attackPoint.position, attack1Radio, EnemyLayerMask);

		foreach (Collider2D target in attack1Targets) {
			target.GetComponent<Enemy>().TakeDamage(null);
		}

	}


	// 绘制检测线
	private void OnDrawGizmos() {
		Gizmos.color = Color.red;
		Gizmos.DrawLine(transform.position, transform.position + Vector3.down * distance);

		Gizmos.DrawWireSphere(attackPoint.position, attack1Radio);
	}
}
