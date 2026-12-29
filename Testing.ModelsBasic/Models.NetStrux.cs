using DataFac.Memory;
using DTOMaker.Models;
using DTOMaker.Runtime;
using DTOMaker.MemBlox2.Runtime;
using System;
using DataFac.UnsafeHelpers;

namespace Testing.ModelsBasic.MemBlox2;

public sealed partial class Nothing : EntityBase, INothing, IEquatable<Nothing>, IBinarySerializable<Nothing>
{
    private static readonly string? RegistrationError = RegisterConcreteEntity<INothing, Nothing>();
    private static readonly EntityRegistration Registration = GetRegisteredEntity<INothing>();

    // ==================== fields begin ========================================
    private BlockB000 _block = default;
    private static readonly FieldMap Field000_Map = FieldMap.Empty.InitBlock<BlockB000>(GetRegisteredBlockSize<INothing>());

    // -------------------- fields end ----------------------------------------
    private static readonly FieldMap Field999_Map = Field000_Map;
    private static readonly string? FirstMapError = Field999_Map.GetFirstError(RegistrationError);
    public new static readonly int BlockLength = Field999_Map.BlockSize;
    public new static readonly int BlockOffset = EntityBase.TotalLength;
    public new static readonly int TotalLength = BlockOffset + BlockLength;
    // ==================== fields end ========================================

    protected override IEntityBase OnShallowCopy() => new Nothing(this);

    public Nothing() : base(Registration.ExtEntId)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(Nothing), FirstMapError);
    }
    public Nothing(ReadOnlySpan<byte> source) : base(Registration.ExtEntId, source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(Nothing), FirstMapError);
        _block.TryRead(source.Slice(BlockOffset, BlockLength));
    }

    public Nothing(Nothing source) : base(source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(Nothing), FirstMapError);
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

    public static Nothing DeserializeFrom(ReadOnlySpan<byte> source)
    {
        return new Nothing(source);
    }

    public bool Equals(Nothing? other)
    {
        if (ReferenceEquals(this, other)) return true;
        if (other is null) return false;
        if (!base.Equals(other)) return false;
        if (!_block.Equals(other._block)) return false;
        return true;
    }

    public override bool Equals(object? obj) => obj is Nothing other && Equals(other);
    public override int GetHashCode()
    {
        HashCode hasher = new();
        hasher.Add(base.GetHashCode());
        hasher.Add(typeof(Nothing));
        hasher.AddBytes(BlockHelper.AsReadOnlySpan(ref _block));
        return hasher.ToHashCode();
    }
}

public sealed partial class Simple : EntityBase, ISimple, IEquatable<Simple>, IBinarySerializable<Simple>
{
    private static readonly string? RegistrationError = RegisterConcreteEntity<ISimple, Simple>();
    private static readonly EntityRegistration Registration = GetRegisteredEntity<ISimple>();

    // ==================== fields begin ========================================
    private BlockB064 _block = default;
    private static readonly FieldMap Field000_Map = FieldMap.Empty.InitBlock<BlockB064>(GetRegisteredBlockSize<ISimple>());

    // -------------------- Field001 ----------------------------------------
    private static readonly int? Field001_Size = null; // todo generated
    private static readonly FieldMap Field001_Map = Field000_Map.AddField<Int64>("Field1", Field001_Size);
    private static readonly FieldDefn<Int64> Field001_Def = (FieldDefn<Int64>)Field001_Map.GetLastField();

    public Int64 Field1
    {
        get => Field001_Def.ReadFromSpan(BlockHelper.AsReadOnlySpan(ref _block));
        set => Field001_Def.WriteToSpan(BlockHelper.AsWritableSpan(ref _block), IfNotFrozen(value));
    }

    // -------------------- Field002 ----------------------------------------
    private static readonly int? Field002_Size = null; // todo generated
    private static readonly FieldMap Field002_Map = Field001_Map.AddField<Int64?>("Field2", Field002_Size);
    private static readonly FieldDefn<Int64?> Field002_Def = (FieldDefn<Int64?>)Field002_Map.GetLastField();

    public Int64? Field2
    {
        get => Field002_Def.ReadFromSpan(BlockHelper.AsReadOnlySpan(ref _block));
        set => Field002_Def.WriteToSpan(BlockHelper.AsWritableSpan(ref _block), IfNotFrozen(value));
    }

    // -------------------- Field003 ----------------------------------------
    private static readonly int? Field003_Size = 32; // todo generated
    private static readonly FieldMap Field003_Map = Field002_Map.AddField<String?>("Field3", Field003_Size);
    private static readonly FieldDefn<String?> Field003_Def = (FieldDefn<String?>)Field003_Map.GetLastField();

    public String? Field3
    {
        get => Field003_Def.ReadFromSpan(BlockHelper.AsReadOnlySpan(ref _block));
        set => Field003_Def.WriteToSpan(BlockHelper.AsWritableSpan(ref _block), IfNotFrozen(value));
    }

    // -------------------- fields end ----------------------------------------
    private static readonly FieldMap Field999_Map = Field003_Map;
    private static readonly string? FirstMapError = Field999_Map.GetFirstError(RegistrationError);
    public new static readonly int BlockLength = Field999_Map.BlockSize;
    public new static readonly int BlockOffset = EntityBase.TotalLength;
    public new static readonly int TotalLength = BlockOffset + BlockLength;

    // ==================== fields end ========================================

    protected override IEntityBase OnShallowCopy() => new Simple(this);

    public Simple() : base(Registration.ExtEntId)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(Simple), FirstMapError);
    }
    public Simple(ReadOnlySpan<byte> source) : base(Registration.ExtEntId, source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(Simple), FirstMapError);
        _block.TryRead(source.Slice(BlockOffset, BlockLength));
    }

    public Simple(Simple source) : base(source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(Simple), FirstMapError);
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

    public static Simple DeserializeFrom(ReadOnlySpan<byte> source)
    {
        return new Simple(source);
    }

    public bool Equals(Simple? other)
    {
        if (ReferenceEquals(this, other)) return true;
        if (other is null) return false;
        if (!base.Equals(other)) return false;
        if (!_block.Equals(other._block)) return false;
        return true;
    }

    public override bool Equals(object? obj) => obj is Simple other && Equals(other);
    public override int GetHashCode()
    {
        HashCode hasher = new();
        hasher.Add(base.GetHashCode());
        hasher.Add(typeof(Simple));
        hasher.AddBytes(BlockHelper.AsReadOnlySpan(ref _block));
        return hasher.ToHashCode();
    }
}

public sealed partial class Large : EntityBase, ILarge, IEquatable<Large>, IBinarySerializable<Large>
{
    private static readonly string? RegistrationError = RegisterConcreteEntity<ILarge, Large>();
    private static readonly EntityRegistration Registration = GetRegisteredEntity<ILarge>();

    // ==================== fields begin ========================================
    private BlockK001 _block = default;
    private static readonly FieldMap Field000_Map = FieldMap.Empty.InitBlock<BlockK001>(GetRegisteredBlockSize<ILarge>());

    // -------------------- Field001 ----------------------------------------
    private static readonly int? Field001_Size = 256; // todo generated
    private static readonly FieldMap Field001_Map = Field000_Map.AddField<String>("Field1", Field001_Size);
    private static readonly FieldDefn<String> Field001_Def = (FieldDefn<String>)Field001_Map.GetLastField();

    public String Field1
    {
        get => Field001_Def.ReadFromSpan(BlockHelper.AsReadOnlySpan(ref _block));
        set => Field001_Def.WriteToSpan(BlockHelper.AsWritableSpan(ref _block), IfNotFrozen(value));
    }

    // -------------------- Field002 ----------------------------------------
    private static readonly int? Field002_Size = 256; // todo generated
    private static readonly FieldMap Field002_Map = Field001_Map.AddField<String>("Field2", Field002_Size);
    private static readonly FieldDefn<String> Field002_Def = (FieldDefn<String>)Field002_Map.GetLastField();

    public String Field2
    {
        get => Field002_Def.ReadFromSpan(BlockHelper.AsReadOnlySpan(ref _block));
        set => Field002_Def.WriteToSpan(BlockHelper.AsWritableSpan(ref _block), IfNotFrozen(value));
    }

    // -------------------- Field003 ----------------------------------------
    private static readonly int? Field003_Size = 256; // todo generated
    private static readonly FieldMap Field003_Map = Field002_Map.AddField<String>("Field3", Field003_Size);
    private static readonly FieldDefn<String> Field003_Def = (FieldDefn<String>)Field003_Map.GetLastField();

    public String Field3
    {
        get => Field003_Def.ReadFromSpan(BlockHelper.AsReadOnlySpan(ref _block));
        set => Field003_Def.WriteToSpan(BlockHelper.AsWritableSpan(ref _block), IfNotFrozen(value));
    }

    // -------------------- Field004 ----------------------------------------
    private static readonly int? Field004_Size = 256; // todo generated
    private static readonly FieldMap Field004_Map = Field003_Map.AddField<String>("Field4", Field004_Size);
    private static readonly FieldDefn<String> Field004_Def = (FieldDefn<String>)Field004_Map.GetLastField();

    public String Field4
    {
        get => Field004_Def.ReadFromSpan(BlockHelper.AsReadOnlySpan(ref _block));
        set => Field004_Def.WriteToSpan(BlockHelper.AsWritableSpan(ref _block), IfNotFrozen(value));
    }

    // -------------------- fields end ----------------------------------------
    private static readonly FieldMap Field999_Map = Field004_Map;
    private static readonly string? FirstMapError = Field999_Map.GetFirstError(RegistrationError);
    public new static readonly int BlockLength = Field999_Map.BlockSize;
    public new static readonly int BlockOffset = EntityBase.TotalLength;
    public new static readonly int TotalLength = BlockOffset + BlockLength;
    // ==================== fields end ========================================

    protected override IEntityBase OnShallowCopy() => new Large(this);

    public Large() : base(Registration.ExtEntId)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(Large), FirstMapError);
    }
    public Large(ReadOnlySpan<byte> source) : base(Registration.ExtEntId, source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(Large), FirstMapError);
        _block.TryRead(source.Slice(BlockOffset, BlockLength));
    }

    public Large(Large source) : base(source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(Large), FirstMapError);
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

    public static Large DeserializeFrom(ReadOnlySpan<byte> source)
    {
        return new Large(source);
    }

    public bool Equals(Large? other)
    {
        if (ReferenceEquals(this, other)) return true;
        if (other is null) return false;
        if (!base.Equals(other)) return false;
        if (!_block.Equals(other._block)) return false;
        return true;
    }

    public override bool Equals(object? obj) => obj is Large other && Equals(other);
    public override int GetHashCode()
    {
        HashCode hasher = new();
        hasher.Add(base.GetHashCode());
        hasher.Add(typeof(Large));
        hasher.AddBytes(BlockHelper.AsReadOnlySpan(ref _block));
        return hasher.ToHashCode();
    }
}

