using DataFac.Memory;
using DTOMaker.Models;
using DTOMaker.Runtime;
using DTOMaker.Runtime.NetStrux;
using System;


namespace Testing.ModelsPackable.NetStrux;

public sealed partial class Document : EntityBase, IDocument, IEquatable<Document>, IBinarySerializable<Document>
{
    public const int EntityId = 1;

    // ==================== fields begin ========================================
    private static readonly FieldMap Field000_Map = FieldMap.Block64Layout;

    // -------------------- Field001 ----------------------------------------
    private static readonly int? Field001_Size = 64; // todo generated
    private static readonly FieldMap Field001_Map = Field000_Map.AddField<String>("Name", Field001_Size);
    private static readonly FieldDefn<String> Field001_Def = (FieldDefn<String>)Field001_Map.GetLastField();

    public String Name
    {
        get => Field001_Def.ReadFrom(_memory);
        set => Field001_Def.WriteToSpan(_memory.Span, IfNotFrozen(value));
    }

    // -------------------- Field002 ----------------------------------------
    private static readonly int? Field002_Size = 64; // todo generated
    private static readonly FieldMap Field002_Map = Field001_Map.AddField<Packable<string>>("StringContent", Field002_Size);
    private static readonly FieldDefn<Packable<string>> Field002_Def = (FieldDefn<Packable<string>>)Field002_Map.GetLastField();

    public Packable<string> StringContent

    {
        get => Field002_Def.ReadFrom(_memory);
        set => Field002_Def.WriteToSpan(_memory.Span, IfNotFrozen(value));
    }

    // -------------------- Field003 ----------------------------------------
    private static readonly int? Field003_Size = 64; // todo generated
    private static readonly FieldMap Field003_Map = Field002_Map.AddField<Packable<Octets>>("BinaryContent", Field003_Size);
    private static readonly FieldDefn<Packable<Octets>> Field003_Def = (FieldDefn<Packable<Octets>>)Field003_Map.GetLastField();

    public Packable<Octets> BinaryContent
    {
        get => Field003_Def.ReadFrom(_memory);
        set => Field003_Def.WriteToSpan(_memory.Span, IfNotFrozen(value));
    }

    // -------------------- fields end ----------------------------------------
    private static readonly FieldMap Field999_Map = Field003_Map;
    private static readonly string? FirstMapError = Field999_Map.GetFirstError();
    public new static readonly int BlockLength = Field999_Map.BlockSize;
    public new static readonly int BlockOffset = EntityBase.TotalLength;
    public new static readonly int TotalLength = BlockOffset + BlockLength;
    private Memory<byte> _memory = new byte[BlockLength];

    // ==================== fields end ========================================

    protected override IEntityBase OnShallowCopy() => new Document(this);

    public Document() : base(Document.EntityId)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(Document), FirstMapError);
    }
    public Document(ReadOnlySpan<byte> buffer) : base(Document.EntityId, buffer)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(Document), FirstMapError);
        buffer.Slice(BlockOffset, BlockLength).CopyTo(_memory.Span);
    }

    public Document(Document source) : base(source)
    {
        if (FirstMapError is not null) ThrowInvalidDataException(typeof(Document), FirstMapError);
        source._memory.CopyTo(_memory);
    }

    protected override void OnSerialize(Span<byte> target)
    {
        base.OnSerialize(target);
        _memory.Span.CopyTo(target.Slice(BlockOffset, BlockLength));
    }

    protected override ReadOnlyMemory<byte> OnOuterSerialize()
    {
        Memory<byte> buffer = new byte[TotalLength];
        OnSerialize(buffer.Span);
        return buffer;
    }

    public static Document DeserializeFrom(ReadOnlySpan<byte> buffer)
    {
        return new Document(buffer);
    }

    public bool Equals(Document? other)
    {
        if (ReferenceEquals(this, other)) return true;
        if (other is null) return false;
        if (!base.Equals(other)) return false;
        if (!_memory.Span.SequenceEqual(other._memory.Span)) return false;
        return true;
    }

    public override bool Equals(object? obj) => obj is Document other && Equals(other);
    public override int GetHashCode()
    {
        HashCode hasher = new();
        hasher.Add(base.GetHashCode());
        hasher.Add(typeof(Document));
        hasher.AddBytes(_memory.Span);
        return hasher.ToHashCode();
    }
}

