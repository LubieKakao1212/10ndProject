using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

namespace MatchController
{
    public class GameEndedScreen : MonoBehaviour
    {
        
        [SerializeField] private TextMeshProUGUI gameWinnerText = null;
        [SerializeField] private CanvasGroup screenCanvasGroup = null;

        [SerializeField] private GameStateController gameStateController = null;
        [SerializeField] private ScoreboardManager scoreboardManager = null;

        private void Awake()
        {
            scoreboardManager.WinnerPlayerId.ValueChanged += SetWinnerInfo;

            gameStateController.CurrentGameState.ValueChanged += SetScreenDisplayBasedOnCurrentGameState;
        }

        private void SetWinnerInfo(int lastValue, int newValue)
        {
            string newText = "player ";
            newText += (newValue + 1);
            newText += " has won, congratulations!";

            gameWinnerText.text = newText;
        }

        private void SetScreenDisplayBasedOnCurrentGameState(int lastGameState, int newGameState)
        {
            screenCanvasGroup.alpha = (GameState)newGameState == GameState.MatchEnded ? 1.0f : 0.0f;
        }
    }
}
