#define DEBUG_INFO
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Assertions;
using Util;

namespace Terrain
{
    public class TerrainManager : MonoBehaviour
    {
        //Hidden for now
        protected static TerrainManager Instance { get; private set; }

        public int CellCount => terrainSize.x * terrainSize.y;

        private FiniteGrid<float> grid;

        [SerializeField]
        private Vector2Int terrainSize;

        [SerializeField]
        private Vector2Int chunkSize;

        [SerializeField]
        private TerrainChunk chunkPrefab;

        [Min(2)]
        [SerializeField]
        private byte bitsPerCell = 8;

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
            var chunk = new Vector2Int(pos.x / chunkSize.x, pos.y / chunkSize.y);
            dirtyChunks.Add(chunk);
        }

        /// <summary>
        /// Modifies terrain without remeshing, resulting cell value will equal current cell value + <paramref name="delta"/>
        /// </summary>
        public void SilentModifyDelta(Vector2Int pos, float delta)
        {
            var v = grid[pos];
            v += delta;

            grid[pos] = PrepareValue(v);

            var chunk = new Vector2Int(pos.x / chunkSize.x, pos.y / chunkSize.y);
            dirtyChunks.Add(chunk);
        }

        internal void SilentSetValue(int idx, float value)
        {
            grid[idx] = value;
        }

        internal float GetValue(int index)
        {
            return grid[index];
        }

        private void Awake()
        {
            Assert.IsNull(Instance, $"Dilicate Terrain manager {{{this}}} {{{Instance}}}");
            Instance = this;

            //Random.InitState(1337);
            var testArr = Enumerable.Repeat(1, terrainSize.x * terrainSize.y).Select((_) => Random.Range(1f, 1f)).ToArray();

            grid = new FiniteGrid<float>(terrainSize, testArr);

            chunks = new Dictionary<Vector2Int, TerrainChunk>();
            dirtyChunks = new HashSet<Vector2Int>();

            chunkSize1 = chunkSize + Vector2Int.one;
            var chunkCount = new RectInt(0, 0, terrainSize.x / chunkSize.x, terrainSize.y / chunkSize.y);

            foreach (var c in chunkCount.allPositionsWithin)
            {
                chunks.Add(c, Instantiate(chunkPrefab, (Vector3)(Vector2)(c * chunkSize) + transform.position, Quaternion.identity, transform));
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
                chunks[c].Remesh(grid, new RectInt(c * chunkSize, chunkSize1));
            }
            dirtyChunks.Clear();

#if DEBUG_INFO
            Debug.Log($"Map Remesh finished in {timer.Elapsed}");
#endif
        }

        private float PrepareValue(float value)
        {
            var scale = (1 << (bitsPerCell - 1));
            return Mathf.Round(Mathf.Clamp(value, -1f, 1f) * scale) / scale;
        }

        public bool IsInBounds(Vector2Int cell)
        {
            return grid.Bounds.Contains(cell);
        }
    }
}
