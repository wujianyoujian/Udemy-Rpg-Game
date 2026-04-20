using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour {

	public Rigidbody2D rb;
	public PlayerInputSetting inputSetting;
	public StateMachine stateMachine { get; private set; }
	public EntityState idleState { get; private set; }
	public EntityState moveState { get; private set; }
	public Vector2 moveValue { get; private set; }

	private void Awake() {
		stateMachine = new StateMachine();
		inputSetting = new PlayerInputSetting();

		idleState = new Player_IdleState(this, stateMachine, "Idle State");
		moveState = new Player_MoveState(this, stateMachine, "Move_State");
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
		stateMachine.currentState.Update();
	}
}
