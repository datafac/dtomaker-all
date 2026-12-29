using DataFac.Memory;
using DTOMaker.Models;
using DTOMaker.Runtime;
using DTOMaker.MemBlox2.Runtime;
using System;
using DataFac.UnsafeHelpers;

namespace Testing.ModelsPackable.MemBlox2;

public sealed partial class PackedString : EntityBase, IPackedString, IEquatable<PackedString>, IBinarySerializable<PackedString>
{
    public const string ExtEntIdConst = "8b67ea6d-679c-4f4f-836a-747beb7e77d1"; // todo generated
    private static readonly Guid ExtEntId = new Guid(ExtEntIdConst);
    private static readonly string? RegistrationError = RegisterConcreteEntity<IPackedString, PackedString>();

    // ==================== fields begin ========================================
    private BlockB064 _block = default;
    private static readonly FieldMap Field000_Map = FieldMap.Empty.InitBlock<BlockB064>(GetRegisteredBlockSize<IPackedString>());

    // -------------------- Field001 ----------------------------------------
    private static readonly int? Field001_Size = 64; // todo generated
    private static readonly FieldMap Field001_Map = Field000_Map.AddField<IPackable<String>>("StringContent", Field001_Size);
    private static readonly FieldDefn<IPackable<String>> Field001_Def = (FieldDefn<IPackable<String>>)Field001_Map.GetLastField();

    public IPackable<String> StringContent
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

    protected override IEntityBase OnShallowCopy() => new PackedString(this);

    public PackedString() : base(PackedString.ExtEntId)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(PackedString), FirstMapError);
    }
    public PackedString(ReadOnlySpan<byte> source) : base(PackedString.ExtEntId, source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(PackedString), FirstMapError);
        _block.TryRead(source.Slice(BlockOffset, BlockLength));
    }

    public PackedString(PackedString source) : base(source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(PackedString), FirstMapError);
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

    public static PackedString DeserializeFrom(ReadOnlySpan<byte> source)
    {
        return new PackedString(source);
    }

    public bool Equals(PackedString? other)
    {
        if (ReferenceEquals(this, other)) return true;
        if (other is null) return false;
        if (!base.Equals(other)) return false;
        if (!_block.Equals(other._block)) return false;
        return true;
    }

    public override bool Equals(object? obj) => obj is PackedString other && Equals(other);
    public override int GetHashCode()
    {
        HashCode hasher = new();
        hasher.Add(base.GetHashCode());
        hasher.Add(typeof(PackedString));
        hasher.AddBytes(BlockHelper.AsReadOnlySpan(ref _block));
        return hasher.ToHashCode();
    }
}

public sealed partial class PackedOctets : EntityBase, IPackedOctets, IEquatable<PackedOctets>, IBinarySerializable<PackedOctets>
{
    //public const string ExtEntIdConst = "da7d9ed3-a3c8-461b-90c8-dbc9dacd57b6"; // todo generated
    //private static readonly Guid ExtEntId = new Guid(ExtEntIdConst);
    private static readonly string? RegistrationError = RegisterConcreteEntity<IPackedOctets, PackedOctets>();
    private static readonly Guid ExtEntId = GetRegisteredEntityId<IPackedOctets>();

    // ==================== fields begin ========================================
    private BlockB064 _block = default;
    private static readonly FieldMap Field000_Map = FieldMap.Empty.InitBlock<BlockB064>(GetRegisteredBlockSize<IPackedOctets>());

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

    protected override IEntityBase OnShallowCopy() => new PackedOctets(this);

    public PackedOctets() : base(PackedOctets.ExtEntId)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(PackedOctets), FirstMapError);
    }
    public PackedOctets(ReadOnlySpan<byte> source) : base(PackedOctets.ExtEntId, source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(PackedOctets), FirstMapError);
        _block.TryRead(source.Slice(BlockOffset, BlockLength));
    }

    public PackedOctets(PackedOctets source) : base(source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(PackedOctets), FirstMapError);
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

    public static PackedOctets DeserializeFrom(ReadOnlySpan<byte> source)
    {
        return new PackedOctets(source);
    }

    public bool Equals(PackedOctets? other)
    {
        if (ReferenceEquals(this, other)) return true;
        if (other is null) return false;
        if (!base.Equals(other)) return false;
        if (!_block.Equals(other._block)) return false;
        return true;
    }

    public override bool Equals(object? obj) => obj is PackedOctets other && Equals(other);
    public override int GetHashCode()
    {
        HashCode hasher = new();
        hasher.Add(base.GetHashCode());
        hasher.Add(typeof(PackedOctets));
        hasher.AddBytes(BlockHelper.AsReadOnlySpan(ref _block));
        return hasher.ToHashCode();
    }
}

public sealed partial class Simple : EntityBase, ISimple, IEquatable<Simple>, IBinarySerializable<Simple>
{
    //public const string ExtEntIdConst = "a72e301d-10f3-4560-b2fc-413a8c1059fb"; // todo generated
    //private static readonly Guid ExtEntId = new Guid(ExtEntIdConst);
    private static readonly string? RegistrationError = RegisterConcreteEntity<ISimple, Simple>();
    private static readonly Guid ExtEntId = GetRegisteredEntityId<ISimple>();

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

    public Simple() : base(Simple.ExtEntId)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(Simple), FirstMapError);
    }
    public Simple(ReadOnlySpan<byte> source) : base(Simple.ExtEntId, source)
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

public sealed partial class PackedEntity : EntityBase, IPackedEntity, IEquatable<PackedEntity>, IBinarySerializable<PackedEntity>
{
    //public const string ExtEntIdConst = "ffac88d9-3a07-42a5-bc7e-96e3c7de5eeb"; // todo generated
    //private static readonly Guid ExtEntId = new Guid(ExtEntIdConst);
    private static readonly string? RegistrationError = RegisterConcreteEntity<IPackedEntity, PackedEntity>();
    private static readonly Guid ExtEntId = GetRegisteredEntityId<IPackedEntity>();

    // ==================== fields begin ========================================
    private BlockB064 _block = default;
    private static readonly FieldMap Field000_Map = FieldMap.Empty.InitBlock<BlockB064>(GetRegisteredBlockSize<IPackedEntity>());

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

    protected override IEntityBase OnShallowCopy() => new PackedEntity(this);

    public PackedEntity() : base(PackedEntity.ExtEntId)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(PackedEntity), FirstMapError);
    }
    public PackedEntity(ReadOnlySpan<byte> source) : base(PackedEntity.ExtEntId, source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(PackedEntity), FirstMapError);
        _block.TryRead(source.Slice(BlockOffset, BlockLength));
    }

    public PackedEntity(PackedEntity source) : base(source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(PackedEntity), FirstMapError);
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

    public static PackedEntity DeserializeFrom(ReadOnlySpan<byte> source)
    {
        return new PackedEntity(source);
    }

    public bool Equals(PackedEntity? other)
    {
        if (ReferenceEquals(this, other)) return true;
        if (other is null) return false;
        if (!base.Equals(other)) return false;
        if (!_block.Equals(other._block)) return false;
        return true;
    }

    public override bool Equals(object? obj) => obj is PackedEntity other && Equals(other);
    public override int GetHashCode()
    {
        HashCode hasher = new();
        hasher.Add(base.GetHashCode());
        hasher.Add(typeof(PackedEntity));
        hasher.AddBytes(BlockHelper.AsReadOnlySpan(ref _block));
        return hasher.ToHashCode();
    }
}

