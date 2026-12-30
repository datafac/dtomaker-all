using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;

namespace DTOMaker.MemBlox2.SrcGen;

public record class ParsedName
{
    public string FullName { get; } = string.Empty;
    public string Space { get; } = string.Empty;
    public string Name { get; } = string.Empty;

    public ParsedName() { }
    public ParsedName(string fullname)
    {
        FullName = fullname;
        int lastDotPos = fullname.AsSpan().LastIndexOf('.');
        Space = lastDotPos < 0 ? string.Empty : fullname.AsSpan().Slice(0, lastDotPos).ToString();
        Name = lastDotPos < 0 ? fullname : fullname.AsSpan().Slice(lastDotPos + 1).ToString();
    }

    public ParsedName(string space, string name)
    {
        Space = space;
        Name = name;
        FullName = space + "." + name;
    }

    public override string ToString() => FullName;
}
public readonly struct TypeFullName : IEquatable<TypeFullName>
{
    public readonly ParsedName Intf;
    public readonly ParsedName Impl;

    private readonly ImmutableArray<ITypeParameterSymbol> _typeParameters; // generics only
    private readonly ImmutableArray<ITypeSymbol> _typeArguments; // closed generics only
    private readonly string _fullName;

    private readonly string _implSpaceSuffix;

    private TypeFullName(ParsedName intf, ParsedName impl, ImmutableArray<ITypeParameterSymbol> typeParameters, ImmutableArray<ITypeSymbol> typeArguments, string implSpaceSuffix)
    {
        Intf = intf;
        Impl = impl;
        _typeParameters = typeParameters;
        _typeArguments = typeArguments;
        _fullName = Impl.Space + "." + MakeCSImplName(Impl.Name, typeParameters, typeArguments, implSpaceSuffix);
        _implSpaceSuffix = implSpaceSuffix;
    }

    public TypeFullName(ITypeSymbol ids, string implSpaceSuffix)
    {
        string nameSpace = ids.ContainingNamespace.ToDisplayString();
        Intf = new ParsedName(nameSpace, ids.Name);
        Impl = ids.TypeKind == TypeKind.Interface && ids.Name.StartsWith("I") ? new ParsedName(nameSpace + "." + implSpaceSuffix, ids.Name.Substring(1)) : Intf;
        _typeParameters = ids is INamedTypeSymbol nts1 ? nts1.TypeParameters : ImmutableArray<ITypeParameterSymbol>.Empty;
        _typeArguments = ids is INamedTypeSymbol nts2 ? nts2.TypeArguments : ImmutableArray<ITypeSymbol>.Empty;
        _fullName = Impl.Space + "." + MakeCSImplName(Impl.Name, _typeParameters, _typeArguments, implSpaceSuffix);
        _implSpaceSuffix = implSpaceSuffix;
    }

    public string IntfNameSpace => Intf.Space;
    public string ImplNameSpace => Impl.Space;
    public string ShortImplName => MakeCSImplName(Impl.Name, _typeParameters, _typeArguments, _implSpaceSuffix);
    public string ShortIntfName => MakeCSIntfName(Intf.Name, _typeParameters, _typeArguments);
    public string FullName => _fullName;
    public bool IsGeneric => _typeParameters.Length > 0;
    public bool IsClosed => (_typeArguments.Length == _typeParameters.Length)
                            && _typeArguments.All(ta => ta.Kind != SymbolKind.TypeParameter);

    public ImmutableArray<ITypeParameterSymbol> TypeParameters => _typeParameters;
    public ImmutableArray<ITypeSymbol> TypeArguments => _typeArguments;
    public TypeFullName AsOpenGeneric()
    {
        return new TypeFullName(Intf, Impl, _typeParameters, ImmutableArray<ITypeSymbol>.Empty, _implSpaceSuffix);
    }
    public TypeFullName AsClosedGeneric(ImmutableArray<ITypeSymbol> typeArguments)
    {
        return new TypeFullName(Intf, Impl, _typeParameters, typeArguments, _implSpaceSuffix);
    }

    public bool Equals(TypeFullName other) => string.Equals(_fullName, other._fullName, StringComparison.Ordinal);
    public override bool Equals(object? obj) => obj is TypeFullName other && Equals(other);
    public override int GetHashCode() => HashCode.Combine(_fullName);
    public static bool operator ==(TypeFullName left, TypeFullName right) => left.Equals(right);
    public static bool operator !=(TypeFullName left, TypeFullName right) => !left.Equals(right);
    public override string ToString()
    {
        string intf = (Intf.Space == Impl.Space) ? Intf.Name : Intf.FullName;
        return $"{Impl.FullName} : {intf}";
    }

    /// <summary>
    /// Creates a unique entity name with closed generic arguments
    /// </summary>
    /// <param name="name"></param>
    /// <param name="typeParameters"></param>
    /// <param name="typeArguments"></param>
    /// <returns></returns>
    private static string MakeCSImplName(string name, ImmutableArray<ITypeParameterSymbol> typeParameters, ImmutableArray<ITypeSymbol> typeArguments, string implSpaceSuffix)
    {
        if (typeParameters.Length == 0) return name;

        StringBuilder result = new StringBuilder();
        result.Append(name);
        result.Append('_');
        result.Append(typeParameters.Length);
        for (int i = 0; i < typeParameters.Length; i++)
        {
            result.Append('_');
            if (i < typeArguments.Length && typeArguments[i].Kind == SymbolKind.NamedType)
            {
                var aTFN = new TypeFullName(typeArguments[i], implSpaceSuffix);
                result.Append(aTFN.ShortImplName);
            }
            else
            {
                result.Append($"T{i}");
            }
        }
        return result.ToString();
    }

    /// <summary>
    /// Reconstructs the open or closed CSharp interface name. This should be the same as that given in the source model.
    /// </summary>
    /// <param name="name"></param>
    /// <param name="typeParameters"></param>
    /// <param name="typeArguments"></param>
    /// <returns></returns>
    private static string MakeCSIntfName(string name, ImmutableArray<ITypeParameterSymbol> typeParameters, ImmutableArray<ITypeSymbol> typeArguments)
    {
        if (typeParameters.Length == 0) return name;

        StringBuilder result = new StringBuilder();
        result.Append(name);
        result.Append('<');
        for (int i = 0; i < typeParameters.Length; i++)
        {
            if (i > 0) result.Append(", ");
            if (i < typeArguments.Length)
            {
                var ta = typeArguments[i];
                result.Append(ta.Name);
            }
            else
            {
                var tp = typeParameters[i];
                result.Append(tp.Name);
            }
        }
        result.Append('>');
        return result.ToString();
    }
}

public interface ILanguage
{
    string TokenPrefix { get; }
    string TokenSuffix { get; }
    string GetValueAsCode(object? value);
}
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

public sealed record class SourceGeneratorParameters
{
    /// <summary>
    /// Gets the language configuration used for processing or interpreting content.
    /// </summary>
    public ILanguage Language { get; init; } = Language_CSharp.Instance;

    /// <summary>
    /// The suffix appended to implementation namespaces. This is a
    /// constant defined by each source generator template and runtime, and 
    /// cannot be changed easily.
    /// </summary>
    public string ImplSpaceSuffix { get; init; } = "Generated";
}
public readonly struct EquatableArray<T> : IEquatable<EquatableArray<T>>, IReadOnlyCollection<T>
    where T : IEquatable<T>
{
    private static readonly EquatableArray<T> _empty = new EquatableArray<T>();
    public static EquatableArray<T> Empty => _empty;

    private readonly ImmutableArray<T> _array;

    public EquatableArray() => _array = ImmutableArray<T>.Empty;
    public EquatableArray(IEnumerable<T> items) => _array = ImmutableArray.CreateRange(items);

    public int Count => _array.Length;
    public ImmutableArray<T> Array => _array;


    public bool Equals(EquatableArray<T> other) => _array.AsSpan().SequenceEqual(other.Array.AsSpan());
    public override bool Equals(object? obj) => obj is EquatableArray<T> other && Equals(other);
    public static bool operator ==(EquatableArray<T> left, EquatableArray<T> right) => left.Equals(right);
    public static bool operator !=(EquatableArray<T> left, EquatableArray<T> right) => !left.Equals(right);

    public override int GetHashCode()
    {
        HashCode hashCode = default;
        hashCode.Add(_array.Length);
        for (int i = 0; i < _array.Length; i++)
        {
            hashCode.Add(_array[i]);
        }
        return hashCode.ToHashCode();
    }

    public IEnumerator<T> GetEnumerator() => ((IEnumerable<T>)_array).GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => ((IEnumerable<T>)_array).GetEnumerator();
}
public sealed record ObsoleteInformation
{
    public string Message { get; init; } = string.Empty;
    public bool IsError { get; init; }
}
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
public record class Phase1Entity
{
    public Location Location { get; init; } = Location.None;
    public TypeFullName TFN { get; init; } = new();
    public Guid EntityId { get; init; }
    public int ClassHeight { get; init; }
    public EquatableArray<OutputMember> Members { get; init; } = EquatableArray<OutputMember>.Empty;
    public TypeFullName? BaseTFN { get; init; }
    public EquatableArray<Diagnostic> Diagnostics { get; init; } = EquatableArray<Diagnostic>.Empty;
    public int BlockSize { get; init; }

    public override string ToString() => $"{TFN} [{EntityId:D}] ({Members.Count} members)";
}
public record class Phase2Entity
{
    public TypeFullName TFN { get; init; } = new();
    public Guid EntityId { get; init; }
    public int ClassHeight { get; init; }
    public EquatableArray<OutputMember> Members { get; init; } = EquatableArray<OutputMember>.Empty;
    public Phase1Entity? BaseEntity { get; init; }
    public EquatableArray<Phase1Entity> DerivedEntities { get; init; } = EquatableArray<Phase1Entity>.Empty;
    public EquatableArray<Diagnostic> Diagnostics { get; init; } = EquatableArray<Diagnostic>.Empty;
    public int BlockSize { get; init; }

    public override string ToString() => $"{TFN} [{EntityId:D}] ({Members.Count} members)";

}

public record class OutputDomain
{
    public EquatableArray<OutputEntity> Entities { get; init; } = EquatableArray<OutputEntity>.Empty;
}

public record class OutputEntity
{
    public TypeFullName TFN { get; init; } = new();
    public Guid EntityId { get; init; }
    public int ClassHeight { get; init; }
    public EquatableArray<OutputMember> Members { get; init; } = EquatableArray<OutputMember>.Empty;
    public Phase2Entity? BaseEntity { get; init; }
    public EquatableArray<Phase2Entity> DerivedEntities { get; init; } = EquatableArray<Phase2Entity>.Empty;
    public EquatableArray<Diagnostic> Diagnostics { get; init; } = EquatableArray<Diagnostic>.Empty;

    /// <summary>
    /// The MemBlox2 entity block length in bytes.
    /// </summary>
    public int BlockSize { get; init; }

    public override string ToString() => $"{TFN} [{EntityId:D}] ({Members.Count} members)";

}
internal static class SpecialName
{
    public const string RuntimeBaseIntfSpace = "DTOMaker.Models";
    public const string RuntimeBaseIntfName = "IEntityBase";
    public const string RuntimeBaseImplSpace = "DTOMaker.Runtime";
    public const string RuntimeBaseImplName = "EntityBase";
}
public static class DiagnosticCategory
{
    public const string Design = "DTOMaker.Design";
    public const string Naming = "DTOMaker.Naming";
    public const string Syntax = "DTOMaker.Syntax";
    public const string Other = "DTOMaker.Other";
}
internal static class DiagnosticsEN
{
    private static DiagnosticDescriptor Create(DiagnosticSeverity sev, string cat, string id, string title, string desc)
    {
        return new DiagnosticDescriptor(id, title, desc, cat, sev, true);
    }

    public static readonly DiagnosticDescriptor INF01 = Create(DiagnosticSeverity.Info, DiagnosticCategory.Other, nameof(INF01), "Source generated", "Source generation complete.");
    public static readonly DiagnosticDescriptor DME01 = Create(DiagnosticSeverity.Error, DiagnosticCategory.Syntax, nameof(DME01), "Invalid argument count", "Attribute has incorrect number of arguments.");
    public static readonly DiagnosticDescriptor DME02 = Create(DiagnosticSeverity.Error, DiagnosticCategory.Syntax, nameof(DME02), "Invalid argument value", "The argument value is invalid or out of range.");
    public static readonly DiagnosticDescriptor DME03 = Create(DiagnosticSeverity.Error, DiagnosticCategory.Design, nameof(DME03), "Invalid entity id", "The interface must have a unique id that is a non-default Guid value.");
    public static readonly DiagnosticDescriptor DME04 = Create(DiagnosticSeverity.Error, DiagnosticCategory.Design, nameof(DME04), "Invalid member sequence", "The sequence number must be positive and unique within the entity.");
    //public static readonly DiagnosticDescriptor DME10 = Create(DiagnosticSeverity.Error, DiagnosticCategory.Design, nameof(DME10), "Invalid member type", "The member type is not supported. Are you missing a converter?");
    public static readonly DiagnosticDescriptor DME11 = Create(DiagnosticSeverity.Error, DiagnosticCategory.Design, nameof(DME11), "Member sequence issue", "Member sequence numbers must start at 1 and increase monotonically.");
    public static readonly DiagnosticDescriptor DME12 = Create(DiagnosticSeverity.Error, DiagnosticCategory.Design, nameof(DME12), "Duplicate entity id", "Duplicate entity id. This entity has the same id as: {0}");
    public static readonly DiagnosticDescriptor DME14 = Create(DiagnosticSeverity.Error, DiagnosticCategory.Design, nameof(DME14), "Invalid base entity", "Invalid or missing base entity. Do all entities have [Entity] attributes?");
}
public record class ParsedEntity
{
    public Location Location { get; init; }
    public TypeFullName TFN { get; init; } = new();
    public Guid EntityId { get; init; }
    public TypeFullName? BaseTFN { get; init; } = null;
    public EquatableArray<Diagnostic> Diagnostics { get; init; } = EquatableArray<Diagnostic>.Empty;
    public int BlockSize { get; init; }

    public ParsedEntity(Location location, TypeFullName tfn, Guid entityId, TypeFullName? baseTFN, IEnumerable<Diagnostic> diagnostics)
    {
        Location = location;
        TFN = tfn;
        EntityId = entityId;
        BaseTFN = baseTFN;
        Diagnostics = new EquatableArray<Diagnostic>(diagnostics);
    }

    public override string ToString() => $"{TFN} [{EntityId:D}]";
}
public abstract class SourceGeneratorBase : IIncrementalGenerator
{
    public const string EntityAttribute = nameof(EntityAttribute);
    public const string MemberAttribute = nameof(MemberAttribute);
    public const string ObsoleteAttribute = nameof(ObsoleteAttribute);
    public const string NameAttribute = nameof(NameAttribute);
    public const string EndianAttribute = nameof(EndianAttribute);
    public const int BlobIdV1Size = 64;

    protected abstract SourceGeneratorParameters OnBeginInitialize(IncrementalGeneratorInitializationContext context);
    protected abstract void OnEndInitialize(IncrementalGeneratorInitializationContext context, IncrementalValuesProvider<OutputEntity> model);

    // determine the namespace the syntax node is declared in, if any
    static string GetNamespace(BaseTypeDeclarationSyntax syntax)
    {
        // If we don't have a namespace at all we'll return an empty string
        // This accounts for the "default namespace" case
        string nameSpace = string.Empty;

        // Get the containing syntax node for the type declaration
        // (could be a nested type, for example)
        SyntaxNode? potentialNamespaceParent = syntax.Parent;

        // Keep moving "out" of nested classes etc until we get to a namespace
        // or until we run out of parents
        while (potentialNamespaceParent != null &&
                potentialNamespaceParent is not NamespaceDeclarationSyntax
                && potentialNamespaceParent is not FileScopedNamespaceDeclarationSyntax)
        {
            potentialNamespaceParent = potentialNamespaceParent.Parent;
        }

        // Build up the final namespace by looping until we no longer have a namespace declaration
        if (potentialNamespaceParent is BaseNamespaceDeclarationSyntax namespaceParent)
        {
            // We have a namespace. Use that as the type
            nameSpace = namespaceParent.Name.ToString();

            // Keep moving "out" of the namespace declarations until we 
            // run out of nested namespace declarations
            while (true)
            {
                if (namespaceParent.Parent is not NamespaceDeclarationSyntax parent)
                {
                    break;
                }

                // Add the outer namespace as a prefix to the final namespace
                nameSpace = $"{namespaceParent.Name}.{nameSpace}";
                namespaceParent = parent;
            }
        }

        // return the final namespace
        return nameSpace;
    }

    protected static Diagnostic? TryGetAttributeArgumentValue<T>(AttributeData attrData, Location location, int index, bool isRequired, Action<T> action, Func<string, T>? converter = null)
    {
        object? input = attrData.ConstructorArguments[index].Value;
        if (input is null && !isRequired) return null;
        if (input is T value1)
        {
            action(value1);
            return null;
        }
        if (converter is not null && input is string valueStr)
        {
            T value2 = converter(valueStr);
            action(value2);
            return null;
        }

        return Diagnostic.Create(DiagnosticsEN.DME02, location);
    }

    private static Diagnostic? CheckAttributeArguments(AttributeData attrData, Location location, int expectedCount)
    {
        var attrArgs = attrData.ConstructorArguments;
        if (attrArgs.Length == expectedCount)
            return null;

        return Diagnostic.Create(DiagnosticsEN.DME01, location);
    }

    private ParsedMember? GetParsedMember(GeneratorAttributeSyntaxContext ctx, SourceGeneratorParameters srcGenParams)
    {
        List<Diagnostic> diagnostics = new();
        SemanticModel semanticModel = ctx.SemanticModel;
        SyntaxNode syntaxNode = ctx.TargetNode;
        Location location = syntaxNode.GetLocation();

        if (syntaxNode is not PropertyDeclarationSyntax propDeclarationSyntax)
        {
            // something went wrong
            return null;
        }

        // Get the semantic representation of the enum syntax
        ISymbol? declSynbol = semanticModel.GetDeclaredSymbol(propDeclarationSyntax);
        if (declSynbol is not IPropertySymbol propSymbol)
        {
            // something went wrong
            return null;
        }

        string fullname = propSymbol.ToString();

        TypeFullName tfn = GetTypeInfo(propSymbol.Type, srcGenParams.ImplSpaceSuffix);

        // Get the namespace the enum is declared in, if any
        int sequence = 0;
        bool isObsolete = false;
        string obsoleteMessage = string.Empty;
        bool obsoleteIsError = false;
        bool isBigEndian = false;
        string? fieldJsonName = null;

        // Loop through all of the attributes on the interface
        foreach (AttributeData attributeData in propSymbol.GetAttributes())
        {
            string? attrName = attributeData.AttributeClass?.Name;
            var attributeArguments = attributeData.ConstructorArguments;
            Diagnostic? diagnostic = null;
            switch (attrName)
            {
                case null:
                    break;
                case MemberAttribute:
                    // get sequence
                    diagnostic = attributeArguments.Length switch
                    {
                        1 => TryGetAttributeArgumentValue<int>(attributeData, location, 0, true, (x) => { sequence = x; }),
                        3 => TryGetAttributeArgumentValue<int>(attributeData, location, 0, true, (x) => { sequence = x; })
                             ?? TryGetAttributeArgumentValue<short>(attributeData, location, 1, false, (x) => { }) // not used
                             ?? TryGetAttributeArgumentValue<INamedTypeSymbol>(attributeData, location, 2, false, (x) => { }), // not used
                        _ => Diagnostic.Create(DiagnosticsEN.DME01, location),
                    };
                    break;
                case ObsoleteAttribute:
                    isObsolete = true;
                    diagnostic = attributeArguments.Length switch
                    {
                        0 => null,
                        1 => TryGetAttributeArgumentValue<string>(attributeData, location, 0, true, (x) => { obsoleteMessage = x; }),
                        2 => TryGetAttributeArgumentValue<string>(attributeData, location, 0, true, (x) => { obsoleteMessage = x; })
                            ?? TryGetAttributeArgumentValue<bool>(attributeData, location, 1, true, (x) => { obsoleteIsError = x; }),
                        _ => Diagnostic.Create(DiagnosticsEN.DME01, location),
                    };
                    break;
                case NameAttribute: // used by JSON
                    diagnostic
                        = CheckAttributeArguments(attributeData, location, 1)
                        ?? TryGetAttributeArgumentValue<string>(attributeData, location, 0, true, (x) => { fieldJsonName = x; });
                    break;
                case EndianAttribute: // used by MemBlox2
                    diagnostic
                        = CheckAttributeArguments(attributeData, location, 1)
                        ?? TryGetAttributeArgumentValue<bool>(attributeData, location, 0, true, (x) => { isBigEndian = x; });
                    break;
                default:
                    // ignore other attributes
                    diagnostic = null;
                    break;
            }

            if (diagnostic is not null)
            {
                diagnostics.Add(diagnostic);
            }
        }

        if (sequence <= 0)
        {
            diagnostics.Add(Diagnostic.Create(DiagnosticsEN.DME04, location));
        }

        var result = new ParsedMember(location, fullname, sequence, tfn, diagnostics)
        {
            ObsoleteInfo = isObsolete
                ? new ObsoleteInformation() { Message = obsoleteMessage, IsError = obsoleteIsError }
                : null,
            IsBigEndian = isBigEndian,
            FieldJsonName = fieldJsonName,
        };

        return result;
    }

    private static TypeFullName GetTypeInfo(ITypeSymbol typeSymbol, string implSpaceSuffix)
    {
        TypeFullName tfn = new TypeFullName(typeSymbol, implSpaceSuffix);
        if (typeSymbol is INamedTypeSymbol namedTypeSymbol)
        {
            if (namedTypeSymbol.IsGenericType && namedTypeSymbol.Name == "Nullable" && namedTypeSymbol.TypeArguments.Length == 1)
            {
                // nullable value type
                ITypeSymbol typeArg0 = namedTypeSymbol.TypeArguments[0];
                tfn = new TypeFullName(typeArg0, implSpaceSuffix);
            }
        }
        return tfn;
    }

    protected abstract ParsedEntity OnCustomizeParsedEntity(ParsedEntity parsedEntity, Location location);

    private ParsedEntity? GetParsedEntity(GeneratorAttributeSyntaxContext ctx, SourceGeneratorParameters srcGenParams)
    {
        List<Diagnostic> diagnostics = new();
        SemanticModel semanticModel = ctx.SemanticModel;
        SyntaxNode syntaxNode = ctx.TargetNode;
        Location location = syntaxNode.GetLocation();

        if (syntaxNode is not InterfaceDeclarationSyntax intfDeclarationSyntax)
        {
            // something went wrong
            return null;
        }

        // Get the semantic representation of the enum syntax
        if (semanticModel.GetDeclaredSymbol(intfDeclarationSyntax) is not INamedTypeSymbol intfSymbol)
        {
            // something went wrong
            return null;
        }

        // Get the namespace the enum is declared in, if any
        Guid entityId = Guid.Empty;
        int blockSize = 0;

        // Loop through all of the attributes on the interface
        foreach (AttributeData attributeData in intfSymbol.GetAttributes())
        {
            string? attrName = attributeData.AttributeClass?.Name;
            Diagnostic? diagnostic = null;
            switch (attrName)
            {
                case EntityAttribute:
                    // get entity id and layout algo
                    diagnostic =
                        CheckAttributeArguments(attributeData, location, 2)
                        ?? TryGetAttributeArgumentValue<Guid>(attributeData, location, 0, false, (x) => { entityId = x; }, (s) => Guid.TryParse(s, out var eeid) ? eeid : Guid.Empty)
                        ?? TryGetAttributeArgumentValue<int>(attributeData, location, 1, false, (x) => { blockSize = x; })
                        ;
                    break;
                default:
                    // ignore other attributes
                    diagnostic = null;
                    break;
            }

            if (diagnostic is not null)
            {
                diagnostics.Add(diagnostic);
            }
        }

        if (entityId == Guid.Empty)
        {
            diagnostics.Add(Diagnostic.Create(DiagnosticsEN.DME03, location));
        }

        var baseIntf = intfSymbol.Interfaces.FirstOrDefault();
        TypeFullName? baseTFN = baseIntf is not null ? new TypeFullName(baseIntf, srcGenParams.ImplSpaceSuffix) : null;
        var result = new ParsedEntity(location, new TypeFullName(intfSymbol, srcGenParams.ImplSpaceSuffix), entityId, baseTFN, diagnostics)
        {
            BlockSize = blockSize,
        };

        result = OnCustomizeParsedEntity(result, location);

        return result;
    }

    private static int GetClassHeight(ParsedEntity thisEntity, ImmutableArray<ParsedEntity> allEntities)
    {
        if (thisEntity.BaseTFN is null) return 1; // we are root
        var parentEntity = allEntities.FirstOrDefault(e => e.TFN.Intf == thisEntity.BaseTFN?.Intf);
        if (parentEntity is null) return 1; // parent not found
        return 1 + GetClassHeight(parentEntity, allEntities);
    }

    private static bool HasValidBase(ParsedEntity thisEntity, ImmutableArray<ParsedEntity> allEntities)
    {
        if (thisEntity.BaseTFN is null) return false;

        // special case for IEntityBase
        if (thisEntity.BaseTFN.Value.Intf.Name == SpecialName.RuntimeBaseIntfName
            && thisEntity.BaseTFN.Value.Intf.Space == SpecialName.RuntimeBaseIntfSpace) return true;

        var baseEntity = allEntities.FirstOrDefault(e => e.TFN.Intf == thisEntity.BaseTFN?.Intf);
        if (baseEntity is null)
            return false;
        else
            return true;
    }

    private static List<Phase1Entity> GetDerivedEntities1(TypeFullName parentTFN, ImmutableArray<Phase1Entity> allEntities)
    {
        var derivedEntities = new List<Phase1Entity>();
        foreach (var entity in allEntities)
        {
            if (entity.BaseTFN == parentTFN)
            {
                // found derived
                derivedEntities.Add(entity);
                // now recurse
                derivedEntities.AddRange(GetDerivedEntities1(entity.TFN, allEntities));
            }
        }
        return derivedEntities;
    }

    private static List<Phase2Entity> GetDerivedEntities2(TypeFullName parentTFN, ImmutableArray<Phase2Entity> allEntities)
    {
        var derivedEntities = new List<Phase2Entity>();
        foreach (var entity in allEntities)
        {
            if (entity.BaseEntity is not null && entity.BaseEntity.TFN == parentTFN)
            {
                // found derived
                derivedEntities.Add(entity);
                // now recurse
                derivedEntities.AddRange(GetDerivedEntities2(entity.TFN, allEntities));
            }
        }
        return derivedEntities;
    }

    internal Phase1Entity ResolveMembers(ParsedEntity entity, ImmutableArray<ParsedMember> members, ImmutableArray<ParsedEntity> entities, SourceGeneratorParameters srcGenParams)
    {
        string prefix = entity.TFN.Intf.FullName + ".";
        var outputMembers = new List<OutputMember>();
        var newDiagnostics = new List<Diagnostic>();
        int expectedMemberSequence = 1;

        foreach (ParsedMember member in members.OrderBy(m => m.Sequence))
        {
            if (member.FullName.StartsWith(prefix, StringComparison.Ordinal))
            {
                // check for member sequence issues
                if (member.Sequence != expectedMemberSequence)
                {
                    newDiagnostics.Add(Diagnostic.Create(DiagnosticsEN.DME11, member.Location));
                }
                expectedMemberSequence++;

                // emit member
                outputMembers.Add(new OutputMember()
                {
                    Location = member.Location,
                    Name = member.PropName,
                    Sequence = member.Sequence,
                    MemberType = member.MemberType,
                    ObsoleteInfo = member.ObsoleteInfo,
                    Diagnostics = member.Diagnostics,
                    IsBigEndian = member.IsBigEndian,
                    FieldJsonName = member.FieldJsonName,
                });
            }
            else
            {
                // not our member, ignore
            }
        }

        int classHeight = GetClassHeight(entity, entities);

        // check base is valid
        if (!HasValidBase(entity, entities))
        {
            newDiagnostics.Add(Diagnostic.Create(DiagnosticsEN.DME14, entity.Location));
        }

        var result = new Phase1Entity()
        {
            Location = entity.Location,
            TFN = entity.TFN,
            EntityId = entity.EntityId,
            ClassHeight = classHeight,
            Members = new EquatableArray<OutputMember>(outputMembers.OrderBy(m => m.Sequence)),
            BaseTFN = entity.BaseTFN,
            Diagnostics = newDiagnostics.Count > 0
                ? new EquatableArray<Diagnostic>(entity.Diagnostics.Concat(newDiagnostics))
                : entity.Diagnostics,
            BlockSize = entity.BlockSize,
        };

        return result;
    }

    public static Phase2Entity ResolveEntities1(Phase1Entity entity, ImmutableArray<Phase1Entity> allEnts)
    {
        var newDiagnostics = new List<Diagnostic>();
        var baseEntity = allEnts.FirstOrDefault(e => e.TFN == entity.BaseTFN);
        List<Phase1Entity> derivedEntities = GetDerivedEntities1(entity.TFN, allEnts);

        // check entity id uniqueness
        var duplicateEntities = allEnts.Where(e => e.EntityId == entity.EntityId).ToArray();
        if (duplicateEntities.Length > 1)
        {
            var clashingEntity = duplicateEntities.Where(e => e.TFN != entity.TFN).First();
            newDiagnostics.Add(Diagnostic.Create(DiagnosticsEN.DME12, entity.Location, clashingEntity.TFN.FullName));
        }
        return new Phase2Entity()
        {
            TFN = entity.TFN,
            EntityId = entity.EntityId,
            ClassHeight = entity.ClassHeight,
            Members = entity.Members,
            BaseEntity = baseEntity,
            DerivedEntities = new EquatableArray<Phase1Entity>(derivedEntities.OrderBy(e => e.TFN.Intf.FullName)),
            Diagnostics = newDiagnostics.Count > 0
                ? new EquatableArray<Diagnostic>(entity.Diagnostics.Concat(newDiagnostics))
                : entity.Diagnostics,
            BlockSize = entity.BlockSize,
        };
    }

    public OutputEntity ResolveEntities2(Phase2Entity entity, ImmutableArray<Phase2Entity> allEnts)
    {
        var baseEntity = allEnts.FirstOrDefault(e => e.TFN == entity.BaseEntity?.TFN);
        List<Phase2Entity> derivedEntities = GetDerivedEntities2(entity.TFN, allEnts);

        var result = new OutputEntity()
        {
            TFN = entity.TFN,
            EntityId = entity.EntityId,
            ClassHeight = entity.ClassHeight,
            Members = entity.Members,
            BaseEntity = baseEntity,
            DerivedEntities = new EquatableArray<Phase2Entity>(derivedEntities.OrderBy(e => e.TFN.Intf.FullName)),
            Diagnostics = entity.Diagnostics,
            BlockSize = entity.BlockSize,
        };

        return result;
    }

    protected void EmitDiagnostics(SourceProductionContext spc, OutputEntity ent)
    {
        foreach (var diagnostic in ent.Diagnostics)
        {
            spc.ReportDiagnostic(diagnostic);
        }
        foreach (var member in ent.Members)
        {
            foreach (var diagnostic in member.Diagnostics)
            {
                spc.ReportDiagnostic(diagnostic);
            }
        }
    }

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        // do derived stuff
        SourceGeneratorParameters srcGenParams = OnBeginInitialize(context);

        // filter for entities
        IncrementalValuesProvider<ParsedEntity> parsedEntities1 = context.SyntaxProvider
            .ForAttributeWithMetadataName(
                "DTOMaker.Models.EntityAttribute",
                predicate: static (syntaxNode, _) => syntaxNode is InterfaceDeclarationSyntax,
                transform: (ctx, _) => GetParsedEntity(ctx, srcGenParams))
            .Where(static e => e is not null)!;

        // filter for Members
        IncrementalValuesProvider<ParsedMember> parsedMembers = context.SyntaxProvider
            .ForAttributeWithMetadataName(
                "DTOMaker.Models.MemberAttribute",
                predicate: static (syntaxNode, _) => syntaxNode is PropertyDeclarationSyntax,
                transform: (ctx, _) => GetParsedMember(ctx, srcGenParams))
            .Where(static m => m is not null)!;

        var parsedMatrix = parsedEntities1.Collect().Combine(parsedMembers.Collect());

        // resolve members and class height
        IncrementalValuesProvider<Phase1Entity> phase1Entities = parsedEntities1.Combine(parsedMatrix)
            .Select((pair, _) =>
            {
                var entity = pair.Left;
                var members = pair.Right.Right;
                var allents = pair.Right.Left;
                return ResolveMembers(entity, members, allents, srcGenParams);
            });

        // resolve base entity and derived entities
        IncrementalValuesProvider<Phase2Entity> phase2Entities = phase1Entities.Combine(phase1Entities.Collect())
            .Select((pair, _) =>
            {
                var entity = pair.Left;
                var allEnts = pair.Right;
                return ResolveEntities1(entity, allEnts);
            })
            .Where(e => e.TFN.IsClosed);

        IncrementalValuesProvider<OutputEntity> outputEntities = phase2Entities.Combine(phase2Entities.Collect())
            .Select((pair, _) =>
            {
                var entity = pair.Left;
                var allEnts = pair.Right;
                return ResolveEntities2(entity, allEnts);
            })
            .Where(e => e.TFN.IsClosed);

        // generate summary
        context.RegisterSourceOutput(outputEntities.Collect(), (spc, entities) =>
        {
            var sortedEntities = entities.OrderBy(e => e.TFN.FullName).ToImmutableArray();
            // generate global helpers
            {
                string nameSpace = sortedEntities.FirstOrDefault()?.TFN.Intf.Space ?? "GeneratedNamespace";
                var sb = new StringBuilder();
                sb.AppendLine("// <auto-generated/>");
                sb.AppendLine("// Entities:");
                foreach (var entity in sortedEntities)
                {
                    sb.AppendLine($"// - {entity.TFN.Intf.Space}.{entity.TFN.Intf.Name} ({entity.Members.Count} members)");
                }
                sb.AppendLine("// End.");
                spc.AddSource($"{nameSpace}.Global.g.cs", SourceText.From(sb.ToString(), Encoding.UTF8));
            }
            // generate domain helpers
            {
                string nameSpace = sortedEntities.FirstOrDefault()?.TFN.Impl.Space ?? "GeneratedNamespace";
                var sb = new StringBuilder();
                sb.AppendLine("// <auto-generated/>");
                sb.AppendLine("// Entities:");
                foreach (var entity in sortedEntities)
                {
                    sb.AppendLine($"// - {entity.TFN.Impl.Space}.{entity.TFN.Impl.Name} ({entity.Members.Count} members)");
                }
                sb.AppendLine("// End.");
                string hintName = $"{nameSpace}.Domain.g.cs";
                spc.AddSource(hintName, SourceText.From(sb.ToString(), Encoding.UTF8));
            }
        });

        // emit metadata in json format
        //IncrementalValueProvider<string?> projectDirProvider = context.AnalyzerConfigOptionsProvider
        //    .Select(static (provider, _) =>
        //    {
        //        provider.GlobalOptions.TryGetValue("build_property.projectdir", out string? projectDirectory);
        //        return projectDirectory;
        //    });

        //string? projectDirectory = null;
        //context.RegisterSourceOutput(
        //    projectDirProvider,
        //    (context, source) =>
        //    {
        //        projectDirectory = source;
        //    });

        //IncrementalValuesProvider<ModelEntity> modelEntities = parsedEntities
        //    .Select((mi, _) => new ModelEntity
        //    {
        //        NameSpace = mi.NameSpace,
        //        IntfName = mi.IntfName,
        //        EntityId = mi.EntityId,
        //        Members = new EquatableArray<ModelMember>(mi.Values.Select(v => new ModelMember { PropName = v }).ToArray())
        //    });
        //context.RegisterSourceOutput(modelEntities.Collect(), (spc, entities) =>
        //{
        //    ModelMetadata metadata = new()
        //    {
        //        Entities = new EquatableArray<ModelEntity>(entities.ToArray())
        //    };
        //    string metadataText = metadata.ToString();
        //    spc.AddSource("Metadata.g.json", SourceText.From(metadataText, Encoding.UTF8));
        //});

        // emit entity related diagnostics
        context.RegisterSourceOutput(outputEntities, EmitDiagnostics);

        context.RegisterSourceOutput(context.CompilationProvider, (spc, compilation) =>
        {
            // This is a way to check that the source generator is running
            // You can remove this diagnostic if you don't need it
            spc.ReportDiagnostic(Diagnostic.Create(DiagnosticsEN.INF01, Location.None));
        });

        // do derived stuff
        OnEndInitialize(context, outputEntities);
    }
}

internal sealed class TokenStack
{
    private class Disposer : IDisposable
    {
        private readonly Stack<ImmutableDictionary<string, object?>> _stack;
        public Disposer(Stack<ImmutableDictionary<string, object?>> stack) => _stack = stack;

        private volatile bool _disposed;
        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            _stack.Pop();
        }
    }

    private readonly Stack<ImmutableDictionary<string, object?>> _stack = new Stack<ImmutableDictionary<string, object?>>();
    public TokenStack() => _stack.Push(ImmutableDictionary<string, object?>.Empty);
    public ImmutableDictionary<string, object?> Top => _stack.Peek();
    public IDisposable NewScope(IReadOnlyDictionary<string, object?> tokens)
    {
        var oldScope = _stack.Peek();
        var newScope = oldScope.SetItems(tokens);
        _stack.Push(newScope);
        return new Disposer(_stack);
    }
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
    protected IDisposable NewScope(OutputEntity entity, OutputMember member)
    {
        string memberJsonName = member.FieldJsonName ?? $"_f{entity.ClassHeight:D2}_{member.Sequence:D3}";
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
            ["MemberSequence"] = member.Sequence,
            ["MemberName"] = member.Name,
            ["MemberJsonName"] = memberJsonName,
        };
        tokens["MemberName"] = member.Name;
        tokens["MemberJsonName"] = memberJsonName;
        tokens["MemberSequence"] = member.Sequence;

        string memberType = member.MemberType.ShortImplName;
        tokens["MemberType"] = memberType;

        // ---------- MemBlox2 tokens ----------
        tokens["IsBigEndian"] = member.IsBigEndian;
        tokens["MemberSequenceR4"] = member.Sequence.ToString().PadLeft(4);
        tokens["MemberBELE"] = member.IsBigEndian ? "BE" : "LE";
        tokens["MemberTypeL7"] = memberType.PadRight(7);

        return _tokenStack.NewScope(tokens);
    }

    protected IDisposable NewScope(Phase2Entity entity)
    {
        string implSpaceSuffix = entity.TFN.Impl.Space.Split('.').LastOrDefault() ?? "Generated";
        string baseImplNameSpace = entity.BaseEntity?.TFN.Impl.Space ?? $"{SpecialName.RuntimeBaseImplSpace}.{implSpaceSuffix}";
        string baseImplName = entity.BaseEntity?.TFN.Impl.Name ?? SpecialName.RuntimeBaseImplName;
        string entityId = entity.EntityId.ToString("D");
        string entityIdConst = '"' + entityId + '"';
        var tokens = new Dictionary<string, object?>()
        {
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
            ["BlockSize"] = entity.BlockSize,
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
        string baseImplNameSpace = entity.BaseEntity?.TFN.Impl.Space ?? $"{SpecialName.RuntimeBaseImplSpace}.{implSpaceSuffix}";
        string baseImplName = entity.BaseEntity?.TFN.Impl.Name ?? SpecialName.RuntimeBaseImplName;
        string entityId = entity.EntityId.ToString("D");
        string entityIdConst = '"' + entityId + '"';
        var tokens = new Dictionary<string, object?>()
        {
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
            ["BlockSize"] = entity.BlockSize,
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
public sealed class EntityGenerator : EntityGeneratorBase
{
    public EntityGenerator(SourceGeneratorParameters parameters) : base(parameters) { }
    protected override void OnGenerate(OutputEntity entity)
    {
        using var entityScope = NewScope(entity);
        Emit("// <copyright>");
        Emit("//     Copyright (c) T_CopyrightYear_. All rights reserved by T_CopyrightOwner_.");
        Emit("// </copyright>");
        Emit("// <auto-generated>");
        Emit("//     This source file was generated by a DTOMaker source generator. Changes made to this file will be lost");
        Emit("//     if re-generated. For further information, refer to: https://github.com/datafac/dtomaker-all.");
        Emit("// </auto-generated>");
        Emit("// todo");
    }
}

[Generator]
public sealed class SourceGenerator : SourceGeneratorBase
{
    private static readonly DiagnosticDescriptor DME05 = new DiagnosticDescriptor(nameof(DME05),
        "Invalid entity length", "The entity length must be a whole power of 2 between 0 and 8192 (bytes)", DiagnosticCategory.Design, DiagnosticSeverity.Error, true);

    private static readonly DiagnosticDescriptor DME06 = new DiagnosticDescriptor(nameof(DME06),
        "Invalid member length", "The member length must be a whole power of 2 between 1 and 1024 (bytes)", DiagnosticCategory.Design, DiagnosticSeverity.Error, true);

    private static readonly DiagnosticDescriptor DME07 = new DiagnosticDescriptor(nameof(DME07),
        "Invalid member offset", "The member offset must be zero or greater", DiagnosticCategory.Design, DiagnosticSeverity.Error, true);

    private static readonly DiagnosticDescriptor DME13 = new DiagnosticDescriptor(nameof(DME13),
        "Member layout issue", "Member overlaps another, is misaligned, or extends beyond the end of the block", DiagnosticCategory.Design, DiagnosticSeverity.Error, true);

    private static readonly SourceGeneratorParameters _parameters = new SourceGeneratorParameters()
    {
        Language = Language_CSharp.Instance,
        ImplSpaceSuffix = "MemBlox2"
    };
    protected override SourceGeneratorParameters OnBeginInitialize(IncrementalGeneratorInitializationContext context) => _parameters;
    protected override void OnEndInitialize(IncrementalGeneratorInitializationContext context, IncrementalValuesProvider<OutputEntity> entities)
    {
        // generate entities
        context.RegisterSourceOutput(entities, (spc, ent) =>
        {
            var generator = new EntityGenerator(_parameters);
            string source = generator.GenerateSourceText(ent);
            string hintName = $"{ent.TFN.Impl.Space}.{ent.TFN.Impl.Name}.g.cs";
            spc.AddSource(hintName, SourceText.From(source, Encoding.UTF8));
        });
    }

    private static bool IsValidBlockLength(int blockLength)
    {
        const int minimum = 0;
        const int maximum = 8192;
        if (blockLength < minimum) return false;
        if (blockLength > maximum) return false;
        if (blockLength == 0) return true;
        int comparand = 1;
        while (true)
        {
            if (comparand > blockLength) return false;
            if (blockLength == comparand) return true;
            comparand = comparand * 2;
        }
    }

    protected override ParsedEntity OnCustomizeParsedEntity(ParsedEntity parsedEntity, Location location)
    {
        List<Diagnostic> newDiagnostics = new();
        // check block length
        if (!IsValidBlockLength(parsedEntity.BlockSize))
        {
            newDiagnostics.Add(Diagnostic.Create(DME05, location));
        }

        if (newDiagnostics.Count == 0) return parsedEntity;

        return parsedEntity with
        {
            Diagnostics = new EquatableArray<Diagnostic>(parsedEntity.Diagnostics.Concat(newDiagnostics)),
        };
    }

}
