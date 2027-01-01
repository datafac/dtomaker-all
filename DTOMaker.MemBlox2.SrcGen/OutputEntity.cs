using Microsoft.CodeAnalysis;
using System;

namespace DTOMaker.MemBlox2.SrcGen;

public record class OutputEntity
{
    public TypeFullName TFN { get; init; } = new();
    public Guid EntityId { get; init; }
    public int ClassHeight { get; init; }
    public EquatableArray<OutputMember> Members { get; init; } = EquatableArray<OutputMember>.Empty;
    public Phase2Entity? BaseEntity { get; init; }
    public EquatableArray<Phase2Entity> DerivedEntities { get; init; } = EquatableArray<Phase2Entity>.Empty;
    public EquatableArray<Diagnostic> Diagnostics { get; init; } = EquatableArray<Diagnostic>.Empty;
    public ClassModifier ClassModifier { get; init; }
    /// <summary>
    /// The MemBlox2 entity block length in bytes.
    /// </summary>
    public int BlockSizeqqq { get; init; }
    public string BlockTypeName { get; init; } = "BlockBnnn";

    public override string ToString() => $"{TFN} [{EntityId:D}] ({Members.Count} members)";

}
