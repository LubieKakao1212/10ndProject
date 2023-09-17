using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Elympics;
using Spawning;

public class PlayerDeathScreen : ElympicsMonoBehaviour, IInitializable
{
    [SerializeField] private PlayerRespawner playerRespawner = null;

    public void Initialize()
    {
        //hideDeathScreen();
        playerRespawner.HasBeenKilled += showDeathScreen;
        playerRespawner.HasRespawned += hideDeathScreen;
    }

    [ElympicsRpc(ElympicsRpcDirection.ServerToPlayers)]
    public void showDeathScreen(int i, int y)
    {
        Debug.Log("showDeathScreen");
        if(IsPredictableForMe && Elympics.IsClient)
            DeathScreenInstance.Instance.deathScreenCanvasGroup.alpha = 1;
    }

    [ElympicsRpc(ElympicsRpcDirection.ServerToPlayers)]
    public void hideDeathScreen()
    {
        if(DeathScreenInstance.Instance == null)
            return;
        if(IsPredictableForMe && Elympics.IsClient)
            DeathScreenInstance.Instance.deathScreenCanvasGroup.alpha = 0;
    }
}