using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeathScreenInstance : MonoBehaviour
{
    public static DeathScreenInstance Instance { get; private set; }
    [field:SerializeField] public CanvasGroup deathScreenCanvasGroup {get; private set;}
    private void Awake() 
    {
        if(deathScreenCanvasGroup == null)
        {
            Debug.Log("please set canvas group manually in the editor");
        }

        
        if (Instance != null && Instance != this) 
        { 
            Destroy(this); 
        } 
        else 
        { 
            Instance = this; 
        } 
    }
}