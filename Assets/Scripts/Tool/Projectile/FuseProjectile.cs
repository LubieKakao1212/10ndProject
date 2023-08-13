using Elympics;
using System;
using UnityEngine;


namespace Tool.Projectile
{
    public class FuseProjectile : Projectile, IFuseProvider
    {
        [SerializeField]
        private ElympicsFloat fuseLeft = new ElympicsFloat(1f);

        [SerializeField]
        private ElympicsInt displayFuse = new ElympicsInt(-1);

        public event Action<int> FuseChanged;

        public override void Initialize()
        {
            displayFuse.ValueChanged += OnFuseUpdated;
        }

        public override void ElympicsUpdate()
        {
            fuseLeft.Value -= Elympics.TickDuration;

            if (fuseLeft.Value <= 0f)
            {
                InvokeDetonation();
            }

            displayFuse.Value = Mathf.CeilToInt(fuseLeft.Value);

            base.ElympicsUpdate();
        }

        private void OnFuseUpdated(int oldValue, int newValue)
        {
            FuseChanged?.Invoke(newValue);
        }
    }
}