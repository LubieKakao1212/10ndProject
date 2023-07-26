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
    [SerializeField] private ToolHandler toolHandler = null;


    [SerializeField] private Transform HeldItemPivot = null;

    public void ElympicsUpdate()
    {
        var sidewaysMovement = 0.0f;
        var jump = false;
        var fire = false;
        Vector3 mousePos = Vector3.zero;

        if (ElympicsBehaviour.TryGetInput(ElympicsPlayer.FromIndex(playerData.PlayerId), out var inputReader))
        {
            inputReader.Read(out sidewaysMovement);
            inputReader.Read(out jump);
            inputReader.Read(out fire);
            inputReader.Read(out mousePos.x);
            inputReader.Read(out mousePos.y);
        }

        ProcessMovement(sidewaysMovement, jump, fire, mousePos);
    }

    private void ProcessMovement(float sideMovementValue, bool jump, bool fire, Vector3 mousePos)
	{
    	playerMovement.ProcessMovement(sideMovementValue, jump, mousePos);// <- NOTE: nie przekazujemy fire (jeszcze).
        if (fire)
        {
            Vector2 v2mousePos = new Vector2(); //nie chce dzialac bez tej linijki (i dunno why. Machine spirits demand it, I guess.)
            v2mousePos = mousePos;
            //Debug.Log(v2mousePos);
            toolHandler.ExecutePrimaryAction(v2mousePos);
        }
        //resetowanie "jednorazowych akcji", nie mam pojecia czy to na cos w ogole potrzebne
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
        inputWriter.Write(inputProvider.Fire);
        inputWriter.Write(inputProvider.mouseGlobalPosition.x);
        inputWriter.Write(inputProvider.mouseGlobalPosition.y);
    }

}
