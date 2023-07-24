using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Elympics;

[RequireComponent(typeof(InputProvider))]
public class InputController : ElympicsMonoBehaviour, IInputHandler, IInitializable, IUpdatable
{
    private InputProvider inputProvider = null;
    [SerializeField] private PlayerData playerData = null;
    [SerializeField] private PlayerMovement playerMovement = null;

    public void ElympicsUpdate()
    {
        var sidewaysMovement = 0.0f;

        if (ElympicsBehaviour.TryGetInput(ElympicsPlayer.FromIndex(playerData.PlayerId), out var inputReader))
        {
            inputReader.Read(out sidewaysMovement);
        }
        
        ProcessMovement(sidewaysMovement);
    }

    private void ProcessMovement(float sideMovementValue)
	{
    	playerMovement.ProcessMovement(sideMovementValue);
	}

    public void Initialize()
    {
		this.inputProvider = GetComponent<InputProvider>();
    }

    public void OnInputForBot(IInputWriter inputSerializer)
    {
        SerializeInput(inputSerializer);
    }

    public void OnInputForClient(IInputWriter inputSerializer)
    {
        SerializeInput(inputSerializer);
    }

    private void SerializeInput(IInputWriter inputWriter)
    {
		inputWriter.Write(inputProvider.Movement);
    }

}
