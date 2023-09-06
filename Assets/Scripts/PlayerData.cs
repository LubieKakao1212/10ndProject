using Elympics;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Assertions;

public class PlayerData : ElympicsMonoBehaviour, IInitializable
{
    public static PlayerData LocalClientPlayer { get; private set; }
    
    public ElympicsPlayer PlayerId => playerId;

    public HealthManager HP => hp;

    [Header("Parameters:")]
    [SerializeField] private ElympicsPlayer playerId;

    [Header("Systems:")]
    [SerializeField] private HealthManager hp;

    public void Initialize()
    {
        playerId = PredictableFor;
        if (Elympics.IsClient && IsPredictableForMe)
        {
            Assert.IsNull(LocalClientPlayer, $"Multiple Local Players?! {this}  and  {LocalClientPlayer}");
            LocalClientPlayer = this;
        }
    }
}
