using DataFac.Memory;
using DataFac.UnsafeHelpers;
using DTOMaker.Models;
using System;

using DTOMaker.MemBlox2.Runtime;
using DTOMaker.Runtime;

namespace MyOrg.Models
{
    [Entity("64a396f7-67f5-4c60-b33d-f907cc67b5d5")]
    public interface IMyDTO : IEntityBase
    {
    }
}

namespace MyOrg.Models.MemBlox2
{

    public sealed partial class MyDTO : DTOMaker.MemBlox2.Runtime.EntityBase, IMyDTO, IEquatable<MyDTO>, IBinarySerializable<MyDTO>
    {
        private static readonly string? RegistrationError = RegisterConcreteEntity<IMyDTO, MyDTO>();
        private static readonly EntityRegistration Registration = GetRegistration<IMyDTO>();
        // ==================== fields begin ========================================
        private BlockB000 _block = default;
        private static readonly FieldMap Field000_Map = FieldMap.Empty.InitBlock<BlockB000>(Registration.BlockSize);
        // -------------------- fields end ----------------------------------------
        private static readonly FieldMap Field999_Map = Field000_Map;
        private static readonly string? FirstMapError = Field999_Map.GetFirstError(RegistrationError);
        public new static readonly int BlockLength = Field999_Map.BlockSize;
        public new static readonly int BlockOffset = EntityBase.TotalLength;
        public new static readonly int TotalLength = BlockOffset + BlockLength;
        private static readonly EntityCtorInfo CtorInfo = new EntityCtorInfo(Registration.EntityId, TotalLength);
        // ==================== fields end ========================================
        protected override IEntityBase OnShallowCopy() => new MyDTO(this);
        public MyDTO() : base(CtorInfo)
        {
            EnsureTypeInitialised<MyDTO>(FirstMapError);
        }
        public MyDTO(ReadOnlySpan<byte> source) : base(CtorInfo, source)
        {
            EnsureTypeInitialised<MyDTO>(FirstMapError);
            _block.TryRead(source.Slice(BlockOffset, BlockLength));
        }
        public MyDTO(MyDTO source) : base(CtorInfo, source)
        {
            EnsureTypeInitialised<MyDTO>(FirstMapError);
            _block = source._block;
        }
        protected override void OnDeserialize(ReadOnlySpan<byte> source)
        {
            base.OnDeserialize(source);
            _block.TryRead(source.Slice(BlockOffset, BlockLength));
        }
        protected override void OnSerialize(Span<byte> target)
        {
            base.OnSerialize(target);
            _block.WriteTo(0, BlockLength, target.Slice(BlockOffset, BlockLength));
        }
        public static MyDTO DeserializeFrom(ReadOnlySpan<byte> source)
        {
            return new MyDTO(source);
        }
        public bool Equals(MyDTO? other)
        {
            if (ReferenceEquals(this, other)) return true;
            if (other is null) return false;
            if (!base.Equals(other)) return false;
            if (!_block.Equals(other._block)) return false;
            return true;
        }
        public override bool Equals(object? obj) => obj is MyDTO other && Equals(other);
        private int CalcHashCode()
        {
            HashCode hasher = new();
            hasher.Add(base.GetHashCode());
            hasher.Add(typeof(MyDTO));
#if NET6_0_OR_GREATER
            hasher.AddBytes(BlockHelper.AsReadOnlySpan(ref _block));
#else
            var span = BlockHelper.AsReadOnlySpan(ref _block);
            for (int i = 0; i < span.Length; i++)
                hasher.Add(span[i]);
#endif
            return hasher.ToHashCode();
        }
        private int? _hashCode = null;
        public override int GetHashCode()
        {
            if (_hashCode.HasValue) return _hashCode.Value;
            if (!_frozen) return CalcHashCode();
            _hashCode = CalcHashCode();
            return _hashCode.Value;
        }
    }
}