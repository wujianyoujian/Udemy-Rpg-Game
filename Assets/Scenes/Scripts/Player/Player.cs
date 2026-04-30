using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour {
    // 玩家类，包含玩家的属性和状态机
    public Rigidbody2D rb { get; private set; }
    public Animator anim { get; private set; }

    public PlayerInputSetting inputSetting { get; private set; }

    // 玩家状态机，管理玩家的不同状态，例如Idle、Move、Jump等
    public StateMachine stateMachine { get; private set; }

    // 玩家状态，例如Idle和Move状态
    public EntityState idleState { get; private set; }
    public EntityState moveState { get; private set; }
    public EntityState jumpState { get; private set; }
    public EntityState fallState { get; private set; }
    public EntityState wallSlideState { get; private set; }
    public EntityState wallJumpState { get; private set; }

    public EntityState dashState { get; private set; }


    // 检测类
    public GroundsLayerCheck groundCheck { get; private set; }
    public WallLayerCheck wallCheck { get; private set; }


    // 玩家的移动输入值 Vector2，x轴表示水平输入，y轴表示垂直输入
    public Vector2 moveDirection { get; private set; }

    [Header("Player Settings")]
    // 移动速度
    public float moveSpeed = 5f;
    // 跳跃力度
    public float jumpForce = 10f;
    // 移动空气阻力
    [Range(0f, 1f)] public float airDrag = 0.5f;
    // 玩家滑动墙面的系数
    [Range(0f, 1f)] public float wallSlideMultiple = 0.5f;
    // 墙面跳跃速度
    public Vector2 wallJumpSpeed = new Vector2(4f, 6f);
    // 冲刺速度
    public float dashSpeed = 20f;
    // 冲刺时间
    public float dashDuration = 2f;

    // 玩家面朝的方向，1表示向右，-1表示向左
    public int facingDirection { get; private set; } = 1;

    private void Awake() {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponentInChildren<Animator>();

        stateMachine = new StateMachine();
        inputSetting = new PlayerInputSetting();

        groundCheck = GetComponent<GroundsLayerCheck>();
        wallCheck = GetComponent<WallLayerCheck>();

        idleState = new Player_IdleState(this, stateMachine, "Idle");
        moveState = new Player_MoveState(this, stateMachine, "Move");
        jumpState = new Player_JumpState(this, stateMachine, "Jump/Fall");
        fallState = new Player_FallState(this, stateMachine, "Jump/Fall");
        wallSlideState = new Player_WallSlideState(this, stateMachine, "WallSlide");
        wallJumpState = new Player_WallJumpState(this, stateMachine, "Jump/Fall");
        dashState = new Player_DashState(this, stateMachine, "Dash");
    }

    private void OnEnable() {
        inputSetting.Enable();

        // 监听玩家的移动输入，当玩家按下移动键时，更新moveValue的值；当玩家松开移动键时，将moveValue重置为零
        inputSetting.Player.Movement.performed += ctx => moveDirection = ctx.ReadValue<Vector2>();
        inputSetting.Player.Movement.canceled += ctx => moveDirection = Vector2.zero;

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

    public void PlayerFlip(int direction) {
        transform.localScale = new Vector3(direction, 1, 1);
        facingDirection = direction;
    }
}
