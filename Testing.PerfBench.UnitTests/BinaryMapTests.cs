using DataFac.Memory;
using DTOMaker.Runtime.NetStrux;
using Microsoft.Diagnostics.Runtime;
using Shouldly;
using System;
using System.Collections;
using System.Collections.Immutable;
using System.Runtime.CompilerServices;
using Xunit;

namespace Testing.PerfBench.UnitTests
{
    public enum LayoutAlgo
    {
        Binary, // block size is power of 2, expand *2, alignment by size, first available from front
        Block64, // block size is N * 64, expand +64, alignment by size, first exact fit from front
    }
    public class FieldMap
    {
        private static readonly FieldMap _emptyBinary = new FieldMap(LayoutAlgo.Binary, 1, ImmutableArray.Create<Bits64>(new Bits64(0)));
        private static readonly FieldMap _emptyBlock64 = new FieldMap(LayoutAlgo.Block64, 64, ImmutableArray.Create<Bits64>(new Bits64(0)));
        public static FieldMap BinaryLayout => _emptyBinary;
        public static FieldMap Block64Layout => _emptyBlock64;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int PowerOf2(byte x)
        {
            return 1 << x;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsPowerOf2(int x)
        {
            if (x <= 0) return false;
            int index = 0;
            int value = 1;

            while (index < 31 && value < x)
            {
                value = value * 2;
                index++;
            }

            return x == value;
        }

        public LayoutAlgo Layout { get; }
        public int BlockSize { get; }
        public ImmutableArray<Bits64> MapBits { get; }
        private FieldMap(LayoutAlgo layout, int blockSize, ImmutableArray<Bits64> mapBits)
        {
            Layout = layout;
            BlockSize = blockSize;
            MapBits = mapBits;
        }

        private static bool GetBit(ImmutableArray<Bits64> mapBits, int offset)
        {
            int group = offset >> 6;
            int index = offset & 0x3F;
            return mapBits[group].GetBit(index);
        }

        private static bool Find(ImmutableArray<Bits64> mapBits, int blockSize, int length, out int available)
        {
            for (int offset = 0; (offset + length) <= blockSize; offset += length)
            {
                bool occupied = false;
                for (int inner = 0; inner < length; inner++)
                {
                    int index = offset + inner;
                    occupied = occupied || GetBit(mapBits, index);
                }
                if (!occupied)
                {
                    available = offset;
                    return true;
                }
            }
            available = -1;
            return false;
        }

        private static (ImmutableArray<Bits64> mapBits, int blockSize) Grow(ImmutableArray<Bits64> mapBits, int blockSize, LayoutAlgo layout)
        {
            // calc new block size
            int newBlockSize = layout switch
            { 
                LayoutAlgo.Binary => blockSize * 2,
                LayoutAlgo.Block64 => blockSize switch
                {
                    < 1024 => blockSize + 64,
                    < 4096 => blockSize + 256,
                    _ => blockSize + 1024,
                },
                _ => throw new ArgumentOutOfRangeException(nameof(layout), layout, null)
            };

            // extend mapbits to match new block size
            int newMapBitsLength = ((newBlockSize - 1) / 64) + 1;
            int extendDiff = newMapBitsLength - mapBits.Length;
            if (extendDiff > 0)
                return (mapBits.AddRange(new Bits64[extendDiff]), newBlockSize);
            else
                return (mapBits, newBlockSize);
        }

        private static ImmutableArray<Bits64> Take(ImmutableArray<Bits64> mapBits, int start, int length)
        {
            var builder = mapBits.ToBuilder();
            for (int i = 0; i < length; i++)
            {
                int offset = start + i;
                int group = offset >> 6;
                int index = offset & 0x3F;
                var oldBits = builder[group];
                var newBits = oldBits.SetBit(index, true);
                builder[group] = newBits;
            }
            return builder.ToImmutable();
        }

        public (FieldMap newMap, string? error) AddField(int length)
        {
            if (length <= 0) return (this, $"Invalid length: {length}");
            if (length > 64) return (this, $"Invalid length: {length}");
            if (!IsPowerOf2(length)) return (this, $"Invalid length: {length}");

            var newBlockSize = BlockSize;
            var newMapBits = MapBits;

            // find vacant
            int offset = 0;
            while (!Find(newMapBits, newBlockSize, length, out offset))
            {
                // grow map
                (newMapBits, newBlockSize) = Grow(newMapBits, newBlockSize, Layout);
            }

            // reserve
            newMapBits = Take(newMapBits, offset, length);

            var newMap = new FieldMap(Layout, newBlockSize, newMapBits);
            return (newMap, null);
        }
    }
    public class FieldMapTests
    {
        [Theory]
        [InlineData(0, false)]
        [InlineData(1, true)]
        [InlineData(2, true)]
        [InlineData(3, false)]
        [InlineData(4, true)]
        [InlineData(8, true)]
        [InlineData(1024 * 1024 * 256, true)]
        [InlineData(1024 * 1024 * 512, true)]
        [InlineData(1024 * 1024 * 1024, true)]
        [InlineData(int.MaxValue, false)]
        public void IsPowerOf2(int value, bool expected)
        {
            bool result = FieldMap.IsPowerOf2(value);
            result.ShouldBe(expected);
        }

        [Theory]
        [InlineData(0, 1)]
        [InlineData(1, 2)]
        [InlineData(20, 1024 * 128 * 8)]
        [InlineData(29, 1024 * 1024 * 512)]
        [InlineData(30, 1024 * 1024 * 1024)]
        public void PowerOf2(byte value, int expected)
        {
            int result = FieldMap.PowerOf2(value);
            result.ShouldBe(expected);
            FieldMap.IsPowerOf2(result).ShouldBeTrue();
        }

        [Fact]
        public void CreateBinaryStrategy()
        {
            var map = FieldMap.BinaryLayout;
            map.BlockSize.ShouldBe(1);
        }

        [Fact]
        public void CreateBlock64Strategy()
        {
            var map = FieldMap.Block64Layout;
            map.BlockSize.ShouldBe(64);
        }

        [Theory]
        [InlineData(1, 1, 1, 1)]
        [InlineData(1, 8, 8, 1)]
        [InlineData(8, 1, 8, 1)]
        [InlineData(8, 8, 64, 1)]
        [InlineData(16, 8, 128, 2)]
        [InlineData(32, 32, 1024, 16)]
        [InlineData(64, 16, 1024, 16)]
        public void BinaryLayout_AddFields(int fieldSize, int count, int blockSize, int mapBitsLength)
        {
            var map = FieldMap.BinaryLayout;
            string? error = null;
            for (int i = 0; i < count; i++)
            {
                (map, error) = map.AddField(fieldSize);
                error.ShouldBeNull();
            }
            map.BlockSize.ShouldBe(blockSize);
            map.MapBits.Length.ShouldBe(mapBitsLength);
        }

        [Theory]
        [InlineData(1, 1, 64, 1)]
        [InlineData(1, 8, 64, 1)]
        [InlineData(8, 1, 64, 1)]
        [InlineData(8, 8, 64, 1)]
        [InlineData(16, 8, 128, 2)]
        [InlineData(32, 32, 1024, 16)]
        [InlineData(64, 16, 1024, 16)]
        public void Block64Layout_AddFields(int fieldSize, int count, int blockSize, int mapBitsLength)
        {
            var map = FieldMap.Block64Layout;
            string? error = null;
            for (int i = 0; i < count; i++)
            {
                (map, error) = map.AddField(fieldSize);
                error.ShouldBeNull();
            }
            map.BlockSize.ShouldBe(blockSize);
            map.MapBits.Length.ShouldBe(mapBitsLength);
        }

    }

    public class BinaryMapTests
    {
        [Theory]
        [InlineData(0, 1)]
        [InlineData(1, 2)]
        [InlineData(20, 1024 * 128 * 8)]
        [InlineData(29, 1024 * 1024 * 512)]
        [InlineData(30, 1024 * 1024 * 1024)]
        public void PowerOf2(sbyte value, int expected)
        {
            int result = BinaryMap.PowerOf2(value);
            result.ShouldBe(expected);
        }

        [Fact]
        public void Create()
        {
            var map = BinaryMap.Empty;
            map.SizeInBits.ShouldBe(8);
            map.State.ShouldBe(Fill.Zero);
        }

        [Fact]
        public void CreateAndAdd1Bit()
        {
            var map = BinaryMap.Empty;
            int offset;
            map.SizeInBits.ShouldBe(8);
            map.State.ShouldBe(Fill.Zero);
            {
                (map, offset) = map.AssignField(1);
                map.SizeInBits.ShouldBe(8);
                map.State.ShouldBe(Fill.Part);
                offset.ShouldBe(0);
            }
        }

        [Fact]
        public void CreateAndAdd8Bits()
        {
            var map = BinaryMap.Empty;
            int offset;
            map.SizeInBits.ShouldBe(8);
            map.State.ShouldBe(Fill.Zero);
            for (int i = 0; i < 8; i++)
            {
                (map, offset) = map.AssignField(1);
                map.SizeInBits.ShouldBe(8);
                offset.ShouldBe(i);
            }
            map.State.ShouldBe(Fill.Full);
        }

        [Fact]
        public void CreateAndAutoExpand()
        {
            var map = BinaryMap.Empty;
            int offset;
            map.SizeInBits.ShouldBe(8);
            map.Sizes.ShouldBe((1, 0));
            {
                // add a 1 bit field
                (map, offset) = map.AssignField(1);
                map.SizeInBits.ShouldBe(8);
                map.Sizes.ShouldBe((1, 0));
                map.State.ShouldBe(Fill.Part);
                offset.ShouldBe(0);
            }
            {
                // add a 4 bit field
                (map, offset) = map.AssignField(4);
                map.SizeInBits.ShouldBe(8);
                map.State.ShouldBe(Fill.Part);
                offset.ShouldBe(4);
            }
            {
                // add a 2 bit field
                (map, offset) = map.AssignField(2);
                map.SizeInBits.ShouldBe(8);
                map.State.ShouldBe(Fill.Part);
                offset.ShouldBe(2);
            }
            {
                // add a 1 bit field
                (map, offset) = map.AssignField(1);
                map.SizeInBits.ShouldBe(8);
                map.State.ShouldBe(Fill.Full);
                offset.ShouldBe(1);
            }
            {
                // add a 1 byte field
                (map, offset) = map.AssignField(8);
                map.SizeInBits.ShouldBe(16);
                map.State.ShouldBe(Fill.Full);
                offset.ShouldBe(8);
            }
        }
    }

    public class BlockMapBuilderTests
    {
        [Fact]
        public void Create()
        {
            var blockMap = BlockMap.Empty;
            blockMap.BlockSize.ShouldBe(0);
            blockMap.Fields.Length.ShouldBe(0);
            blockMap.IsValid(true).ShouldBeTrue();
        }

        [Fact]
        public void Define_FieldDef_Simple()
        {
            BlockMap blockMap = BlockMap.Empty
                .AddField<Int64>()
                .AddField<bool>()
                .AddField<Int64>()
                ;

            blockMap.IsValid(true).ShouldBeTrue();
            blockMap.Fields.Length.ShouldBe(3);

            var field0 = blockMap.Fields[0];
            field0.ValueOffset.ShouldBe(0);
            field0.ValueLength.ShouldBe(8);

            var field1 = blockMap.Fields[1];
            field1.ValueOffset.ShouldBe(8);
            field1.ValueLength.ShouldBe(1);

            var field2 = blockMap.Fields[2];
            field2.ValueOffset.ShouldBe(16);
            field2.ValueLength.ShouldBe(8);

            blockMap.BlockSize.ShouldBe(32);
        }

        [Fact]
        public void Define_FieldDef()
        {
            BlockMap blockMap = BlockMap.Empty
                .AddField<bool>()
                .AddField<byte>()
                .AddField<sbyte>()
                .AddField<int>()
                .AddField<long>()
                .AddField<string>()
                .AddField<float>()
                ;

            blockMap.IsValid(true).ShouldBeTrue();
            blockMap.Fields.Length.ShouldBe(7);

            var field0 = blockMap.Fields[0];
            field0.ValueOffset.ShouldBe(0);
            field0.ValueLength.ShouldBe(1);

            var field1 = blockMap.Fields[1];
            field1.ValueOffset.ShouldBe(1);
            field1.ValueLength.ShouldBe(1);

            var field2 = blockMap.Fields[2];
            field2.ValueOffset.ShouldBe(2);
            field2.ValueLength.ShouldBe(1);

            var field3 = blockMap.Fields[3];
            field3.ValueOffset.ShouldBe(4);
            field3.ValueLength.ShouldBe(4);

            var field4 = blockMap.Fields[4];
            field4.ValueOffset.ShouldBe(8);
            field4.ValueLength.ShouldBe(8);

            var field5 = blockMap.Fields[5];
            field5.ValueOffset.ShouldBe(64);
            field5.ValueLength.ShouldBe(64);

            var field6 = blockMap.Fields[6];
            field6.ValueOffset.ShouldBe(16);
            field6.ValueLength.ShouldBe(4);

            blockMap.BlockSize.ShouldBe(128);
        }

    }
}
