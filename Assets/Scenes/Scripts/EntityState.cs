using UnityEngine;


/// <summary>
///	实体状态的基类，定义了状态的基本结构和方法，具体状态可以继承这个类并实现自己的逻辑
/// </summary>
public abstract class EntityState {
    protected StateMachine stateMachine;
    protected string stateName;
    protected Player player;

    public EntityState(Player player, StateMachine stateMachine, string stateName) {
        this.player = player;
        this.stateMachine = stateMachine;
        this.stateName = stateName;
    }

    public virtual void Enter() {
        player.anim.SetBool(stateName, true);
    }

    public virtual void Update() {
        Debug.Log(stateName);
        if (player.moveDirection.x > 0) {
            player.PlayerFlip(1);
        } else {
            player.PlayerFlip(player.moveDirection.x < 0 ? -1 : (int)player.transform.localScale.x);
        }

        if (player.inputSetting.Player.Dash.WasPressedThisFrame()) {
            stateMachine.ChangeState(player.dashState);
        }

        player.anim.SetFloat("yVelocity", player.rb.velocity.y);
    }

    public virtual void Exit() {
        player.anim.SetBool(stateName, false);
    }
}
