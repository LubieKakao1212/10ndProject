using Elympics;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MatchmakingStatus : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI label;

    [SerializeField]
    private string messageInProgress;

    [SerializeField]
    private string messageFound;
    
    [SerializeField]
    private string messageFailed;
    
    void Start()
    {
        ElympicsLobbyClient.Instance.Matchmaker.MatchmakingStarted += () => SetMessage(messageInProgress);

        ElympicsLobbyClient.Instance.Matchmaker.MatchmakingMatchFound += (_) => SetMessage(messageFound);
        
        ElympicsLobbyClient.Instance.Matchmaker.MatchmakingFailed += (_) => SetMessage(messageInProgress);
    }

    private void SetMessage(string msg)
    {
        label.text = msg;
    }
}
