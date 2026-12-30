using Microsoft.CodeAnalysis;
using System.Collections.Generic;
using System.Linq;

namespace DTOMaker.MemBlox2.SrcGen;

public record class ParsedMember
{
    public Location Location { get; init; }
    public string FullName { get; init; }
    public string PropName { get; init; }
    public int Sequence { get; init; }
    public TypeFullName MemberType { get; init; }
    public ObsoleteInformation? ObsoleteInfo { get; init; }
    public bool IsBigEndian { get; init; }
    public string? FieldJsonName { get; init; }
    public EquatableArray<Diagnostic> Diagnostics { get; init; } = EquatableArray<Diagnostic>.Empty;

    public ParsedMember(Location location, string fullname, int sequence, TypeFullName memberType, IEnumerable<Diagnostic> diagnostics)
    {
        Location = location;
        FullName = fullname;
        Sequence = sequence;
        MemberType = memberType;
        Diagnostics = new EquatableArray<Diagnostic>(diagnostics);

        // derived properties
        PropName = fullname.Split('.').Last();
    }
}
