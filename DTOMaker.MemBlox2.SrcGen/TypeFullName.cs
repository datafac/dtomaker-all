using Microsoft.CodeAnalysis;
using System;
using System.Collections.Immutable;
using System.Linq;
using System.Text;

namespace DTOMaker.MemBlox2.SrcGen;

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
