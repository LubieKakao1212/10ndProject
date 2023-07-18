using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Util;

namespace Terrain
{
    public static class TerrainUtil
    {
        public static void SilentModifyCircle(this TerrainManager manager, Vector2 center, float radius, float delta, float falloffStrength = 0.5f, FalloffType falloffType = FalloffType.Linear)
        {
            Vector2Int c = Vector2Int.RoundToInt(center - (Vector2)manager.transform.position);

            int r = Mathf.CeilToInt(radius);
            var r2 = radius * radius;

            for (int xD = -r; xD <= r; xD++)
                for (int yD = -r; yD <= r; yD++)
                {
                    var cell = new Vector2Int(c.x + xD, c.y + yD);
                    if (!manager.IsInBounds(cell))
                    {
                        continue;
                    }
                    var pos = new Vector2(cell.x, cell.y);

                    var d = (pos - center).sqrMagnitude;

                    if (d < r2)
                    {
                        d = Mathf.Sqrt(d);
                        var t = d / radius;
                        var p = Falloff.Evaluate(t, falloffStrength, falloffType);
                        manager.SilentModifyDelta(cell, p * delta);
                    }
                }
        }

        public static void ModifiyCircle(this FiniteGrid<float> grid, Vector2 center, float radius, float delta, float falloffStrength = 0.5f, FalloffType falloffType = FalloffType.Linear)
        {

        }
    }
}