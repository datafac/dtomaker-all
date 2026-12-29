using DataFac.Memory;
using DataFac.UnsafeHelpers;
using DTOMaker.MemBlox2.Runtime;
using DTOMaker.Models;
using DTOMaker.Runtime;
using System;
using System.IO;

namespace Testing.ModelsPolymorphic.MemBlox2;

public abstract partial class NumberBase : EntityBase, INumberBase, IEquatable<NumberBase>, IBinarySerializable<NumberBase>
{
    //public const string ExtEntIdConst = "ae3a863c-25e0-4f6f-8d1f-db5b52f2ec0c"; // todo generated
    //private static readonly Guid ExtEntId = new Guid(ExtEntIdConst);
    private static readonly string? RegistrationError = RegisterAbstractEntity<INumberBase, NumberBase>();

    // ==================== fields begin ========================================
    private BlockB000 _block = default;
    private static readonly FieldMap Field000_Map = FieldMap.Empty.InitBlock<BlockB000>(GetRegisteredBlockSize<INumberBase>());

    // -------------------- fields end ----------------------------------------
    private static readonly FieldMap Field999_Map = Field000_Map;
    private static readonly string? FirstMapError = Field999_Map.GetFirstError(RegistrationError);
    public new static readonly int BlockLength = Field999_Map.BlockSize;
    public new static readonly int BlockOffset = EntityBase.TotalLength;
    public new static readonly int TotalLength = BlockOffset + BlockLength;

    // ==================== fields end ========================================

    protected NumberBase(Guid extEntId) : base(extEntId)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(NumberBase), FirstMapError);
    }
    protected NumberBase(Guid extEntId, ReadOnlySpan<byte> source) : base(extEntId, source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(NumberBase), FirstMapError);
        _block.TryRead(source.Slice(BlockOffset, BlockLength));
    }
    protected NumberBase(NumberBase source) : base(source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(NumberBase), FirstMapError);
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

    public static NumberBase DeserializeFrom(ReadOnlySpan<byte> source)
    {
        var extEntId = GetHeader(source).ExtEntId;
        return extEntId.ToString("D") switch
        {
            FloatNumber.ExtEntIdConst => new FloatNumber(source),
            WholeNumber.ExtEntIdConst => new WholeNumber(source),
            _ => throw new InvalidDataException($"Unexpected entity id: {extEntId}")
        };
    }

    public bool Equals(NumberBase? other)
    {
        if (ReferenceEquals(this, other)) return true;
        if (other is null) return false;
        if (!base.Equals(other)) return false;
        return true;
    }

    public override bool Equals(object? obj) => obj is NumberBase other && Equals(other);
    public override int GetHashCode()
    {
        HashCode hasher = new();
        hasher.Add(base.GetHashCode());
        hasher.Add(typeof(NumberBase));
        return hasher.ToHashCode();
    }
}

public sealed partial class FloatNumber : NumberBase, IFloatNumber, IEquatable<FloatNumber>, IBinarySerializable<FloatNumber>
{
    public const string ExtEntIdConst = "9b7cfc0b-a7ad-4179-8d43-d321885ff84a"; // todo generated
    //private static readonly Guid ExtEntId = new Guid(ExtEntIdConst);
    private static readonly string? RegistrationError = RegisterConcreteEntity<IFloatNumber, FloatNumber>();
    private static readonly Guid ExtEntId = GetRegisteredEntityId<IFloatNumber>();

    // ==================== fields begin ========================================
    private BlockB008 _block = default;
    private static readonly FieldMap Field000_Map = FieldMap.Empty.InitBlock<BlockB008>(GetRegisteredBlockSize<IFloatNumber>());

    // -------------------- Field001 ----------------------------------------
    private static readonly int? Field001_Size = null; // todo generated
    private static readonly FieldMap Field001_Map = Field000_Map.AddField<Double>("Value", Field001_Size);
    private static readonly FieldDefn<Double> Field001_Def = (FieldDefn<Double>)Field001_Map.GetLastField();

    public Double Value
    {
        get => Field001_Def.ReadFromSpan(BlockHelper.AsReadOnlySpan(ref _block));
        set => Field001_Def.WriteToSpan(BlockHelper.AsWritableSpan(ref _block), IfNotFrozen(value));
    }

    // -------------------- fields end ----------------------------------------
    private static readonly FieldMap Field999_Map = Field001_Map;
    private static readonly string? FirstMapError = Field999_Map.GetFirstError(RegistrationError);
    public new static readonly int BlockLength = Field999_Map.BlockSize;
    public new static readonly int BlockOffset = NumberBase.TotalLength;
    public new static readonly int TotalLength = BlockOffset + BlockLength;

    // ==================== fields end ========================================

    protected override IEntityBase OnShallowCopy() => new FloatNumber(this);

    public FloatNumber() : base(FloatNumber.ExtEntId)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(FloatNumber), FirstMapError);
    }
    public FloatNumber(ReadOnlySpan<byte> source) : base(FloatNumber.ExtEntId, source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(FloatNumber), FirstMapError);
        _block.TryRead(source.Slice(BlockOffset, BlockLength));
    }
    public FloatNumber(FloatNumber source) : base(source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(FloatNumber), FirstMapError);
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

    public static FloatNumber DeserializeFrom(ReadOnlySpan<byte> source)
    {
        return new FloatNumber(source);
    }

    public bool Equals(FloatNumber? other)
    {
        if (ReferenceEquals(this, other)) return true;
        if (other is null) return false;
        if (!base.Equals(other)) return false;
        if (!_block.Equals(other._block)) return false;
        return true;
    }

    public override bool Equals(object? obj) => obj is FloatNumber other && Equals(other);
    public override int GetHashCode()
    {
        HashCode hasher = new();
        hasher.Add(base.GetHashCode());
        hasher.Add(typeof(FloatNumber));
        hasher.AddBytes(BlockHelper.AsReadOnlySpan(ref _block));
        return hasher.ToHashCode();
    }
}

public sealed partial class WholeNumber : NumberBase, IWholeNumber, IEquatable<WholeNumber>, IBinarySerializable<WholeNumber>
{
    public const string ExtEntIdConst = "ae36fa62-5a62-4ed5-8a8b-b26a4601fdb5"; // todo generated
    //private static readonly Guid ExtEntId = new Guid(ExtEntIdConst);
    private static readonly string? RegistrationError = RegisterConcreteEntity<IWholeNumber, WholeNumber>();
    private static readonly Guid ExtEntId = GetRegisteredEntityId<IWholeNumber>();

    // ==================== fields begin ========================================
    private BlockB008 _block = default;
    private static readonly FieldMap Field000_Map = FieldMap.Empty.InitBlock<BlockB008>(GetRegisteredBlockSize<IWholeNumber>());

    // -------------------- Field001 ----------------------------------------
    private static readonly int? Field001_Size = null; // todo generated
    private static readonly FieldMap Field001_Map = Field000_Map.AddField<Int64>("Value", Field001_Size);
    private static readonly FieldDefn<Int64> Field001_Def = (FieldDefn<Int64>)Field001_Map.GetLastField();

    public Int64 Value
    {
        get => Field001_Def.ReadFromSpan(BlockHelper.AsReadOnlySpan(ref _block));
        set => Field001_Def.WriteToSpan(BlockHelper.AsWritableSpan(ref _block), IfNotFrozen(value));
    }

    // -------------------- fields end ----------------------------------------
    private static readonly FieldMap Field999_Map = Field001_Map;
    private static readonly string? FirstMapError = Field999_Map.GetFirstError(RegistrationError);
    public new static readonly int BlockLength = Field999_Map.BlockSize;
    public new static readonly int BlockOffset = NumberBase.TotalLength;
    public new static readonly int TotalLength = BlockOffset + BlockLength;

    // ==================== fields end ========================================

    protected override IEntityBase OnShallowCopy() => new WholeNumber(this);

    public WholeNumber() : base(WholeNumber.ExtEntId)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(WholeNumber), FirstMapError);
    }
    public WholeNumber(ReadOnlySpan<byte> source) : base(WholeNumber.ExtEntId, source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(WholeNumber), FirstMapError);
        _block.TryRead(source.Slice(BlockOffset, BlockLength));
    }
    public WholeNumber(WholeNumber source) : base(source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(WholeNumber), FirstMapError);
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

    public static WholeNumber DeserializeFrom(ReadOnlySpan<byte> source)
    {
        return new WholeNumber(source);
    }

    public bool Equals(WholeNumber? other)
    {
        if (ReferenceEquals(this, other)) return true;
        if (other is null) return false;
        if (!base.Equals(other)) return false;
        if (!_block.Equals(other._block)) return false;
        return true;
    }

    public override bool Equals(object? obj) => obj is WholeNumber other && Equals(other);
    public override int GetHashCode()
    {
        HashCode hasher = new();
        hasher.Add(base.GetHashCode());
        hasher.Add(typeof(WholeNumber));
        hasher.AddBytes(BlockHelper.AsReadOnlySpan(ref _block));
        return hasher.ToHashCode();
    }
}
