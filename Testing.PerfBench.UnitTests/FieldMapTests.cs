using DataFac.Memory;
using DTOMaker.MemBlox2.Runtime;
using Shouldly;
using System;
using System.Collections.Immutable;
using System.Linq;
using System.Runtime.CompilerServices;
using Xunit;

namespace Testing.PerfBench.UnitTests
{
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
            map.BlockSize.ShouldBe(0);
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
            for (int i = 0; i < count; i++)
            {
                map = map.AllocateFieldBytes("test", fieldSize, out var _);
                string? firstError = map.Errors.FirstOrDefault();
                firstError.ShouldBeNull();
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
            for (int i = 0; i < count; i++)
            {
                map = map.AllocateFieldBytes("test", fieldSize, out var _);
                string? firstError = map.Errors.FirstOrDefault();
                firstError.ShouldBeNull();
            }
            map.BlockSize.ShouldBe(blockSize);
            map.MapBits.Length.ShouldBe(mapBitsLength);
        }

        [Theory]
        [InlineData(64, 1, 64, 1)]
        [InlineData(64, 2, 128, 2)]
        [InlineData(64, 3, 192, 3)]
        [InlineData(64, 4, 256, 4)]
        [InlineData(64, 5, 320, 5)]
        [InlineData(64, 6, 384, 6)]
        [InlineData(64, 7, 448, 7)]
        [InlineData(64, 8, 512, 8)]
        [InlineData(64, 9, 576, 9)]
        [InlineData(64, 10, 640, 10)]
        [InlineData(64, 11, 704, 11)]
        [InlineData(64, 12, 768, 12)]
        [InlineData(64, 13, 832, 13)]
        [InlineData(64, 14, 896, 14)]
        [InlineData(64, 15, 960, 15)]
        [InlineData(64, 16, 1024, 16)]
        [InlineData(1024, 1, 1024, 16)]
        [InlineData(1024, 2, 2048, 32)]
        [InlineData(1024, 3, 3072, 48)]
        [InlineData(1024, 4, 4096, 64)]
        [InlineData(1024, 5, 5120, 80)]
        [InlineData(1024, 6, 6144, 96)]
        [InlineData(1024, 7, 7168, 112)]
        [InlineData(1024, 8, 8192, 128)]
        public void Block64Layout_CheckGrowth(int fieldSize, int count, int blockSize, int mapBitsLength)
        {
            var map = FieldMap.Block64Layout;
            for (int i = 0; i < count; i++)
            {
                map = map.AllocateFieldBytes("test", fieldSize, out var _);
                string? firstError = map.Errors.FirstOrDefault();
                firstError.ShouldBeNull();
            }
            map.BlockSize.ShouldBe(blockSize);
            map.MapBits.Length.ShouldBe(mapBitsLength);
        }

        [Theory]
        [InlineData(1024, 9, 8192, 128)]
        public void Block64Layout_CheckMaxBlockSize(int fieldSize, int count, int blockSize, int mapBitsLength)
        {
            var map = FieldMap.Block64Layout;
            for (int i = 0; i < count; i++)
            {
                map = map.AllocateFieldBytes("test", fieldSize, out var _);
            }
            string? firstError = map.Errors.FirstOrDefault();
            firstError.ShouldBe("Required block size (9216 bytes) is greater than 8192 bytes.");
            map.BlockSize.ShouldBe(blockSize);
            map.MapBits.Length.ShouldBe(mapBitsLength);
        }

    }
}
