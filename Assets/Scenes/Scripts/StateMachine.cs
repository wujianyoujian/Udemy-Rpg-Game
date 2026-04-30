using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 管理状态的类，负责切换状态和维护当前状态
/// </summary>
public class StateMachine {

    public EntityState currentState { get; private set; }


    public void Initialize(EntityState startState) {
        currentState = startState;
        currentState.Enter();
    }

    public void ChangeState(EntityState newState) {
        currentState.Exit();
        currentState = newState;
        currentState.Enter();
    }

    public void ActiveUpdate() {
        currentState.Update();
    }

}
