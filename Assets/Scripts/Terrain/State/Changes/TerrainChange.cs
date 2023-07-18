using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Util;

namespace Terrain.State.Changes
{
    /// <summary>
    /// Base for all types of terrain changes
    /// </summary>
    public abstract class TerrainChange
    {
        public Vector2 Origin { get; private set; }
        public float BaseDelta { get; private set; }

        public TerrainChange(Vector2 origin, float baseDelta)
        {
            Origin = origin;
            BaseDelta = baseDelta;
        }

        public abstract void Apply(FiniteGrid<float> terrainGrid);
    }

    public abstract class RadiusChange : TerrainChange
    {
        public float Radius { get; private set; }
        public float Falloff { get; private set; }
        public FalloffType FalloffType { get; private set; }

        protected RadiusChange(Vector2 origin, float baseDelta, float radius, float falloff, FalloffType fallofType) : base(origin, baseDelta)
        {
            Radius = radius;
            Falloff = falloff;
            FalloffType = fallofType;
        }
    }

}