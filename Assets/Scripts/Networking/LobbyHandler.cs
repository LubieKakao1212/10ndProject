using Elympics;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Networking
{
    public class LobbyHandler : MonoBehaviour
    {
        [SerializeField]
        private Button[] buttons;

        public void Exit()
        {
            Application.Quit();
        }

        public void Duel()
        {
            JoinLobby("Duel");
        }

        public void ThreePlayerMatch()
        {
            JoinLobby("3Player");
        }

        public void FourPlayerMatch()
        {
            JoinLobby("4Player");
        }

        private void JoinLobby(string queue)
        {
            ElympicsLobbyClient.Instance.PlayOnlineInRegion(null, null, null, queue);
            foreach (var button in buttons)
            {
                button.interactable = false;
            }
        }
    }
}
