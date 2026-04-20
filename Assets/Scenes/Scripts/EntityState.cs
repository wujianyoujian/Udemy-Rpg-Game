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
		Debug.Log($"Entering state: {stateName}");
	}

	public virtual void Update() { }

	public virtual void Exit() {
		Debug.Log($"Exiting state: {stateName}");
	}
}