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
    protected override IEntityBase OnShallowCopy() => new PackedString() { StringContent = this.StringContent };

    [MemoryPackInclude] private ReadOnlyMemory<byte> _packed_StringContent { get; set; } = ReadOnlyMemory<byte>.Empty;

    [MemoryPackIgnore]
    public PackableString StringContent
    {
        get => new PackableString(_packed_StringContent);
        set => _packed_StringContent = IfNotFrozen(value.Memory);
    }

    public bool Equals(PackedString? other)
    {
        if (ReferenceEquals(this, other)) return true;
        if (other is null) return false;
        if (!base.Equals(other)) return false;
        if (StringContent != other.StringContent) return false;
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
    public static PackedString DeserializeFrom(ReadOnlySpan<byte> buffer)
    {
        return MemoryPackSerializer.Deserialize<PackedString>(buffer) ?? throw new InvalidDataException();
    }
}

[MemoryPackable]
public partial class PackedOctets : EntityBase, IPackedOctets, IEquatable<PackedOctets>, IBinarySerializable<PackedOctets>
{
    protected override IEntityBase OnShallowCopy() => new PackedOctets() { BinaryContent = this.BinaryContent };

    [MemoryPackInclude] private ReadOnlyMemory<byte> _packed_BinaryContent { get; set; }

    [MemoryPackIgnore]
    public PackableOctets BinaryContent
    {
        get => new PackableOctets(_packed_BinaryContent);
        set => _packed_BinaryContent = IfNotFrozen(value.Memory);
    }

    public bool Equals(PackedOctets? other)
    {
        if (ReferenceEquals(this, other)) return true;
        if (other is null) return false;
        if (!base.Equals(other)) return false;
        if (BinaryContent != other.BinaryContent) return false;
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
    public static PackedOctets DeserializeFrom(ReadOnlySpan<byte> buffer)
    {
        return MemoryPackSerializer.Deserialize<PackedOctets>(buffer) ?? throw new InvalidDataException();
    }
}

