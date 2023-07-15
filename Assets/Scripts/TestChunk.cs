using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Profiling;
using Util;
using Util.MarchingSquares;

[RequireComponent(typeof(MeshRenderer))]
[RequireComponent(typeof(MeshFilter))]
public class TestChunk : MonoBehaviour
{
    public float frequency = 0.1f;

    public EdgeCollider2D colliderPrefab;

    void Start()
    {
        FiniteGrid<float> grid = new FiniteGrid<float>(new Vector2Int(128, 128));

        var sizeHalf = new Vector2(64, 64);

        foreach (var pos in grid.Bounds.allPositionsWithin)
        {
            //var v = noise.cnoise(new float2(pos.x * frequency, pos.y * 0.1f)) - pos.y * 0.1f + 4f;

            var d = ((pos - sizeHalf) / sizeHalf).magnitude;

            d *= 2f;

            //var v = noise.cnoise(new float2(pos.x * frequency, pos.y * frequency)) + d - 1.5f;

            var v = d - 0.0125f;

            v *= 8f;

            v = Mathf.Floor(Mathf.Clamp(v, -1f, 1f) * 256f);
            v = v / 256f;

            grid[pos] = v;
        }
        var timer = System.Diagnostics.Stopwatch.StartNew();
        var res = Marcher.March(grid, false);
        Debug.Log(timer.Elapsed);
        

        var mesh = new Mesh();
        mesh.SetVertices(res.verticies);
        mesh.SetTriangles(res.indicies, 0);

        GetComponent<MeshFilter>().mesh = mesh;

        timer.Restart();
        var paths = res.GetPaths();
        Debug.Log(timer.Elapsed);

        foreach (var path in paths)
        {
            var collider = Instantiate(colliderPrefab, transform);

            collider.SetPoints(path);
        }
    }

    void Update()
    {
        
    }
}
