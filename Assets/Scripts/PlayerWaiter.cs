using Networking;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerWaiter : MonoBehaviour
{
    //[SerializeField]
    //private Rigidbody2D rigid;

    private void Awake()
    {
        WaitingServerHandler.OnGameReady += () =>
        {
            gameObject.SetActive(true);
        };
        gameObject.SetActive(false);
    }
}
