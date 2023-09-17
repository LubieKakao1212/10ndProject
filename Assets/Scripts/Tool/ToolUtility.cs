using Elympics;
using System.Collections;
using System.Collections.Generic;
using Terrain;
using Tool.Visuals;
using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;


namespace Tool
{
    public static class ToolUtility
    {
        public static void DoDamageAOE(Vector2 origin, float radius, float damage, int ownerIx)
        {
            Collider2D[] resoults = Physics2D.OverlapCircleAll(origin, radius);
            foreach (Collider2D resoult in resoults)
            {
                //Debug.Log("HEY LOOK OVER HERE " + resoult.name);
                if (resoult.tag == "Player")
                {
                    if (resoult.transform.TryGetComponent(out HealthManager healthManager))
                    {
                        healthManager.ChangeHealth(-damage, ownerIx);
                    }
                }
            }
        }

        public static void DoTerrainAOE(Vector2 origin, float radius, float damage)
        {
            foreach (var terrain in FindTerrain(origin, radius))
            {
                terrain.SilentModifyCircle(origin, radius, -damage, falloffType: Util.FalloffType.Quintic);
                terrain.Dirtify();
            }
        }

        public static IEnumerable<TerrainController> FindTerrain(Vector2 origin, float radius)
        {
            var detected = new HashSet<TerrainController>();
            foreach(var hit in Physics2D.OverlapCircleAll(origin, radius))
            {
                var terrain = hit.GetComponent<TerrainLink>();
                if (terrain != null)
                {
                    detected.Add(terrain.terrain);
                }
            }

            return detected;
        }

        public static void DoMixedAOE(Vector2 origin, float radius, float damage, float terrainDamageRadiusMul = 1.1f, float terrainDamage = 2f, int ownerIx = -1)
        {
            DoDamageAOE(origin, radius, damage, ownerIx);
            DoTerrainAOE(origin, radius * terrainDamageRadiusMul, terrainDamage);
        }

        public static void DoMixedAOEWithVisuals(IElympics elympics,  ExplosionVisuals visualsPrefab, Vector2 origin, float radius, float damage, float terrainDamageRadiusMul = 1.1f, float terrainDamage = 2f, int ownerIx = -1)
        {
            if (elympics.IsServer)
            {
                DoMixedAOE(origin, radius, damage, terrainDamageRadiusMul, terrainDamage, ownerIx);
            }
            else if(elympics.IsClient)
            {
                DoAOEVisuals(visualsPrefab, origin, radius);
            }
        }
                  
        public static void DoAOEVisuals(ExplosionVisuals visualsPrefab, Vector2 origin, float radius)
        {
            Object.Instantiate(visualsPrefab, origin, Quaternion.identity).Radius = radius;
        }
    }
}