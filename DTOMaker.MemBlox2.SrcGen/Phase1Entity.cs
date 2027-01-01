using Microsoft.CodeAnalysis;
using System;

namespace DTOMaker.MemBlox2.SrcGen;

public record class Phase1Entity
{
    public Location Location { get; init; } = Location.None;
    public TypeFullName TFN { get; init; } = new();
    public Guid EntityId { get; init; }
    public int ClassHeight { get; init; }
    public EquatableArray<OutputMember> Members { get; init; } = EquatableArray<OutputMember>.Empty;
    public TypeFullName? BaseTFN { get; init; }
    public EquatableArray<Diagnostic> Diagnostics { get; init; } = EquatableArray<Diagnostic>.Empty;
    public ClassModifier ClassModifier { get; init; }
    public int BlockSizeqqq { get; init; }

    public override string ToString() => $"{TFN} [{EntityId:D}] ({Members.Count} members)";
}
