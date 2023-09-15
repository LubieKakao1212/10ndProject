using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

namespace MatchController
{
    public class GameInitializationScreen : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI countdownDisplayText = null;
        [SerializeField] private CanvasGroup screenCanvasGroup = null;
        [SerializeField] private GameStateController gameStateController = null;
        [SerializeField] private GameInitializer gameInitializer = null;

        private void Awake()
        {
            gameInitializer.CurrentTimeToStartMatch.ValueChanged += UpdateTimeToStartMatchDisplay;

            ProcessScreenViewAtStartOfTheGame();
        }

        private void ProcessScreenViewAtStartOfTheGame()
        {
            SetScreenDisplayBasedOnCurrentGameState(-1, gameStateController.CurrentGameState.Value);
            gameStateController.CurrentGameState.ValueChanged += SetScreenDisplayBasedOnCurrentGameState;
        }

         private void UpdateTimeToStartMatchDisplay(float lastValue, float newValue)
        {
            string newText = "The game starts in: ";
            newText += Mathf.Ceil(newValue).ToString();
            countdownDisplayText.text = newText;
        }

        private void SetScreenDisplayBasedOnCurrentGameState(int lastGameState, int newGameState)
        {
            screenCanvasGroup.alpha = (GameState)newGameState == GameState.Prematch ? 1.0f : 0.0f;
        }
    }
}
