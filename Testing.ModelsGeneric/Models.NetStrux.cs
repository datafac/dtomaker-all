using DataFac.Memory;
using DataFac.UnsafeHelpers;
using DTOMaker.MemBlox2.Runtime;
using DTOMaker.Models;
using DTOMaker.Runtime;
using System;
using System.IO;
using static System.Net.Mime.MediaTypeNames;

namespace Testing.ModelsGeneric.MemBlox2;

public abstract partial class CoupleBase : EntityBase, ICoupleBase, IEquatable<CoupleBase>, IBinarySerializable<CoupleBase>
{
    private static readonly string? RegistrationError = RegisterAbstractEntity<ICoupleBase, CoupleBase>();

    // ==================== fields begin ========================================
    private BlockB000 _block = default;
    private static readonly FieldMap Field000_Map = FieldMap.Empty.InitBlock<BlockB000>(GetRegisteredBlockSize<ICoupleBase>());

    // -------------------- fields end ----------------------------------------
    private static readonly FieldMap Field999_Map = Field000_Map;
    private static readonly string? FirstMapError = Field999_Map.GetFirstError(RegistrationError);
    public new static readonly int BlockLength = Field999_Map.BlockSize;
    public new static readonly int BlockOffset = EntityBase.TotalLength;
    public new static readonly int TotalLength = BlockOffset + BlockLength;

    // ==================== fields end ========================================

    protected CoupleBase(Guid extEntId) : base(extEntId)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(CoupleBase), FirstMapError);
    }
    protected CoupleBase(Guid extEntId, ReadOnlySpan<byte> source) : base(extEntId, source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(CoupleBase), FirstMapError);
        _block.TryRead(source.Slice(BlockOffset, BlockLength));
    }

    protected CoupleBase(CoupleBase source) : base(source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(CoupleBase), FirstMapError);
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

    public static CoupleBase DeserializeFrom(ReadOnlySpan<byte> source)
    {
        var extEntId = GetHeader(source).ExtEntId;
        // todo check eeid is registered
        return extEntId.ToString("D") switch
        {
            MyCoupleA.ExtEntIdConst => new MyCoupleA(source),
            _ => throw new InvalidDataException($"Unexpected entity id: {extEntId}")
        };
    }

    public bool Equals(CoupleBase? other)
    {
        if (ReferenceEquals(this, other)) return true;
        if (other is null) return false;
        if (!base.Equals(other)) return false;
        if (!_block.Equals(other._block)) return false;
        return true;
    }

    public override bool Equals(object? obj) => obj is CoupleBase other && Equals(other);
    public override int GetHashCode()
    {
        HashCode hasher = new();
        hasher.Add(base.GetHashCode());
        hasher.Add(typeof(CoupleBase));
        hasher.AddBytes(BlockHelper.AsReadOnlySpan(ref _block));
        return hasher.ToHashCode();
    }
}

public abstract partial class Couple<T1, T2> : CoupleBase, ICouple<T1, T2>, IEquatable<Couple<T1, T2>>, IBinarySerializable<Couple<T1, T2>>
{
    private static readonly string? RegistrationError = RegisterAbstractEntity<ICouple<T1, T2>, Couple<T1, T2>>();

    // ==================== fields begin ========================================
    private BlockB064 _block = default;
    private static readonly FieldMap Field000_Map = FieldMap.Empty.InitBlock<BlockB064>(GetRegisteredBlockSize<ICouple<T1, T2>>());

    // -------------------- Field001 ----------------------------------------
    private static readonly int? Field001_Size = null; // todo generated
    private static readonly FieldMap Field001_Map = Field000_Map.AddField<T1>("Item1", Field001_Size);
    private static readonly FieldDefn<T1> Field001_Def = (FieldDefn<T1>)Field001_Map.GetLastField();

    public T1 Item1
    {
        get => Field001_Def.ReadFromSpan(BlockHelper.AsReadOnlySpan(ref _block));
        set => Field001_Def.WriteToSpan(BlockHelper.AsWritableSpan(ref _block), IfNotFrozen(value));
    }

    // -------------------- Field002 ----------------------------------------
    private static readonly int? Field002_Size = 32; // todo generated
    private static readonly FieldMap Field002_Map = Field001_Map.AddField<T2>("Item2", Field002_Size);
    private static readonly FieldDefn<T2> Field002_Def = (FieldDefn<T2>)Field002_Map.GetLastField();

    public T2 Item2
    {
        get => Field002_Def.ReadFromSpan(BlockHelper.AsReadOnlySpan(ref _block));
        set => Field002_Def.WriteToSpan(BlockHelper.AsWritableSpan(ref _block), IfNotFrozen(value));
    }

    // -------------------- fields end ----------------------------------------
    private static readonly FieldMap Field999_Map = Field002_Map;
    private static readonly string? FirstMapError = Field999_Map.GetFirstError(RegistrationError);
    public new static readonly int BlockLength = Field999_Map.BlockSize;
    public new static readonly int BlockOffset = CoupleBase.TotalLength;
    public new static readonly int TotalLength = BlockOffset + BlockLength;

    // ==================== fields end ========================================

    protected Couple(Guid extEntId) : base(extEntId)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(Couple<T1, T2>), FirstMapError);
    }
    protected Couple(Guid extEntId, ReadOnlySpan<byte> source) : base(extEntId, source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(Couple<T1, T2>), FirstMapError);
        _block.TryRead(source.Slice(BlockOffset, BlockLength));
    }

    protected Couple(Couple<T1, T2> source) : base(source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(Couple<T1, T2>), FirstMapError);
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

    public static Couple<T1, T2> DeserializeFrom(ReadOnlySpan<byte> source)
    {
        throw new InvalidOperationException($"Cannot deserialize abstract generic type");
    }

    public bool Equals(Couple<T1, T2>? other)
    {
        if (ReferenceEquals(this, other)) return true;
        if (other is null) return false;
        if (!base.Equals(other)) return false;
        if (!_block.Equals(other._block)) return false;
        return true;
    }

    public override bool Equals(object? obj) => obj is Couple<T1, T2> other && Equals(other);
    public override int GetHashCode()
    {
        HashCode hasher = new();
        hasher.Add(base.GetHashCode());
        hasher.Add(typeof(Couple<T1, T2>));
        hasher.AddBytes(BlockHelper.AsReadOnlySpan(ref _block));
        return hasher.ToHashCode();
    }
}

public sealed partial class MyCoupleA : Couple<int, string>, IMyCoupleA, IEquatable<MyCoupleA>, IBinarySerializable<MyCoupleA>
{
    public const string ExtEntIdConst = "a88982ff-d139-4e7f-b49d-45c43be26789"; // todo generated
    private static readonly string? RegistrationError = RegisterConcreteEntity<IMyCoupleA, MyCoupleA>();
    private static readonly Guid ExtEntId = GetRegisteredEntityId<IMyCoupleA>();

    // ==================== fields begin ========================================
    private BlockB000 _block = default;
    private static readonly FieldMap Field000_Map = FieldMap.Empty.InitBlock<BlockB000>(GetRegisteredBlockSize<IMyCoupleA>());

    // -------------------- fields end ----------------------------------------
    private static readonly FieldMap Field999_Map = Field000_Map;
    private static readonly string? FirstMapError = Field999_Map.GetFirstError(RegistrationError);
    public new static readonly int BlockLength = Field999_Map.BlockSize;
    public new static readonly int BlockOffset = Couple<int, string>.TotalLength;
    public new static readonly int TotalLength = BlockOffset + BlockLength;

    // ==================== fields end ========================================

    protected override IEntityBase OnShallowCopy() => new MyCoupleA(this);

    public MyCoupleA() : base(MyCoupleA.ExtEntId)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(MyCoupleA), FirstMapError);
    }
    public MyCoupleA(ReadOnlySpan<byte> source) : base(MyCoupleA.ExtEntId, source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(MyCoupleA), FirstMapError);
        _block.TryRead(source.Slice(BlockOffset, BlockLength));
    }

    public MyCoupleA(MyCoupleA source) : base(source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(MyCoupleA), FirstMapError);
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

    protected override ReadOnlyMemory<byte> OnOuterSerialize()
    {
        Memory<byte> buffer = new byte[TotalLength];
        OnSerialize(buffer.Span);
        return buffer;
    }

    public static MyCoupleA DeserializeFrom(ReadOnlySpan<byte> source)
    {
        return new MyCoupleA(source);
    }

    public bool Equals(MyCoupleA? other)
    {
        if (ReferenceEquals(this, other)) return true;
        if (other is null) return false;
        if (!base.Equals(other)) return false;
        if (!_block.Equals(other._block)) return false;
        return true;
    }

    public override bool Equals(object? obj) => obj is MyCoupleA other && Equals(other);
    public override int GetHashCode()
    {
        HashCode hasher = new();
        hasher.Add(base.GetHashCode());
        hasher.Add(typeof(MyCoupleA));
        hasher.AddBytes(BlockHelper.AsReadOnlySpan(ref _block));
        return hasher.ToHashCode();
    }
}

public sealed partial class MyCoupleB : EntityBase, IMyCoupleB, IEquatable<MyCoupleB>, IBinarySerializable<MyCoupleB>
{
    //public const string ExtEntIdConst = "25326b48-cfd3-4119-b55d-65127b3c444e"; // todo generated
    //private static readonly Guid ExtEntId = new Guid(ExtEntIdConst);
    private static readonly string? RegistrationError = RegisterConcreteEntity<IMyCoupleB, MyCoupleB>();
    private static readonly Guid ExtEntId = GetRegisteredEntityId<IMyCoupleB>();

    // ==================== fields begin ========================================
    private BlockB064 _block = default;
    private static readonly FieldMap Field000_Map = FieldMap.Empty.InitBlock<BlockB064>(GetRegisteredBlockSize<IMyCoupleB>());

    // -------------------- Field001 ----------------------------------------
    private static readonly int? Field001_Size = null; // todo generated
    private static readonly FieldMap Field001_Map = Field000_Map.AddField<IPackable<ICouple<int, string>>>("Item1", Field001_Size);
    private static readonly FieldDefn<IPackable<ICouple<int, string>>> Field001_Def = (FieldDefn<IPackable<ICouple<int, string>>>)Field001_Map.GetLastField();

    public IPackable<ICouple<int, string>> Pair
    {
        get => Field001_Def.ReadFromSpan(BlockHelper.AsReadOnlySpan(ref _block));
        set => Field001_Def.WriteToSpan(BlockHelper.AsWritableSpan(ref _block), IfNotFrozen(value));
    }

    // -------------------- fields end ----------------------------------------
    private static readonly FieldMap Field999_Map = Field001_Map;
    private static readonly string? FirstMapError = Field999_Map.GetFirstError(RegistrationError);
    public new static readonly int BlockLength = Field999_Map.BlockSize;
    public new static readonly int BlockOffset = EntityBase.TotalLength;
    public new static readonly int TotalLength = BlockOffset + BlockLength;

    // ==================== fields end ========================================

    protected override IEntityBase OnShallowCopy() => new MyCoupleB(this);

    public MyCoupleB() : base(MyCoupleB.ExtEntId)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(MyCoupleB), FirstMapError);
    }
    public MyCoupleB(ReadOnlySpan<byte> source) : base(MyCoupleB.ExtEntId, source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(MyCoupleB), FirstMapError);
        _block.TryRead(source.Slice(BlockOffset, BlockLength));
    }

    public MyCoupleB(MyCoupleB source) : base(source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(MyCoupleB), FirstMapError);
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

    protected override ReadOnlyMemory<byte> OnOuterSerialize()
    {
        Memory<byte> buffer = new byte[TotalLength];
        OnSerialize(buffer.Span);
        return buffer;
    }

    public static MyCoupleB DeserializeFrom(ReadOnlySpan<byte> source)
    {
        return new MyCoupleB(source);
    }

    public bool Equals(MyCoupleB? other)
    {
        if (ReferenceEquals(this, other)) return true;
        if (other is null) return false;
        if (!base.Equals(other)) return false;
        if (!_block.Equals(other._block)) return false;
        return true;
    }

    public override bool Equals(object? obj) => obj is MyCoupleB other && Equals(other);
    public override int GetHashCode()
    {
        HashCode hasher = new();
        hasher.Add(base.GetHashCode());
        hasher.Add(typeof(MyCoupleB));
        hasher.AddBytes(BlockHelper.AsReadOnlySpan(ref _block));
        return hasher.ToHashCode();
    }
}
