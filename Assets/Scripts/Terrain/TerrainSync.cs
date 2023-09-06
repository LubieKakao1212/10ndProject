using Elympics;
using System.Collections;
using System.Collections.Generic;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.UIElements;
using Networking;

namespace Terrain
{
    public class TerrainSync : ElympicsMonoBehaviour, IInitializable
    {
        private const int longSize = sizeof(ulong);
        private const int longSizeModuloMask = sizeof(ulong) - 1;

        private const byte byteSizeBit = 8;
        private const byte byteSizeBitMask = 255;
        
        protected ElympicsBinary terrain;
        private int batchCount;

        [SerializeField]
        private TerrainController terrainManager;
        
        public void Initialize()
        {
            var count = terrainManager.CellCount;

            batchCount = count / longSize;
            batchCount += (count & longSizeModuloMask) == 0 ? 0 : 1;

            /*Debug.Log($"Count: {count}");
            Debug.Log($"iCount: {iCount}");*/

            terrain = new ElympicsBinary(batchCount);

            terrain.ValueChanged += (d1, d2) => ReadTerrain();
        }

        public void WriteTerrain()
        {
            if (!Elympics.IsServer)
            {
                throw new System.InvalidOperationException($"Cannot use {nameof(WriteTerrain)} on non server");
            }
            
            var count = terrainManager.CellCount;

            var depth = (1 << (terrainManager.bitsPerCell - 1));

            for (int i = 0; i < batchCount; i++)
            {
                ulong value = 0;

                int start = i * longSize;
                int end = Mathf.Min(start + longSize, count);

                for (int i0 = start; i0 < end; i0++)
                {
                    value <<= byteSizeBit;
                    var encoded = (sbyte)(terrainManager.GetValue(i0) * depth);
                    value |= unchecked((byte)encoded);
                }

                terrain.SilentSetValueAt(i, value);
            }

            terrain.SubmitChanges();
        }

        internal void ReadTerrain()
        {
            if (Elympics.IsServer)
            {
                //Server has authority over terrain
                return;
                //throw new System.InvalidOperationException($"Cannot use {nameof(ReadTerrain)} on server. Server has authority.");
            }

            var count = terrainManager.CellCount;
            var depth = (1 << (terrainManager.bitsPerCell - 1));

            for (int i = 0; i < batchCount; i++)
            {
                ulong value = terrain.GetValueAt(i);

                int start = i * longSize;
                int end = Mathf.Min(start + longSize, count);

                //Reverse order
                for (int i0 = end; i0 > start; i0--)
                {
                    byte encoded = (byte)(value & byteSizeBitMask);
                    var decoded = ((float)unchecked((sbyte) encoded)) / depth;
                    terrainManager.SilentSetValue(i0 - 1, decoded);
                    value >>= byteSizeBit;
                }
            }

            //Probably needs to be moved to Update or something
            terrainManager.RemeshChanges();
        }
    }
}