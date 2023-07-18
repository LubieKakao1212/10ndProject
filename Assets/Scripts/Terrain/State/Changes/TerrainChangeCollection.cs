using System.Collections.Generic;
using System;

namespace Terrain.State.Changes
{
    public class TerrainChangeCollection
    {
        public IEnumerable<TerrainChange> Changes { get; }

        public int Capacity { get; }

        public int Count 
        {
            get
            {
                if (empty)
                {
                    return 0;
                }
                if (endIndex <= startIndex)
                {
                    //I think this is correct
                    //TODO check if this is correct
                    return Capacity - startIndex + endIndex;
                }
                return endIndex - startIndex;
            } 
        }

        private TerrainChange[] array;
        /// <summary>
        /// Index of first element
        /// </summary>
        private int startIndex;
        /// <summary>
        /// Index after last element
        /// </summary>
        private int endIndex;
        private bool empty;

        public TerrainChangeCollection(int capacity)
        {
            Capacity = capacity;
            empty = true;
            startIndex = 0;
            endIndex = 0;
            array = new TerrainChange[capacity];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns>If after adding this change was over capacity returns oldest change otherwise null</returns>
        public TerrainChange AddChange(TerrainChange change) 
        {
            //TODO Replace with DummyChange
            TerrainChange result = null;
            var count = Count;
            if(count == Capacity)
            {
                result = PopFront();
            }
            PushBack(change);

            return result;
        }

        public void Forget(int count)
        {
            if (Count < count)
            {
                throw new IndexOutOfRangeException($"Cannot forget {count} elemtns, current count is {Count}");
            }

            endIndex -= count;

            if (endIndex < 0)
            {
                endIndex = Count + endIndex;
            }
            
            //Done?
        }

        private TerrainChange PopFront()
        {
            if (empty)
            {
                throw new IndexOutOfRangeException("Collection empty");
            }
            var result = array[startIndex];
            Increment(ref startIndex);
            
            empty = startIndex == endIndex;
            
            return result;
        }

        private void PushBack(TerrainChange change) 
        {
            array[endIndex] = change;
            Increment(ref endIndex);
        }

        private void Increment(ref int value)
        {
            value = (++value) % Capacity;
        }
    }
}