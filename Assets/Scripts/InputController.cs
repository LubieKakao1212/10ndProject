using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Elympics;

[RequireComponent(typeof(InputProvider))]
public class InputController : ElympicsMonoBehaviour, IInputHandler, IInitializable, IUpdatable
{
    [SerializeField] private InputProvider inputProvider = null;
    [SerializeField] private PlayerData playerData = null;
    [SerializeField] private PlayerMovement playerMovement = null;

    public void ElympicsUpdate()
    {
        var sidewaysMovement = 0.0f;
        var jump = false;

        if (ElympicsBehaviour.TryGetInput(ElympicsPlayer.FromIndex(playerData.PlayerId), out var inputReader))
        {
            inputReader.Read(out sidewaysMovement);
            inputReader.Read(out jump);
        }

        ProcessMovement(sidewaysMovement, jump);
    }

    private void ProcessMovement(float sideMovementValue, bool jump)
	{
    	playerMovement.ProcessMovement(sideMovementValue, jump);
        if(jump)
        {
            inputProvider.Jump = false;
            jump = false;
        }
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
        inputWriter.Write(inputProvider.Jump);
    }

}
