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

        foreach (var pos in grid.Bounds.allPositionsWithin)
        {
            var v = noise.cnoise(new float2(pos.x * frequency, pos.y * 0.1f)) - pos.y * 0.1f + 4f;

            v = Mathf.Round(v * 255) / 255;

            grid[pos] = v;
        }

        var res = Marcher.March(grid, false);
        
        var mesh = new Mesh();
        mesh.SetVertices(res.verticies);
        mesh.SetTriangles(res.indicies, 0);

        GetComponent<MeshFilter>().mesh = mesh;

        var paths = res.GetPaths();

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
