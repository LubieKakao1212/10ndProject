using System;
using System.Collections.Generic;
using Terrain.State.Changes;
using UnityEngine;
using Util;

namespace Terrain.State
{
    public class TerrainSnapshot
    {
        internal IEnumerable<Vector2Int> EnumerateDirtyChunks
        {
            get
            {
                foreach (var c in dirtyChunks)
                {
                    yield return c;
                }
                dirtyChunks.Clear();
            }
        }

        private FiniteGrid<float> terrainValues;
        /// <summary>
        /// Used in <see cref="WithChanges(TerrainChange[])"/> to prevent additional allocations
        /// </summary>
        private FiniteGrid<float> resultTerrainValues;
        private byte bitsPerCell;
        private HashSet<Vector2Int> dirtyChunks;
        private Vector2Int chunkSize;
        private RectInt chunkCount;

        public TerrainSnapshot(Vector2Int terrainSize, byte bitsPerCell, Vector2Int chunkSize)
        {
            terrainValues = new FiniteGrid<float>(chunkSize);
            dirtyChunks = new HashSet<Vector2Int>();

            this.bitsPerCell = bitsPerCell;
            this.chunkSize = chunkSize;
            chunkCount = new RectInt(0, 0, terrainSize.x / chunkSize.x, terrainSize.y / chunkSize.y);

        }

        public FiniteGrid<float> WithChanges(TerrainChangeCollection changes)
        {
            terrainValues.RawContent.CopyTo(resultTerrainValues.RawContent, 0);


        }

        internal float PrepareValue(float value)
        {
            var scale = (1 << (bitsPerCell - 1));
            return Mathf.Round(Mathf.Clamp(value, -1f, 1f) * scale) / scale;
        }
    }
}