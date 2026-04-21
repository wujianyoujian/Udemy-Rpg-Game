using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour {

	// 玩家类，包含玩家的属性和状态机
	public Rigidbody2D rb { get; private set; }
	public Animator anim { get; private set; }

	public PlayerInputSetting inputSetting;
	public StateMachine stateMachine { get; private set; }
	public EntityState idleState { get; private set; }
	public EntityState moveState { get; private set; }
	// 玩家的移动输入值 Vector2，x轴表示水平输入，y轴表示垂直输入
	public Vector2 moveValue { get; private set; }

	[Header("Player Settings")]
	public float moveSpeed = 5f;

	private void Awake() {

		rb = GetComponent<Rigidbody2D>();
		anim = GetComponentInChildren<Animator>();

		stateMachine = new StateMachine();
		inputSetting = new PlayerInputSetting();

		idleState = new Player_IdleState(this, stateMachine, "Idle");
		moveState = new Player_MoveState(this, stateMachine, "Move");
	}

	private void OnEnable() {
		inputSetting.Enable();

		inputSetting.Player.Movement.performed += ctx => moveValue = ctx.ReadValue<Vector2>();
		inputSetting.Player.Movement.canceled += ctx => moveValue = Vector2.zero;
	}

	private void OnDisable() {
		inputSetting.Disable();
	}


	// Start is called before the first frame update
	void Start() {
		stateMachine.Initialize(idleState);
	}

	// Update is called once per frame
	void Update() {
		stateMachine.ActiveUpdate();
	}

	public void SetVelocity(float x, float y) {
		rb.velocity = new Vector2(x, y);
	}

	public void PlayerFilp(float direction) {
		transform.localScale = new Vector3(direction, 1, 0);
	}
}
