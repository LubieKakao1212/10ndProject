using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Elympics;

namespace MatchController
{
    public class GameStateController : ElympicsMonoBehaviour, IInitializable, IUpdatable
    {
        [SerializeField] private GameInitializer gameInitializer = null;
        [SerializeField] private GameEnder gameEnder = null;
        [SerializeField] private ScoreboardManager scoreboardManager = null;
        public ElympicsInt CurrentGameState { get; } = new ElympicsInt((int)GameState.Prematch);
        public static GameStateController Singleton { get; private set; } = null;
        public List<InputController> playerInputControllers = new List<InputController>();
        [SerializeField] private float timeTillForceMatchFinish = 3.0f;// in minutes
        public ElympicsFloat CurrentTimeTillForceMatchFinish { get; } = new ElympicsFloat(0.0f);

        private void Awake()
        {
            timeTillForceMatchFinish *= 60;
            /*if (Singleton != null && Singleton != this) 
            { 
                Destroy(this); 
            } 
            else 
            { 
                Singleton = this; 
            }*/
        }

        public void Initialize()
        {
            CurrentTimeTillForceMatchFinish.Value = 0;
            gameInitializer.InitializeMatch(() => ChangeGameState(GameState.GameplayMatchRunning));
            if (Singleton != null && Singleton != this) 
            { 
                Destroy(this); 
            } 
            else 
            { 
                Singleton = this; 
            }
            /*Debug.Log("Game states:");
            Debug.Log("GameState.Prematch" + (int)GameState.Prematch);
            Debug.Log("GameState.GameplayMatchRunning" + (int)GameState.GameplayMatchRunning);
            Debug.Log("GameState.MatchEnded" + (int)GameState.MatchEnded);*/
        }

        private void ChangeGameState (GameState newGameState)
        {
            CurrentGameState.Value = (int)newGameState;
            UpdateInputRestrictions();
        }

        public void UpdateInputRestrictions()
        {
            if(CurrentGameState.Value == (int)GameState.GameplayMatchRunning)
            {
                Debug.Log("updating player state - unlocked");
                foreach(InputController inputController in playerInputControllers)
                {
                    inputController.IsImmobilized.Value = false;
                }
            }
            else
            {
                Debug.Log("updating player state - locked");
                foreach(InputController inputController in playerInputControllers)
                {
                    inputController.IsImmobilized.Value = true;
                }
            }
        }

        public void ElympicsUpdate()
        {
            if((GameState)CurrentGameState.Value == GameState.GameplayMatchRunning)
            {
                CurrentTimeTillForceMatchFinish.Value += Elympics.TickDuration;
            }
            //Debug.Log("hello? " + (GameState)CurrentGameState);
            //ChangeGameState(GameState.GameplayMatchRunning);
            //Debug.Log("testing for null" + scoreboardManager.WinnerPlayerId + "  " + CurrentTimeTillForceMatchFinish);
            if ((scoreboardManager.WinnerPlayerId.Value >= 0 || CurrentTimeTillForceMatchFinish.Value > timeTillForceMatchFinish)
                 && (GameState)CurrentGameState.Value == GameState.GameplayMatchRunning)
            {
                ChangeGameState(GameState.MatchEnded);
                if(Elympics.IsServer)
                    scoreboardManager.DisplayFinalScore();
                Debug.Log("game finished, winner - " + scoreboardManager.WinnerPlayerId.Value);
                gameEnder.EndMatch();
            }
        }
    }

    enum GameState
    {
        Prematch = 0,
        GameplayMatchRunning = 1,
        MatchEnded = 2
    }
}