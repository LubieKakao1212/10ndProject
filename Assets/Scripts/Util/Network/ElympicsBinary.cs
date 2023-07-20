using Elympics;
using System;
using System.IO;

namespace Util.Network
{
    /// <summary>
    /// Do not use <see cref"ElympicsVar{T}.Value"/> on an instance of this class
    /// </summary>
    public class ElympicsBinary : ElympicsVar<ElympicsBinary.Data>
    {
        /*/// <summary>
        /// Amount of data in bytes
        /// </summary>
        public int Count { get; }*/
        public int LCount { get; }

        private ulong[] data2;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataCount">In bytes</param>
        public ElympicsBinary(int dataCountInLongs, bool enabledSynchronization = true) : base(new Data(dataCountInLongs), enabledSynchronization, new EqualityComparer())
        {
            data2 = new ulong[dataCountInLongs];
            LCount = dataCountInLongs;
        }
        
        public ulong GetValueAt(int idx)
        {
            return data2[idx];
        }

        public void SilentSetValueAt(int idx, ulong data)
        {
            data2[idx] = data;
        }

        public void SubmitChanges()
        {
            var d = new Data(LCount);//GetDataWithDirty(true);
            data2.CopyTo(d.data, 0);

            Value = d;
        }

        public override void Serialize(BinaryWriter bw)
        {
            for (int i = 0; i < LCount; i++)
            {
                bw.Write(Value.data[i]);
            }

            Value = GetDataWithDirty(false);
        }

        public override void Deserialize(BinaryReader br, bool ignoreTolerance = false)
        {
            base.Deserialize(br, ignoreTolerance);

            Value.data.CopyTo(data2, 0);
        }

        //TODO optimise for memory
        protected override Data DeserializeInternal(BinaryReader br)
        {
            var dataOut = new Data(LCount);
            for (int i = 0; i < LCount; i++) 
            {
                dataOut.data[i] = br.ReadUInt64();
            }

            return dataOut;
        }

        private Data GetDataWithDirty(bool dirty)
        {
            var d = Value;
            d.dirty = dirty;

            return d;
        }

        public struct Data : IEquatable<Data>
        {
            internal ulong[] data { get; private set; }

            internal bool dirty;

            public Data(int sizeInLongs)
            {
                data = new ulong[sizeInLongs];
                dirty = false;
            }

            internal Data(ulong[] data)
            {
                this.data = data;
                dirty = false;
            }

            public bool Equals(Data other)
            {
                /*return false;
                //Should be good enough for now
                return !dirty;*/

                
                if (data.Length != other.data.Length)
                {
                    return false;
                }
                for (int i = 0; i < data.Length; i++)
                {
                    if (data[i] != other.data[i])
                    {
                        return false;
                    }
                }
                return true;
            }
        }

        private class EqualityComparer : ElympicsVarEqualityComparer<Data>
        {
            public EqualityComparer() : base(0f)
            {

            }

            protected override float Distance(Data a, Data b)
            {
                return a.Equals(b) ? 0f : 1f;
            }
        }

    }
}
