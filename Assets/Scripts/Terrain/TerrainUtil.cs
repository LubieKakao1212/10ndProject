using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Util;

namespace Terrain
{
    public static class TerrainUtil
    {
        public static void SilentModifyCircle(this TerrainController terrain, Vector2 center, float radius, float delta, float falloffStrength = 0.5f, FalloffType falloffType = FalloffType.Linear)
        {
            int r = Mathf.CeilToInt(radius);
            Vector2Int c = (Vector2Int)terrain.WorldSpaceGrid.WorldToCell(center);

            delta /= terrain.Hardness;

            var r2 = radius * radius;

            for (int xD = -r; xD <= r; xD++)
                for (int yD = -r; yD <= r; yD++)
                {
                    var cell = new Vector3Int(c.x + xD, c.y + yD);
                    if (!terrain.IsInBounds((Vector2Int)cell))
                    {
                        continue;
                    }
                    var pos = (Vector2)terrain.WorldSpaceGrid.CellToWorld(cell);

                    var d = (pos - center).sqrMagnitude;

                    if (d < r2)
                    {
                        d = Mathf.Sqrt(d);
                        var t = d / radius;
                        var p = Falloff.Evaluate(t, falloffStrength, falloffType);
                        terrain.SilentModifyDelta((Vector2Int)cell, p * delta);
                    }
                }
        }
    }
}