using DataFac.Memory;
using DTOMaker.Models;
using DTOMaker.Runtime;
using DTOMaker.MemBlox2.Runtime;
using System;
using DataFac.UnsafeHelpers;

namespace Testing.ModelsPackable.MemBlox2;

public sealed partial class ExternalString : EntityBase, IExternalString, IEquatable<ExternalString>, IBinarySerializable<ExternalString>
{
    private static readonly string? RegistrationError = RegisterConcreteEntity<IExternalString, ExternalString>();
    private static readonly EntityRegistration Registration = GetRegistration<IExternalString>();

    // ==================== fields begin ========================================
    private BlockB064 _block = default;
    private static readonly FieldMap Field000_Map = FieldMap.Empty.InitBlock<BlockB064>(Registration.BlockSize);

    // -------------------- Field001 ----------------------------------------
    private static readonly int? Field001_Size = 64; // todo generated
    private static readonly FieldMap Field001_Map = Field000_Map.AddField<PackedString>("StringContent", Field001_Size);
    private static readonly FieldDefn<PackedString> Field001_Def = (FieldDefn<PackedString>)Field001_Map.GetLastField();

    public PackedString StringContent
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

    protected override IEntityBase OnShallowCopy() => new ExternalString(this);

    public ExternalString() : base(Registration.ExtEntId, TotalLength)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(ExternalString), FirstMapError);
    }
    public ExternalString(ReadOnlySpan<byte> source) : base(Registration.ExtEntId, TotalLength, source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(ExternalString), FirstMapError);
        _block.TryRead(source.Slice(BlockOffset, BlockLength));
    }

    public ExternalString(ExternalString source) : base(Registration.ExtEntId, TotalLength, source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(ExternalString), FirstMapError);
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

    public static ExternalString DeserializeFrom(ReadOnlySpan<byte> source)
    {
        return new ExternalString(source);
    }

    public bool Equals(ExternalString? other)
    {
        if (ReferenceEquals(this, other)) return true;
        if (other is null) return false;
        if (!base.Equals(other)) return false;
        if (!_block.Equals(other._block)) return false;
        return true;
    }

    public override bool Equals(object? obj) => obj is ExternalString other && Equals(other);
    public override int GetHashCode()
    {
        HashCode hasher = new();
        hasher.Add(base.GetHashCode());
        hasher.Add(typeof(ExternalString));
        hasher.AddBytes(BlockHelper.AsReadOnlySpan(ref _block));
        return hasher.ToHashCode();
    }
}

public sealed partial class ExternalBinary : EntityBase, IExternalBinary, IEquatable<ExternalBinary>, IBinarySerializable<ExternalBinary>
{
    private static readonly string? RegistrationError = RegisterConcreteEntity<IExternalBinary, ExternalBinary>();
    private static readonly EntityRegistration Registration = GetRegistration<IExternalBinary>();

    // ==================== fields begin ========================================
    private BlockB064 _block = default;
    private static readonly FieldMap Field000_Map = FieldMap.Empty.InitBlock<BlockB064>(Registration.BlockSize);

    // -------------------- Field001 ----------------------------------------
    private static readonly int? Field001_Size = 64; // todo generated
    private static readonly FieldMap Field001_Map = Field000_Map.AddField<IPackable<Octets>>("BinaryContent", Field001_Size);
    private static readonly FieldDefn<IPackable<Octets>> Field001_Def = (FieldDefn<IPackable<Octets>>)Field001_Map.GetLastField();

    public IPackable<Octets> BinaryContent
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

    protected override IEntityBase OnShallowCopy() => new ExternalBinary(this);

    public ExternalBinary() : base(Registration.ExtEntId, TotalLength)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(ExternalBinary), FirstMapError);
    }
    public ExternalBinary(ReadOnlySpan<byte> source) : base(Registration.ExtEntId, TotalLength, source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(ExternalBinary), FirstMapError);
        _block.TryRead(source.Slice(BlockOffset, BlockLength));
    }

    public ExternalBinary(ExternalBinary source) : base(Registration.ExtEntId, TotalLength, source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(ExternalBinary), FirstMapError);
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

    public static ExternalBinary DeserializeFrom(ReadOnlySpan<byte> source)
    {
        return new ExternalBinary(source);
    }

    public bool Equals(ExternalBinary? other)
    {
        if (ReferenceEquals(this, other)) return true;
        if (other is null) return false;
        if (!base.Equals(other)) return false;
        if (!_block.Equals(other._block)) return false;
        return true;
    }

    public override bool Equals(object? obj) => obj is ExternalBinary other && Equals(other);
    public override int GetHashCode()
    {
        HashCode hasher = new();
        hasher.Add(base.GetHashCode());
        hasher.Add(typeof(ExternalBinary));
        hasher.AddBytes(BlockHelper.AsReadOnlySpan(ref _block));
        return hasher.ToHashCode();
    }
}

public sealed partial class Simple : EntityBase, ISimple, IEquatable<Simple>, IBinarySerializable<Simple>
{
    private static readonly string? RegistrationError = RegisterConcreteEntity<ISimple, Simple>();
    private static readonly EntityRegistration Registration = GetRegistration<ISimple>();

    // ==================== fields begin ========================================
    private BlockB064 _block = default;
    private static readonly FieldMap Field000_Map = FieldMap.Empty.InitBlock<BlockB064>(Registration.BlockSize);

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

    public Simple() : base(Registration.ExtEntId, TotalLength)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(Simple), FirstMapError);
    }
    public Simple(ReadOnlySpan<byte> source) : base(Registration.ExtEntId, TotalLength, source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(Simple), FirstMapError);
        _block.TryRead(source.Slice(BlockOffset, BlockLength));
    }

    public Simple(Simple source) : base(Registration.ExtEntId, TotalLength, source)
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

public sealed partial class ExternalEntity : EntityBase, IExternalEntity, IEquatable<ExternalEntity>, IBinarySerializable<ExternalEntity>
{
    private static readonly string? RegistrationError = RegisterConcreteEntity<IExternalEntity, ExternalEntity>();
    private static readonly EntityRegistration Registration = GetRegistration<IExternalEntity>();

    // ==================== fields begin ========================================
    private BlockB064 _block = default;
    private static readonly FieldMap Field000_Map = FieldMap.Empty.InitBlock<BlockB064>(Registration.BlockSize);

    // -------------------- Field001 ----------------------------------------
    private static readonly int? Field001_Size = 64; // todo generated
    private static readonly FieldMap Field001_Map = Field000_Map.AddField<IPackable<ISimple>>("Entity", Field001_Size);
    private static readonly FieldDefn<IPackable<ISimple>> Field001_Def = (FieldDefn<IPackable<ISimple>>)Field001_Map.GetLastField();

    public IPackable<ISimple> Entity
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

    protected override IEntityBase OnShallowCopy() => new ExternalEntity(this);

    public ExternalEntity() : base(Registration.ExtEntId, TotalLength)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(ExternalEntity), FirstMapError);
    }
    public ExternalEntity(ReadOnlySpan<byte> source) : base(Registration.ExtEntId, TotalLength, source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(ExternalEntity), FirstMapError);
        _block.TryRead(source.Slice(BlockOffset, BlockLength));
    }

    public ExternalEntity(ExternalEntity source) : base(Registration.ExtEntId, TotalLength, source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(ExternalEntity), FirstMapError);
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

    public static ExternalEntity DeserializeFrom(ReadOnlySpan<byte> source)
    {
        return new ExternalEntity(source);
    }

    public bool Equals(ExternalEntity? other)
    {
        if (ReferenceEquals(this, other)) return true;
        if (other is null) return false;
        if (!base.Equals(other)) return false;
        if (!_block.Equals(other._block)) return false;
        return true;
    }

    public override bool Equals(object? obj) => obj is ExternalEntity other && Equals(other);
    public override int GetHashCode()
    {
        HashCode hasher = new();
        hasher.Add(base.GetHashCode());
        hasher.Add(typeof(ExternalEntity));
        hasher.AddBytes(BlockHelper.AsReadOnlySpan(ref _block));
        return hasher.ToHashCode();
    }
}

