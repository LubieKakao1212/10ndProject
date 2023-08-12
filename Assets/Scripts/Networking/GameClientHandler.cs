using Elympics;
using MatchTcpClients.Synchronizer;
using System;
using System.Collections;
using System.Collections.Generic;
using Terrain;
using UnityEngine;

namespace Networking
{
    public class GameClientHandler : ElympicsMonoBehaviour, IClientHandlerGuid
    {
        [SerializeField]
        private TerrainSync terrainSync;

        [SerializeField]
        private bool terrainInitialized;

        public void OnAuthenticated(Guid userId) { }

        public void OnAuthenticatedFailed(string errorMessage) { }

        public void OnClientsOnServerInit(InitialMatchPlayerDatasGuid data) { }

        public void OnConnected(TimeSynchronizationData data) { }

        public void OnConnectingFailed() { }

        public void OnDisconnectedByClient() { }

        public void OnDisconnectedByServer() { }

        public void OnMatchEnded(Guid matchId) { }

        public void OnMatchJoined(Guid matchId) { Debug.Log("Joined"); }

        public void OnMatchJoinedFailed(string errorMessage) { }

        public void OnStandaloneClientInit(InitialMatchPlayerDataGuid data) { Debug.Log("Init"); }

        public void OnSynchronized(TimeSynchronizationData data) 
        {
            /*if (!terrainInitialized)
            {
                terrainSync.ReadTerrain();
                terrainInitialized = true;
            } */
        }

        /// <summary>
        /// Empty
        /// </summary>
        void Start() 
        {
            terrainInitialized = false;
        }
    }
}
