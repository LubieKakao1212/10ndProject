using System;
using UnityEngine;

namespace Util
{
    public static class Falloff
    {
        public static float Evaluate(float t, float strength, FalloffType type)
        {
            if (type == FalloffType.Linear)
            {
                return 1f - t;
            }
            float v = t;

            float a = 0;
            float b = 1;

            if ((type & FalloffType.Exponential) == FalloffType.Exponential)
            {
                v = Exponential(v, strength);

                a = 1;
                b = -1;
            }

            if ((type & FalloffType.Quintic) == FalloffType.Quintic)
            {
                v = Quintic(a + v*b);
            }

            return v;
        }

        public static float Exponential(float t, float strength)
        {
            float epsilon = 1f / 1024f;
            if (Mathf.Abs(strength - 0.5f) < epsilon)
            {
                return 1f - t;
            }

            if (strength < epsilon)
            {
                return 0f;
            }

            if (strength > (1f - epsilon))
            {
                return 1f;
            }

            float b = strength;
            b = (1f / b) + (1f / (b - 1));
            b = Mathf.Exp(b);
            float k = 1f / (b - 1f);
            return k * Mathf.Pow(b, -t + 1) - k;
        }

        public static float Quintic(float t)
        {
            return 1f - (t * t * t * (t * (t * 6f - 15f) + 10f));
        }
    }

    [Flags]
    public enum FalloffType
    {
        Linear = 0,
        Exponential = 1,
        Quintic = 2
    }
}