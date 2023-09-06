using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Util;
using Util.MarchingSquares;

namespace Terrain
{
    public class TerrainChunk : MonoBehaviour
    {
        [SerializeField]
        private MeshFilter meshFilter;

        [SerializeField]
        private Transform colliderParent;

        [SerializeField]
        private EdgeCollider2D colliderPrefab;

        public void Remesh(FiniteGrid<float> grid, RectInt bounds)
        {
            CleanupMesh();

            ConstructMesh(grid, bounds);
        }

        private void ConstructMesh(FiniteGrid<float> grid, RectInt bounds)
        {
#if DEBUG_INFO
        var timer = System.Diagnostics.Stopwatch.StartNew();
#endif
            var res = Marcher.March(grid, bounds, false);
#if DEBUG_INFO
        Debug.Log($"Marching for chunk[{bounds}] finished in {timer.Elapsed}");
#endif

            var mesh = new Mesh();
            mesh.SetVertices(res.verticies);
            mesh.SetTriangles(res.indicies, 0);
            mesh.SetUVs(0, res.uvAndScalars);

            GetComponent<MeshFilter>().mesh = mesh;

#if DEBUG_INFO
        timer.Restart();
#endif
            var paths = res.GetPaths();
#if DEBUG_INFO
        Debug.Log($"Edge generation for chunk[{bounds}] finished in {timer.Elapsed}");
#endif

            foreach (var path in paths)
            {
                var collider = Instantiate(colliderPrefab, colliderParent);
                collider.GetComponent<TerrainLink>().Init();
                collider.SetPoints(path);
            }
        }

        private void CleanupMesh()
        {
            if (meshFilter.mesh != null)
            {
                Destroy(meshFilter.mesh);
            }
            for (int i = 0; i < colliderParent.childCount; i++)
            {
                Destroy(colliderParent.GetChild(i).gameObject);
            }
        }
    }
}