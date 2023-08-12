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
        private Button button;

        public void JoinLobby()
        {
            ElympicsLobbyClient.Instance.PlayOnlineInRegion(null, null, null, "FreeForAll");
            button.enabled = false;
        }
    }
}
