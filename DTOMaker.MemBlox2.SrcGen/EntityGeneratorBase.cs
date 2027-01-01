using Microsoft.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;

namespace DTOMaker.MemBlox2.SrcGen;

public enum ClassModifier
{
    Open = 0,
    Abstract,
    Sealed,
}

public abstract class EntityGeneratorBase
{
    private readonly StringBuilder _builder = new StringBuilder();
    private readonly TokenStack _tokenStack = new TokenStack();

    private readonly SourceGeneratorParameters _parameters;

    public EntityGeneratorBase(SourceGeneratorParameters parameters)
    {
        _parameters = parameters ?? throw new ArgumentNullException(nameof(parameters));
    }

    private string ReplaceTokens(string input)
    {
        ILanguage language = _parameters.Language;

        // note token recursion not supported
        var tokenPrefix = language.TokenPrefix.AsSpan();
        var tokenSuffix = language.TokenSuffix.AsSpan();

        ReadOnlySpan<char> inputSpan = input.AsSpan();

        // fast exit for lines with no tokens
        if (inputSpan.IndexOf(tokenPrefix) < 0) return input;

        StringBuilder result = new StringBuilder();
        bool replaced = false;
        int remainderPos = 0;
        do
        {
            ReadOnlySpan<char> remainder = inputSpan.Slice(remainderPos);
            int tokenPos = remainder.IndexOf(tokenPrefix);
            int tokenEnd = tokenPos < 0 ? -1 : remainder.Slice(tokenPos + tokenPrefix.Length).IndexOf(tokenSuffix);
            if (tokenPos >= 0 && tokenEnd >= 0)
            {
                // token found!
                var tokenSpan = remainder.Slice(tokenPos + tokenPrefix.Length, tokenEnd);
                string tokenName = tokenSpan.ToString();
                if (_tokenStack.Top.TryGetValue(tokenName, out var tokenValue))
                {
                    // replace valid token
                    // - emit prefix
                    // - emit token
                    // - calc remainder
                    ReadOnlySpan<char> prefix = remainder.Slice(0, tokenPos);
                    result.Append(prefix.ToString());
                    result.Append(language.GetValueAsCode(tokenValue));
                    remainderPos += (tokenPos + tokenPrefix.Length + tokenEnd + tokenSuffix.Length);
                    replaced = true;
                }
                else
                {
                    // invalid token - emit error then original line
                    result.Clear();
                    result.AppendLine($"#error The token '{language.TokenPrefix}{tokenName}{language.TokenSuffix}' on the following line is invalid.");
                    result.AppendLine(input);
                    return result.ToString();
                }
            }
            else
            {
                // no token - emit remainder and return
                result.Append(remainder.ToString());
                return result.ToString();
            }
        }
        while (replaced);

        return result.ToString();
    }

    protected void Emit(string line)
    {
        _builder.AppendLine(ReplaceTokens(line));
    }

    protected IDisposable NewScope(IReadOnlyDictionary<string, object?> tokens)
    {
        return _tokenStack.NewScope(tokens);
    }
    protected IDisposable NewScope(OutputMember member)
    {
        //string memberJsonName = member.FieldJsonName ?? $"_f{entity.ClassHeight:D2}_{member.Sequence:D3}";
        ILanguage language = _parameters.Language;
        var tokens = new Dictionary<string, object?>
        {
            ["MemberIsObsolete"] = member.IsObsolete,
            ["MemberObsoleteMessage"] = member.ObsoleteInfo?.Message ?? "",
            ["MemberObsoleteIsError"] = member.ObsoleteInfo?.IsError ?? false,
            ["MemberTypeImplName"] = member.MemberType.ShortImplName,
            ["MemberTypeIntfName"] = member.MemberType.ShortIntfName,
            ["MemberTypeIntfSpace"] = member.MemberType.IntfNameSpace,
            ["MemberTypeImplSpace"] = member.MemberType.ImplNameSpace,
            ["MemberThisSequence"] = member.Sequence,
            ["MemberThisSequenceD3"] = member.Sequence.ToString("D3"),
            ["MemberLastSequenceD3"] = (member.Sequence - 1).ToString("D3"),
            ["MemberName"] = member.Name,
            //["MemberJsonName"] = memberJsonName,
        };
        //tokens["MemberName"] = member.Name;
        //tokens["MemberJsonName"] = memberJsonName;
        //tokens["MemberThisSequence"] = member.Sequence;

        string memberType = member.MemberType.ShortImplName;
        tokens["MemberType"] = memberType;

        // ---------- MemBlox2 tokens ----------
        tokens["IsBigEndian"] = member.IsBigEndian;
        tokens["MemberThisSequenceR4"] = member.Sequence.ToString().PadLeft(4);
        tokens["MemberBELE"] = member.IsBigEndian ? "BE" : "LE";
        tokens["MemberTypeL7"] = memberType.PadRight(7);

        return _tokenStack.NewScope(tokens);
    }

    private static string GetClassModifier(ClassModifier classModifier)
    {
        return classModifier switch
        {
            ClassModifier.Open => "",
            ClassModifier.Abstract => "abstract",
            ClassModifier.Sealed => "sealed",
            _ => $"{classModifier}"
        };
    }

    protected IDisposable NewScope(Phase2Entity entity)
    {
        string implSpaceSuffix = entity.TFN.Impl.Space.Split('.').LastOrDefault() ?? "Generated";
        string baseImplNameSpace = entity.BaseEntity?.TFN.Impl.Space ?? $"{SpecialName.RuntimeBaseImplSpace}";
        string baseImplName = entity.BaseEntity?.TFN.Impl.Name ?? SpecialName.RuntimeBaseImplName;
        string entityId = entity.EntityId.ToString("D");
        string entityIdConst = '"' + entityId + '"';
        string classModifier = GetClassModifier(entity.ClassModifier);
        var tokens = new Dictionary<string, object?>()
        {
            ["ClassModifier"] = classModifier,
            ["IntfNameSpace"] = entity.TFN.Intf.Space,
            ["EntityIntfName"] = entity.TFN.Intf.Name,
            ["ImplNameSpace"] = entity.TFN.Impl.Space,
            ["EntityImplName"] = entity.TFN.Impl.Name,
            ["EntityId"] = entityId,
            ["EntityIdConst"] = entityIdConst,
            ["ClassHeight"] = entity.ClassHeight,
            ["BaseIntfNameSpace"] = entity.BaseEntity?.TFN.Intf.Space ?? SpecialName.RuntimeBaseIntfSpace,
            ["BaseIntfName"] = entity.BaseEntity?.TFN.Intf.Name ?? SpecialName.RuntimeBaseIntfName,
            ["BaseImplNameSpace"] = baseImplNameSpace,
            ["BaseImplName"] = baseImplName,
            ["BlockSize"] = entity.BlockSizeqqq,
        };
        if (entity.DerivedEntities.Count == 0)
        {
            // concrete
            tokens["AbstractNameSpace"] = baseImplNameSpace;
            tokens["AbstractEntity"] = baseImplName;
            tokens["ConcreteNameSpace"] = entity.TFN.Impl.Space;
            tokens["ConcreteEntity"] = entity.TFN.Impl.Name;
        }
        else
        {
            // abstract
            tokens["AbstractNameSpace"] = entity.TFN.Impl.Space;
            tokens["AbstractEntity"] = entity.TFN.Impl.Name;
            tokens["ConcreteNameSpace"] = null;
            tokens["ConcreteEntity"] = null;
        }
        return _tokenStack.NewScope(tokens);
    }

    protected IDisposable NewScope(OutputEntity entity)
    {
        string implSpaceSuffix = entity.TFN.Impl.Space.Split('.').LastOrDefault() ?? "Generated";
        string baseImplNameSpace = entity.BaseEntity?.TFN.Impl.Space ?? $"{SpecialName.RuntimeBaseImplSpace}";
        string baseImplName = entity.BaseEntity?.TFN.Impl.Name ?? SpecialName.RuntimeBaseImplName;
        string entityId = entity.EntityId.ToString("D");
        string entityIdConst = '"' + entityId + '"';
        string classModifier = GetClassModifier(entity.ClassModifier);
        var tokens = new Dictionary<string, object?>()
        {
            ["ClassModifier"] = classModifier,
            ["IntfNameSpace"] = entity.TFN.Intf.Space,
            ["EntityIntfName"] = entity.TFN.Intf.Name,
            ["ImplNameSpace"] = entity.TFN.Impl.Space,
            ["EntityImplName"] = entity.TFN.Impl.Name,
            ["EntityId"] = entityId,
            ["EntityIdConst"] = entityIdConst,
            ["ClassHeight"] = entity.ClassHeight,
            ["BaseIntfNameSpace"] = entity.BaseEntity?.TFN.Intf.Space ?? SpecialName.RuntimeBaseIntfSpace,
            ["BaseIntfName"] = entity.BaseEntity?.TFN.Intf.Name ?? SpecialName.RuntimeBaseIntfName,
            ["BaseImplNameSpace"] = baseImplNameSpace,
            ["BaseImplName"] = baseImplName,
            ["BlockSize"] = entity.BlockSizeqqq,
            ["BlockTypeName"] = entity.BlockTypeName,
            ["LastMemberSequenceD3"] = entity.Members.Count.ToString("D3"),
        };
        if (entity.DerivedEntities.Count == 0)
        {
            // concrete
            tokens["AbstractNameSpace"] = baseImplNameSpace;
            tokens["AbstractEntity"] = baseImplName;
            tokens["ConcreteNameSpace"] = entity.TFN.Impl.Space;
            tokens["ConcreteEntity"] = entity.TFN.Impl.Name;
        }
        else
        {
            // abstract
            tokens["AbstractNameSpace"] = entity.TFN.Impl.Space;
            tokens["AbstractEntity"] = entity.TFN.Impl.Name;
            tokens["ConcreteNameSpace"] = null;
            tokens["ConcreteEntity"] = null;
        }
        return _tokenStack.NewScope(tokens);
    }

    protected abstract void OnGenerate(OutputEntity entity);
    public string GenerateSourceText(OutputEntity entity)
    {
        var globalTokens = new Dictionary<string, object?>()
        {
            ["CopyrightYear"] = $"{DateTime.Now.Year:D4}",
            ["CopyrightOwner"] = "ACME Software Ltd"
        };
        using var globalScope = NewScope(globalTokens);
        using var entityScope = NewScope(entity);
        _builder.Clear();
        OnGenerate(entity);
        return _builder.ToString();
    }
}
