namespace DTOMaker.MemBlox2.SrcGen;

public sealed record ObsoleteInformation
{
    public string Message { get; init; } = string.Empty;
    public bool IsError { get; init; }
}
