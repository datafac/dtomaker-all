namespace DTOMaker.MemBlox2.SrcGen;

public record class OutputDomain
{
    public EquatableArray<OutputEntity> Entities { get; init; } = EquatableArray<OutputEntity>.Empty;
}
