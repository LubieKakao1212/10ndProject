using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Elympics;

public class GameLeaver : ElympicsMonoBehaviour//REDUNDANT SCRIPT!! PLEASE DELETE!
{
    public static GameLeaver LocalInstance;

    private void Awake()
    {
        if (LocalInstance != null && LocalInstance != this) 
        { 
            Destroy(this); 
        } 
        else 
        { 
            LocalInstance = this; 
        }
    }

    void LeaveGame()
    {
        if(Elympics.IsClient)
        {
            Elympics.Disconnect();
        }
    }
}
