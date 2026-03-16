using UnityEngine;
using System;

public class GameManager : MonoBehaviour
{
    public bool IsGameOver { get; private set; }
    public bool IsClear { get; private set; }

    private Action gameoverAction;
    private Action clearAction;

    private void Start()
    {
        IsGameOver = false;
        IsClear = false;
    }

    public void GameOver()
    {
        IsGameOver = true;
        PlayerInputMapSwitch playerInputMapSwitch = FindAnyObjectByType<PlayerInputMapSwitch>();
        if (playerInputMapSwitch != null)
        {
            playerInputMapSwitch.SwitchToUI();
        }

        Debug.Log("gameover");
        if (gameoverAction != null) gameoverAction();
    }

    public void Clear()
    {
        IsClear = true;
        PlayerInputMapSwitch playerInputMapSwitch = FindAnyObjectByType<PlayerInputMapSwitch>();
        if (playerInputMapSwitch != null)
        {
            playerInputMapSwitch.SwitchToUI();
        }

        Debug.Log("clear");

        if (clearAction != null) clearAction();
    }

    public void AddGameOver(Action action)
    {
        gameoverAction += action;
    }

    public void AddClearAction(Action action)
    {
        clearAction += action;
    }
}
