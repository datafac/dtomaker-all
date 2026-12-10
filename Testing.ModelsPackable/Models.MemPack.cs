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
public partial class Document : EntityBase, IDocument, IEquatable<Document>, IBinarySerializable<Document>
{
    protected override IEntityBase OnShallowCopy() => new Document() { Name = this.Name, Content = this.Content};
    [MemoryPackInclude] public String Name { get; set; } = string.Empty;
    [MemoryPackInclude] private ReadOnlyMemory<byte> _packed_Content { get; set; }

    [MemoryPackIgnore]
    public Packable<String> Content
    {
        get
        {
            return new Packable<string>(_packed_Content);
        }
        set
        {
            _packed_Content = value.Memory;
        }
    }

    public bool Equals(Document? other)
    {
        if (ReferenceEquals(this, other)) return true;
        if (other is null) return false;
        if (!base.Equals(other)) return false;
        if (Name != other.Name) return false;
        if (Content != other.Content) return false;
        return true;
    }

    public override bool Equals(object? obj) => obj is Document other && Equals(other);
    public override int GetHashCode()
    {
        HashCode hasher = new();
        hasher.Add(typeof(Document));
        hasher.Add(Name);
        hasher.Add(Content);
        return hasher.ToHashCode();
    }

    protected override ReadOnlyMemory<byte> OnSerialize()
    {
        return MemoryPackSerializer.Serialize<Document>(this);
    }
    public static Document DeserializeFrom(ReadOnlySpan<byte> buffer)
    {
        return MemoryPackSerializer.Deserialize<Document>(buffer) ?? throw new InvalidDataException();
    }
}

