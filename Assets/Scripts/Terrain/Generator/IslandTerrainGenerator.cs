using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Terrain.Generator
{
    [CreateAssetMenu(menuName = "Terrain/Generator/Island")]
    public class IslandTerrainGenerator : TerrainGeneratorBase
    {
        [SerializeField]
        private Vector3 parabola1;
        [SerializeField]
        private Vector3 parabola2;
        [SerializeField]
        private float smoothness;

        [SerializeField]
        private float falloff = 1f / 16f;

        [Range(0f, 1f)]
        [SerializeField]
        private float twinNoiseBias;

        [SerializeField]
        private float noiseF;
        [SerializeField]
        private float noiseS;
        [SerializeField]
        private float noiseY;
        [SerializeField]
        private float noiseO;
        [SerializeField]
        private float noiseH = 0.5f;

        public override float GetValueAt(Vector2Int pos)
        {
            var posF = (Vector2)pos;
            var p1 = posF - new Vector2(parabola1.x, parabola1.y);
            var p2 = posF - new Vector2(parabola2.x, parabola2.y);

            p1.y *= -1f;
            p2.y *= -1F;

            var twin = SmoothMin(
                ParabolaSDF(p1, 1f / parabola1.z),
                ParabolaSDF(p2, 1f / parabola2.z),
                smoothness);

            var nois = noise.snoise(new float2(posF.x * noiseF, noiseH)) * noiseS - posF.y * noiseY + noiseO;
            
            return (twin * (1f - twinNoiseBias) * -1f + nois * twinNoiseBias) * falloff;
        }

        private static float ParabolaSDFInacurate(Vector2 pos, float a)
        {
            var x = pos.x;
            var y = a * x * x;
            return y - pos.y;
        }


        private static float ParabolaSDF(Vector2 pos, float a)
        {
            pos.x = Abs(pos.x);

            var i = 1f / a;
            var p = i * (pos.y - 0.5f * i) / 3f;
            var q = 0.25f * i * i * pos.x;
            var h = q * q - p * p * p;
            var r = Sqrt(Abs(h));
            var x = h > 0 ? 
                Pow(q+r, 1f/3f) - Pow(Abs(q - r), 1f/3f) * Sign(r-q) :
                2f * Cos(Atan2(r, q) / 3f) * Sqrt(p);

            return (pos - new Vector2(x, a * x * x)).magnitude * Sign(pos.x - x);
        }

        private static float SmoothMin(float a, float b, float smoothness)
        {
            var h = Clamp(0.5f + 0.5f * (a - b) / smoothness, 0.0f, 1.0f);
            return Lerp(a, b, h) - smoothness * h * (0.5f - h);
        }
    }
}