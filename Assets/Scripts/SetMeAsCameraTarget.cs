using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Elympics;
using Cinemachine;

public class SetMeAsCameraTarget : ElympicsMonoBehaviour
{
    [SerializeField] private CinemachineVirtualCamera cinemachineVirtualCamera = null;
    void Awake()
    {
        if(Elympics.IsClient && IsPredictableForMe)
            cinemachineVirtualCamera.Follow = this.transform; 
    }
}
