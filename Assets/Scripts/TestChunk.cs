using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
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
        FiniteGrid<float> grid = new FiniteGrid<float>(new Vector2Int(32, 32));

        foreach (var pos in grid.Bounds.allPositionsWithin)
        {
            grid[pos] = noise.cnoise(new float2(pos.x * frequency, pos.y * frequency));
        }

        var res = Marcher.March(grid, true);
        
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
