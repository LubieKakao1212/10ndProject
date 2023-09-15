using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Elympics;

namespace MatchController
{
    public class GameStateController : ElympicsMonoBehaviour, IInitializable, IUpdatable
    {
        [SerializeField] private GameInitializer gameInitializer = null;
        [SerializeField] private ScoreboardManager scoreboardManager = null;
        public ElympicsInt CurrentGameState { get; } = new ElympicsInt((int)GameState.Prematch);

        public void Initialize()
        {
            gameInitializer.InitializeMatch(() => ChangeGameState(GameState.GameplayMatchRunning));
            /*Debug.Log("Game states:");
            Debug.Log("GameState.Prematch" + (int)GameState.Prematch);
            Debug.Log("GameState.GameplayMatchRunning" + (int)GameState.GameplayMatchRunning);
            Debug.Log("GameState.MatchEnded" + (int)GameState.MatchEnded);*/
        }

        private void ChangeGameState (GameState newGameState)
        {
            CurrentGameState.Value = (int)newGameState;
        }

        public void ElympicsUpdate()
        {
            //Debug.Log("hello? " + (GameState)CurrentGameState);
            //ChangeGameState(GameState.GameplayMatchRunning);
            if (scoreboardManager.WinnerPlayerId.Value >= 0 && (GameState)CurrentGameState.Value == GameState.GameplayMatchRunning)
            {
                ChangeGameState(GameState.MatchEnded);
                Debug.Log("game finished, winner - " + scoreboardManager.WinnerPlayerId.Value);
            }
        }
    }

    enum GameState
    {
        Prematch = 0,
        GameplayMatchRunning,
        MatchEnded
    }
}