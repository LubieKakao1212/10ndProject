//#define DEBUG_INFO
using Elympics;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Util;

namespace Terrain
{
    public class TerrainController : MonoBehaviour, IInitializable
    {
        //Not anymore
        //Hidden for now
        //public static TerrainManager Instance { get; private set; }

        public int CellCount => terrainSize.x * terrainSize.y;

        public RectInt Bounds => grid.Bounds;

        private FiniteGrid<float> grid;

        // I don't want this here...
        [SerializeField]
        private TerrainSync sync;

        [SerializeField]
        private Vector2Int terrainSize;

        [SerializeField]
        private Vector2Int chunkSize;

        [field: SerializeField]
        public float Hardness { get; private set; } = 1f;

        [SerializeField]
        private TerrainChunk chunkPrefab;

        [field: Min(2)]
        [field: SerializeField]
        public byte bitsPerCell { get; private set; } = 8;

        [field: SerializeField]
        public Grid WorldSpaceGrid { get; private set; }

        private HashSet<Vector2Int> dirtyChunks;

        private Dictionary<Vector2Int, TerrainChunk> chunks;

        private Vector2Int chunkSize1;

        /// <summary>
        /// Modifies terrain without remeshing
        /// </summary>
        public void SilentModify(Vector2Int pos, float value)
        {
            grid[pos] = PrepareValue(value);
            MarkDirtyAt(pos);
        }

        /// <summary>
        /// Modifies terrain without remeshing, resulting cell value will equal current cell value + <paramref name="delta"/>
        /// </summary>
        public void SilentModifyDelta(Vector2Int pos, float delta)
        {
            var v = grid[pos];
            v += delta;

            grid[pos] = PrepareValue(v);

            MarkDirtyAt(pos);
        }

        internal void SilentSetValue(int idx, float value)
        {
            if (Mathf.Abs(grid[idx] - value) < (1f / (1 << bitsPerCell)))
            {
                return;
            }
            grid[idx] = value;
            MarkDirtyAt(grid.IndexToPos(idx));
        }

        internal float GetValue(int index)
        {
            return grid[index];
        }

        public void Initialize()
        {
            //Random.InitState(1337);
            var testArr = Enumerable.Repeat(PrepareValue(1f), terrainSize.x * terrainSize.y).ToArray();//.Select((_) => Random.Range(1f, 1f)).ToArray();

            grid = new FiniteGrid<float>(terrainSize, testArr);

            chunks = new Dictionary<Vector2Int, TerrainChunk>();
            dirtyChunks = new HashSet<Vector2Int>();

            chunkSize1 = chunkSize + Vector2Int.one;
            var chunkCount = new RectInt(0, 0, terrainSize.x / chunkSize.x, terrainSize.y / chunkSize.y);

            foreach (var c in chunkCount.allPositionsWithin)
            {
                var chunk = Instantiate(chunkPrefab, transform, false);
                chunk.transform.localPosition = (Vector3)(Vector2)(c * chunkSize);
                chunk.transform.localRotation = Quaternion.identity;
                chunks.Add(c, chunk);
                
                dirtyChunks.Add(c);
            }
            RemeshChanges();
        }

        public void RemeshChanges()
        {
#if DEBUG_INFO
        var timer = System.Diagnostics.Stopwatch.StartNew();
#endif

            foreach (var c in dirtyChunks)
            {
                if (chunks.TryGetValue(c, out var chunk))
                {
                    chunk.Remesh(grid, new RectInt(c * chunkSize, chunkSize1));
                }
            }
            dirtyChunks.Clear();

#if DEBUG_INFO
            Debug.Log($"Map Remesh finished in {timer.Elapsed}");
#endif
        }

        public void Dirtify()
        {
            sync.WriteTerrain();
            RemeshChanges();
        }

        internal void RemeshAll()
        {
#if DEBUG_INFO
            var timer = System.Diagnostics.Stopwatch.StartNew();
#endif

            foreach (var c in chunks)
            {
                c.Value.Remesh(grid, new RectInt(c.Key * chunkSize, chunkSize1));
            }
            
#if DEBUG_INFO
            Debug.Log($"Map RemeshAll finished in {timer.Elapsed}");
#endif
        }

        private float PrepareValue(float value)
        {
            var scale = (1 << (bitsPerCell - 1));
            return Mathf.Floor(Mathf.Clamp(value, -1f, 0.999f) * scale) / scale;
        }

        private void MarkDirtyAt(Vector2Int gridPos)
        {
            var c00 = ToChunk(gridPos);
            var c01 = ToChunk(gridPos + Vector2Int.up);
            var c11 = ToChunk(gridPos + Vector2Int.one);
            var c10 = ToChunk(gridPos + Vector2Int.right);

            dirtyChunks.Add(c00);
            dirtyChunks.Add(c01);
            dirtyChunks.Add(c11);
            dirtyChunks.Add(c10);
        }

        private Vector2Int ToChunk(Vector2Int gridPos)
        {
            return new Vector2Int(gridPos.x / chunkSize.x, gridPos.y / chunkSize.y);
        }

        public bool IsInBounds(Vector2Int cell)
        {
            return grid.Bounds.Contains(cell);
        }
    }
}
