using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

namespace Util
{
    /// <remarks>No size checks!!!</remarks>
    public class FiniteGrid<T>
    {
        public RectInt Bounds => new RectInt(Vector2Int.zero, size);

        public IEnumerable<T> Content => content;

        public T this[Vector2Int pos] 
        { 
            get => content[PosToIndex(pos)];
            set => content[PosToIndex(pos)] = value;
        }

        public T this[int index]
        {
            get => content[index];
            set => content[index] = value;
        }

        private T[] content;
        private Vector2Int size;
        
        public FiniteGrid(Vector2Int size) : this(size, Enumerable.Repeat(default(T), size.x * size.y).ToArray())
        {
            
        }

        public FiniteGrid(Vector2Int size, T[] content) 
        {
            this.size = size;
            this.content = content;
        }
        
        public int PosToIndex(Vector2Int pos)
        {
            return size.x * pos.y + pos.x;
        }

        public Vector2Int IndexToPos(int idx)
        {
            return new Vector2Int(idx % size.x, idx / size.x);
        }
    }
}