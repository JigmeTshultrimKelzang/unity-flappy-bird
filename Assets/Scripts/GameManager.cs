using System;
using Unity.Localization;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class GameManager : MonoBehaviour
{

    public static GameManager Instance { get; private set; }
    public event EventHandler OnGameStarted;
    private bool gameRunning = false;
    private int tries = 0;

    private void Awake()
    {
        Instance = this;
    }

    public void EndGame()
    {
        gameRunning = false;
        tries++;
    }

    public void StartGame()
    {
        gameRunning = true;
        OnGameStarted?.Invoke(this, EventArgs.Empty);
    }

    public bool GameIsRunning()
    {
        return gameRunning;
    }

    public int GetTries()
    {
        return tries;
    }
}
