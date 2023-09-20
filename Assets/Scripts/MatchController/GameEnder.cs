using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Elympics;

public class GameEnder : ElympicsMonoBehaviour, IUpdatable
{
    [SerializeField] private float timeToEndMatch = 15.0f;
    private ElympicsBool gameEndingEnabled = new ElympicsBool(false);
    public ElympicsFloat CurrentTimeToEndMatch { get; } = new ElympicsFloat(0.0f);

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void EndMatch()
    {
        CurrentTimeToEndMatch.Value = timeToEndMatch;
        gameEndingEnabled.Value = true;
    }

    public void ElympicsUpdate()
    {
        if (gameEndingEnabled.Value)
        {
            CurrentTimeToEndMatch.Value -= Elympics.TickDuration;

            if (CurrentTimeToEndMatch.Value <= 0.0f)
            {
                gameEndingEnabled.Value = false;
                if(Elympics.IsClient)
                {
                    Elympics.Disconnect();
                    Application.Quit();
                }
            }
        }
    }
}
