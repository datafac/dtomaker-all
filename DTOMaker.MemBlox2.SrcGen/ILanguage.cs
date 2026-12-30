namespace DTOMaker.MemBlox2.SrcGen;

public interface ILanguage
{
    string TokenPrefix { get; }
    string TokenSuffix { get; }
    string GetValueAsCode(object? value);
}
