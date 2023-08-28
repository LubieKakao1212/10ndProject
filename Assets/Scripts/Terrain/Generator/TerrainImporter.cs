using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using Terrain.Generator;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UIElements;
using UnityEditor;
using UnityEngine.Rendering.Universal.Internal;

[CreateAssetMenu(menuName = "Terrain/Importer")]
public class TerrainImporter : TerrainGeneratorBase
{
    [SerializeField]
    private Texture2D source;

    [SerializeField]
    private float sigma;

    [SerializeField]
    private int kernelSize;

    [SerializeField]
    private Texture2D debugTex;

    [SerializeField]
    private bool useDebugTex;

    [HideInInspector]
    [SerializeField]
    private float[] data;
    
    [HideInInspector]
    [SerializeField]
    private Vector2Int size;

    [HideInInspector]
    [SerializeField]
    private float[] kernel;

    public override float GetValueAt(Vector2Int pos)
    {
        if (data.Length != size.x * size.y)
        {
            Bake();
        }

        return data[pos.x + pos.y * size.x];
    }

    [ContextMenu("Bake")]
    public void Bake()
    { 
        if (!source)
        {
            throw new System.ArgumentNullException($"Map Texture not assigned on {name}");
        }
        ConstructKernel();
        GetData();
        ApplyKernel();
        HandleDebugTex();
    }

    private void ConstructKernel()
    {
        kernel = new float[kernelSize];

        var s = -sigma * sigma * 2f;

        for (int i = 0; i < kernelSize; i++)
        {
            kernel[i] = Mathf.Exp((i * i) / s);
        }

        var sum = kernel[0];

        for (int i = 1; i < kernelSize; i++)
        {
            sum += 2f * kernel[i];
        }

        for (int i = 0; i < kernelSize; i++)
        {
            kernel[i] = kernel[i] / sum;
        }
    }
    
    private void GetData()
    {
        size = new Vector2Int(source.width, source.height);

        data = source.GetPixels32().Select((pixel) => (pixel.r / 128f) - 1f).ToArray();
    }

    private void ApplyKernel()
    {
        //Horizontal blur

        float[] dst = new float[data.Length];

        for (int y = 0; y < size.y; y++)
            for (int x = 0; x < size.x; x++)
            {
                var yIdx = size.x * y;

                var sum = data[yIdx + x] * kernel[0];

                for (int i = 1; i < kernelSize; i++)
                {
                    var k = kernel[i];
                    sum += k * data[yIdx + Mathf.Max(x - i, 0         )];
                    sum += k * data[yIdx + Mathf.Min(x + i, size.x - 1)];
                }
                dst[yIdx + x] = sum;
            }

        dst.CopyTo(data, 0);

        for (int x = 0; x < size.x; x++)
            for (int y = 0; y < size.y; y++)
            {
                var idx = x;

                var sum = data[y * size.x + idx] * kernel[0];

                for (int i = 1; i < kernelSize; i++)
                {
                    var k = kernel[i];
                    sum += k * data[Mathf.Max(y - i, 0)          * size.x + x];
                    sum += k * data[Mathf.Min(y + i, size.y - 1) * size.x + x];
                }
                dst[y * size.x + idx] = sum;
            }

        dst.CopyTo(data, 0);
    }

    private void HandleDebugTex()
    {
        if (debugTex)
        {
            DestroyImmediate(debugTex);
        }

        if (useDebugTex)
        {
            debugTex = new Texture2D(size.x, size.y, TextureFormat.RGBAFloat, false);
            debugTex.filterMode = FilterMode.Point;
            debugTex.name = "DebugTex";

            debugTex.SetPixels32(data.Select((v) => {
                var p1 = (short)(v * 128 + 128);
                Debug.Log(p1);
                var p = (byte) p1;
                return new Color32(p, p, p, 255);
                }
            ).ToArray(), 0);

            debugTex.Apply();
#if UNITY_EDITOR
            File.WriteAllBytes(Path.ChangeExtension(AssetDatabase.GetAssetPath(this), "png"), debugTex.EncodeToPNG());
#endif
        }
    }

}
