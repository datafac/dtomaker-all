using Microsoft.CodeAnalysis;

namespace DTOMaker.MemBlox2.SrcGen;

public sealed record OutputMember
{
    public Location Location { get; init; } = Location.None;
    public string Name { get; init; } = string.Empty;
    public int Sequence { get; init; }
    public TypeFullName MemberType { get; init; }
    public ObsoleteInformation? ObsoleteInfo { get; init; }
    public bool IsObsolete => ObsoleteInfo is not null;
    public bool IsBigEndian { get; init; }
    public string? FieldJsonName { get; init; }
    public EquatableArray<Diagnostic> Diagnostics { get; init; } = EquatableArray<Diagnostic>.Empty;
}
