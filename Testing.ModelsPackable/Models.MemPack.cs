using DataFac.Memory;
using DTOMaker.Models;
using DTOMaker.Runtime;
using MemoryPack;
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Intrinsics.Wasm;
using System.Text;

using Testing.Models.MemPack;

namespace Testing.ModelsPackable.MemPack;

[MemoryPackable]
public partial class PackedString : EntityBase, IPackedString, IEquatable<PackedString>, IBinarySerializable<PackedString>
{
    protected override IEntityBase OnShallowCopy() => new PackedString() { _packed_Content = this._packed_Content };

    [MemoryPackInclude] private ReadOnlyMemory<byte> _packed_Content { get; set; } = ReadOnlyMemory<byte>.Empty;

    [MemoryPackIgnore]
    public IPackable<String> StringContent
    {
        get => new PackableString(_packed_Content.Span);
        set => _packed_Content = IfNotFrozen(value.Memory);
    }

    public bool Equals(PackedString? other)
    {
        if (ReferenceEquals(this, other)) return true;
        if (other is null) return false;
        if (!base.Equals(other)) return false;
        if (!_packed_Content.Span.SequenceEqual(other._packed_Content.Span)) return false;
        return true;
    }

    public override bool Equals(object? obj) => obj is PackedString other && Equals(other);
    public override int GetHashCode()
    {
        HashCode hasher = new();
        hasher.Add(typeof(PackedString));
        hasher.Add(StringContent);
        return hasher.ToHashCode();
    }

    protected override ReadOnlyMemory<byte> OnSerialize()
    {
        return MemoryPackSerializer.Serialize<PackedString>(this);
    }
    public static PackedString DeserializeFrom(ReadOnlySpan<byte> source)
    {
        return MemoryPackSerializer.Deserialize<PackedString>(source) ?? throw new InvalidDataException();
    }
}

[MemoryPackable]
public partial class PackedOctets : EntityBase, IPackedOctets, IEquatable<PackedOctets>, IBinarySerializable<PackedOctets>
{
    protected override IEntityBase OnShallowCopy() => new PackedOctets() { _packed_Content = this._packed_Content };

    [MemoryPackInclude] private ReadOnlyMemory<byte> _packed_Content { get; set; }

    [MemoryPackIgnore]
    public IPackable<Octets> BinaryContent
    {
        get => new PackableOctets(_packed_Content.Span);
        set => _packed_Content = IfNotFrozen(value.Memory);
    }

    public bool Equals(PackedOctets? other)
    {
        if (ReferenceEquals(this, other)) return true;
        if (other is null) return false;
        if (!base.Equals(other)) return false;
        if (!_packed_Content.Span.SequenceEqual(other._packed_Content.Span)) return false;
        return true;
    }

    public override bool Equals(object? obj) => obj is PackedOctets other && Equals(other);
    public override int GetHashCode()
    {
        HashCode hasher = new();
        hasher.Add(typeof(PackedOctets));
        hasher.Add(BinaryContent);
        return hasher.ToHashCode();
    }

    protected override ReadOnlyMemory<byte> OnSerialize()
    {
        return MemoryPackSerializer.Serialize<PackedOctets>(this);
    }
    public static PackedOctets DeserializeFrom(ReadOnlySpan<byte> source)
    {
        return MemoryPackSerializer.Deserialize<PackedOctets>(source) ?? throw new InvalidDataException();
    }
}

[MemoryPackable]
public partial class Simple : EntityBase, ISimple, IEquatable<Simple>, IBinarySerializable<Simple>
{
    protected override IEntityBase OnShallowCopy() => new Simple() { Field1 = this.Field1, Field2 = this.Field2, Field3 = this.Field3 };
    [MemoryPackInclude] public Int64 Field1 { get; set; }
    [MemoryPackInclude] public Int64? Field2 { get; set; }
    [MemoryPackInclude] public String? Field3 { get; set; }

    public bool Equals(Simple? other)
    {
        if (ReferenceEquals(this, other)) return true;
        if (other is null) return false;
        if (!base.Equals(other)) return false;
        if (Field1 != other.Field1) return false;
        if (Field2 != other.Field2) return false;
        if (Field3 != other.Field3) return false;
        return true;
    }

    public override bool Equals(object? obj) => obj is Simple other && Equals(other);
    public override int GetHashCode()
    {
        HashCode hasher = new();
        hasher.Add(typeof(Simple));
        hasher.Add(Field1);
        hasher.Add(Field2);
        hasher.Add(Field3);
        return hasher.ToHashCode();
    }

    protected override ReadOnlyMemory<byte> OnSerialize()
    {
        return MemoryPackSerializer.Serialize<Simple>(this);
    }
    public static Simple DeserializeFrom(ReadOnlySpan<byte> source)
    {
        return MemoryPackSerializer.Deserialize<Simple>(source) ?? throw new InvalidDataException();
    }
}

[MemoryPackable]
public partial class PackedEntity : EntityBase, IPackedEntity, IEquatable<PackedEntity>, IBinarySerializable<PackedEntity>
{
    protected override IEntityBase OnShallowCopy() => new PackedEntity() { _packed_Entity = this._packed_Entity };

    [MemoryPackInclude] private ReadOnlyMemory<byte> _packed_Entity { get; set; }

    [MemoryPackIgnore]
    public IPackable<ISimple> Entity
    {
        get => new PackableEntity<ISimple, Simple>(_packed_Entity.Span);
        set => _packed_Entity = IfNotFrozen(value.Memory);
    }

    public bool Equals(PackedEntity? other)
    {
        if (ReferenceEquals(this, other)) return true;
        if (other is null) return false;
        if (!base.Equals(other)) return false;
        if (!_packed_Entity.Span.SequenceEqual(other._packed_Entity.Span)) return false;
        return true;
    }

    public override bool Equals(object? obj) => obj is PackedEntity other && Equals(other);
    public override int GetHashCode()
    {
        HashCode hasher = new();
        hasher.Add(typeof(PackedEntity));
        hasher.Add(Entity);
        return hasher.ToHashCode();
    }

    protected override ReadOnlyMemory<byte> OnSerialize()
    {
        return MemoryPackSerializer.Serialize<PackedEntity>(this);
    }
    public static PackedEntity DeserializeFrom(ReadOnlySpan<byte> source)
    {
        return MemoryPackSerializer.Deserialize<PackedEntity>(source) ?? throw new InvalidDataException();
    }
}

