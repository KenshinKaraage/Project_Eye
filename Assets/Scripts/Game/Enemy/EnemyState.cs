using UnityEngine;
using System;

public class EnemyState : MonoBehaviour
{
    public enum State
    {
        STROLL,
        CHASE,
        NULL,
    }
    public State currentState;
    private Action<State> stateChangeAction;

    private void Start()
    {
        GameManager gameManager = FindAnyObjectByType<GameManager>();
        gameManager.AddGameOver(() => ChangeState(State.NULL));
        gameManager.AddClearAction(() => ChangeState(State.NULL));
    }
    public void ChangeState(State state)
    {
        currentState = state;
        if (stateChangeAction != null) stateChangeAction(currentState);
    }

    public void AddStateChangeAction(Action<State> action)
    {
        stateChangeAction += action;
        action(currentState);
    }
}
