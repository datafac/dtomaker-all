namespace DTOMaker.MemBlox2.SrcGen;

public class Language_CSharp : ILanguage
{
    private static readonly Language_CSharp _instance = new Language_CSharp();
    public static Language_CSharp Instance => _instance;

    private Language_CSharp()
    {
        TokenPrefix = "T_";
        TokenSuffix = "_";
    }

    public string TokenPrefix { get; } = "";
    public string TokenSuffix { get; } = "";

    public string GetValueAsCode(object? value)
    {
        return value switch
        {
            null => "null",
            string s => s,
            bool b => b ? "true" : "false",
            char c => $"'{c}'",
            float f => $"{f}F",
            double d => $"{d}D",
            short s => $"{s}S",
            ushort us => $"{us}US",
            int i => $"{i}",
            uint u => $"{u}U",
            long l => $"{l}L",
            ulong ul => $"{ul}UL",
            decimal m => $"{m}M",
            System.Guid g => $"new Guid(\"{g:D}\")",
            _ => $"{value}"
        };
    }
}
