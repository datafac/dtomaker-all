using Microsoft.CodeAnalysis;
using System;

namespace DTOMaker.MemBlox2.SrcGen;

public record class Phase2Entity
{
    public TypeFullName TFN { get; init; } = new();
    public Guid EntityId { get; init; }
    public int ClassHeight { get; init; }
    public EquatableArray<OutputMember> Members { get; init; } = EquatableArray<OutputMember>.Empty;
    public Phase1Entity? BaseEntity { get; init; }
    public EquatableArray<Phase1Entity> DerivedEntities { get; init; } = EquatableArray<Phase1Entity>.Empty;
    public EquatableArray<Diagnostic> Diagnostics { get; init; } = EquatableArray<Diagnostic>.Empty;
    public ClassModifier ClassModifier { get; init; }
    public int BlockSizeqqq { get; init; }

    public override string ToString() => $"{TFN} [{EntityId:D}] ({Members.Count} members)";

}
