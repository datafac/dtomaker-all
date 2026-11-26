using DTOMaker.Models;
using DTOMaker.Runtime;
using MemoryPack;
using System;
using System.IO;
using Testing.Models.MemPack;

namespace Testing.ModelsBasic.MemPack;

[MemoryPackable]
public partial class NothingV2 : EntityBase, INothingV2, IEquatable<NothingV2>, IPackable<NothingV2>
{
    protected override IEntityBase OnShallowCopy() => new NothingV2() { };

    public bool Equals(NothingV2? other)
    {
        if (ReferenceEquals(this, other)) return true;
        if (other is null) return false;
        if (!base.Equals(other)) return false;
        return true;
    }

    public override bool Equals(object? obj) => obj is NothingV2 other && Equals(other);
    public override int GetHashCode()
    {
        HashCode hasher = new();
        hasher.Add(typeof(NothingV2));
        return hasher.ToHashCode();
    }

    protected override ReadOnlyMemory<byte> OnSerialize()
    {
        return MemoryPackSerializer.Serialize<NothingV2>(this);
    }
    public static NothingV2 DeserializeFrom(ReadOnlySpan<byte> buffer)
    {
        return MemoryPackSerializer.Deserialize<NothingV2>(buffer) ?? throw new InvalidDataException();
    }
}

[MemoryPackable]
public partial class SimpleV2 : EntityBase, ISimpleV2, IEquatable<SimpleV2>, IPackable<SimpleV2>
{
    protected override IEntityBase OnShallowCopy() => new SimpleV2() { Field1 = this.Field1, Field2 = this.Field2, Field3 = this.Field3 };
    [MemoryPackInclude] public Int64 Field1 { get; set; }
    [MemoryPackInclude] public Int64? Field2 { get; set; }
    [MemoryPackInclude] public String? Field3 { get; set; }

    public bool Equals(SimpleV2? other)
    {
        if (ReferenceEquals(this, other)) return true;
        if (other is null) return false;
        if (!base.Equals(other)) return false;
        if (Field1 != other.Field1) return false;
        if (Field2 != other.Field2) return false;
        if (Field3 != other.Field3) return false;
        return true;
    }

    public override bool Equals(object? obj) => obj is SimpleV2 other && Equals(other);
    public override int GetHashCode()
    {
        HashCode hasher = new();
        hasher.Add(typeof(SimpleV2));
        hasher.Add(Field1);
        hasher.Add(Field2);
        hasher.Add(Field3);
        return hasher.ToHashCode();
    }

    protected override ReadOnlyMemory<byte> OnSerialize()
    {
        return MemoryPackSerializer.Serialize<SimpleV2>(this);
    }
    public static SimpleV2 DeserializeFrom(ReadOnlySpan<byte> buffer)
    {
        return MemoryPackSerializer.Deserialize<SimpleV2>(buffer) ?? throw new InvalidDataException();
    }
}

