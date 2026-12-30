using System;
using UnityEngine;

public class GameOverManager : MonoBehaviour
{

    private bool gameIsOver = false;

    public void SetGameIsOver(bool boolean)
    {
        gameIsOver = boolean;
    }

    public bool GetGameIsOver()
    {
        return gameIsOver;
    }
}
