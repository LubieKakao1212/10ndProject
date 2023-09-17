using Elympics;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Assertions;

namespace Networking
{
    public class ElympicsSystem : ElympicsMonoBehaviour, IUpdatable, IInitializable, IReconciliationHandler
    {
        public static float ElympicsTickDuration => Instance.Elympics.TickDuration;
        public static float ElympicsTimeSinceLastTick { get; private set; }

        public static bool IsClient => Instance.Elympics.IsClient;
        public static bool IsServer => Instance.Elympics.IsServer;
        public static bool IsBot => Instance.Elympics.IsBot;

        public static event Action Tick;

        private static ElympicsSystem Instance;

        private bool lockTick;

        public void Initialize()
        {
            Assert.IsNull(Instance, $"Duplicate ElympicsSystem on {Instance} and {this}");

            Instance = this;
        }

        public void ElympicsUpdate()
        {
            ElympicsTimeSinceLastTick = 0f;

            Tick?.Invoke();

            /*if (!lockTick)
            {

            }*/
        }

        void Update()
        {
            ElympicsTimeSinceLastTick += Time.deltaTime;
        }

        public void OnPreReconcile()
        {
            lockTick = true;
        }

        public void OnPostReconcile()
        {
            lockTick = false;
        }
    }
}