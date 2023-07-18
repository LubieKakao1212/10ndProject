using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Util;

namespace Terrain.State.Changes
{
    public class CircleChange : RadiusChange
    {
        public CircleChange(Vector2 origin, float baseDelta, float radius, float falloff, FalloffType fallofType) : base(origin, baseDelta, radius, falloff, fallofType)
        {
        }

        public override void Apply(FiniteGrid<float> terrainGrid)
        {
            terrainGrid.ModifiyCircle(Origin, Radius, BaseDelta, Falloff, FalloffType);
        }
    }
}
