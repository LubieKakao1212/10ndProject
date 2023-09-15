using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Elympics;
using Tool;
using MatchController;

[RequireComponent(typeof(InputProvider))]
public class InputController : ElympicsMonoBehaviour, IInputHandler, IInitializable, IUpdatable
{
    [SerializeField] private InputProvider inputProvider = null;
    [SerializeField] private PlayerData playerData = null;
    [SerializeField] private PlayerMovement playerMovement = null;
    [SerializeField] private ToolHandler toolHandler = null;

    public ElympicsBool IsImmobilized { get; set;} = new ElympicsBool(true);

    public void ElympicsUpdate()
    {
        var sidewaysMovement = 0.0f;
        var jump = false;
        var fire1 = false;
        var fire2 = false;
        Vector2 mousePos = Vector2.zero;

        if (ElympicsBehaviour.TryGetInput(playerData.PlayerId, out var inputReader))
        {
            inputReader.Read(out sidewaysMovement);
            inputReader.Read(out jump);
            inputReader.Read(out fire1);
            inputReader.Read(out fire2);
            inputReader.Read(out mousePos.x);
            inputReader.Read(out mousePos.y);
        }

        //Debug.Log(IsImmobilized.Value);
        if(IsImmobilized.Value)
        {
            sidewaysMovement = 0.0f;
            jump = false;
            fire1 = false;
            fire2 = false;
        }
            //return;

        ProcessMovement(sidewaysMovement, jump, fire1, fire2, mousePos);
    }

    private void ProcessMovement(float sideMovementValue, bool jump, bool fire1, bool fire2, Vector2 mousePos)
	{
    	playerMovement.ProcessMovement(sideMovementValue, jump);// <- NOTE: nie przekazujemy fire (jeszcze).
        toolHandler.HandleMousePosition(mousePos);
        if (fire1 || fire2)
        {
            if(fire1)
            {
                toolHandler.ExecutePrimaryAction(mousePos); // Vector3 ma implicit na Vector2
            }
            else //fire2
            {
                toolHandler.ExecuteSecondaryAction(mousePos);
            }
        }
        //resetowanie "jednorazowych akcji", nie mam pojecia czy to na cos w ogole potrzebne
        if(jump)
        {
            inputProvider.Jump = false;
            //Why set local
            jump = false;
        }
	}

    public void Initialize()
    {
		this.inputProvider = GetComponent<InputProvider>();
        GameStateController.Singleton.playerInputControllers.Add(this);
        /*foreach (InputController inputController in GameStateController.Singleton.playerInputControllers)
        {
            Debug.Log("testing " + inputController);
        }*/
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
        inputWriter.Write(inputProvider.Fire1);
        inputWriter.Write(inputProvider.Fire2);
        inputWriter.Write(inputProvider.mouseGlobalPosition.x);
        inputWriter.Write(inputProvider.mouseGlobalPosition.y);
    }

}
