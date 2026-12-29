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
public enum MemberKind
{
    Undefined,
    Struct,
    Entity,
    Binary,
    String,
}
public enum NativeType : short
{
    Undefined = 0x0000,
    // 1-byte types
    SByte = 0x0001,
    Byte = 0x0002,
    Boolean = 0x0003,
    // 2-byte types
    Int16 = 0x0011,
    UInt16 = 0x0012,
    Half = 0x0013,
    Char = 0x0014,
    // 4-byte types
    Int32 = 0x0021,
    UInt32 = 0x0022,
    Single = 0x0023,
    PairOfInt16 = 0x1011,
    // 8-byte types
    Int64 = 0x0031,
    UInt64 = 0x0032,
    Double = 0x0033,
    PairOfInt32 = 0x1021,
    // 16-byte types
    Int128 = 0x0041,
    UInt128 = 0x0042,
    Decimal = 0x0043,
    Guid = 0x0044,
    PairOfInt64 = 0x1031,
    QuadOfInt32 = 0x2021,
    // 32-byte types
    // 64-byte types
    Binary = 0x0061,
    String = 0x0062,
}
public static class KnownType
{
    public const string SystemBoolean = "System.Boolean";
    public const string SystemSByte = "System.SByte";
    public const string SystemByte = "System.Byte";
    public const string SystemInt16 = "System.Int16";
    public const string SystemUInt16 = "System.UInt16";
    public const string SystemChar = "System.Char";
    public const string SystemHalf = "System.Half";
    public const string SystemInt32 = "System.Int32";
    public const string SystemUInt32 = "System.UInt32";
    public const string SystemSingle = "System.Single";
    public const string SystemInt64 = "System.Int64";
    public const string SystemUInt64 = "System.UInt64";
    public const string SystemInt128 = "System.Int128";
    public const string SystemUInt128 = "System.UInt128";
    public const string SystemDouble = "System.Double";
    public const string SystemGuid = "System.Guid";
    public const string SystemDecimal = "System.Decimal";
    public const string SystemString = "System.String";
    public const string MemoryOctets = "DataFac.Memory.Octets";
    public const string PairOfInt16 = "DataFac.Memory.PairOfInt16";
    public const string PairOfInt32 = "DataFac.Memory.PairOfInt32";
    public const string PairOfInt64 = "DataFac.Memory.PairOfInt64";
    public const string QuadOfInt32 = "DataFac.Memory.QuadOfInt32";
}
public readonly struct TypeFullName : IEquatable<TypeFullName>
{
    public readonly ParsedName Intf;
    public readonly ParsedName Impl;

    private readonly ImmutableArray<ITypeParameterSymbol> _typeParameters; // generics only
    private readonly ImmutableArray<ITypeSymbol> _typeArguments; // closed generics only
    private readonly string _fullName;
    private readonly int _syntheticId;
    private readonly MemberKind _memberKind;
    private readonly bool _isCustom;
    private readonly NativeType _nativeType;

    private readonly string _implSpaceSuffix;

    private static string GetFullName(NativeType nativeType)
    {
        return nativeType switch
        {
            NativeType.Boolean => KnownType.SystemBoolean,
            NativeType.SByte => KnownType.SystemSByte,
            NativeType.Byte => KnownType.SystemByte,
            NativeType.Int16 => KnownType.SystemInt16,
            NativeType.UInt16 => KnownType.SystemUInt16,
            NativeType.Char => KnownType.SystemChar,
            NativeType.Half => KnownType.SystemHalf,
            NativeType.Int32 => KnownType.SystemInt32,
            NativeType.UInt32 => KnownType.SystemUInt32,
            NativeType.Single => KnownType.SystemSingle,
            NativeType.Int64 => KnownType.SystemInt64,
            NativeType.UInt64 => KnownType.SystemUInt64,
            NativeType.Double => KnownType.SystemDouble,
            NativeType.Int128 => KnownType.SystemInt128,
            NativeType.UInt128 => KnownType.SystemUInt128,
            NativeType.Guid => KnownType.SystemGuid,
            NativeType.Decimal => KnownType.SystemDecimal,
            NativeType.String => KnownType.SystemString,
            // custom types
            NativeType.PairOfInt16 => KnownType.PairOfInt16,
            NativeType.PairOfInt32 => KnownType.PairOfInt32,
            NativeType.PairOfInt64 => KnownType.PairOfInt64,
            NativeType.QuadOfInt32 => KnownType.QuadOfInt32,
            NativeType.Binary => KnownType.MemoryOctets,
            _ => "System.Undefined",
        };
    }

    private static (MemberKind, NativeType) GetMemberKind(string fullname)
    {
        return fullname switch
        {
            KnownType.SystemBoolean => (MemberKind.Struct, NativeType.Boolean),
            KnownType.SystemSByte => (MemberKind.Struct, NativeType.SByte),
            KnownType.SystemByte => (MemberKind.Struct, NativeType.Byte),
            KnownType.SystemInt16 => (MemberKind.Struct, NativeType.Int16),
            KnownType.SystemUInt16 => (MemberKind.Struct, NativeType.UInt16),
            KnownType.SystemChar => (MemberKind.Struct, NativeType.Char),
            KnownType.SystemHalf => (MemberKind.Struct, NativeType.Half),
            KnownType.SystemInt32 => (MemberKind.Struct, NativeType.Int32),
            KnownType.SystemUInt32 => (MemberKind.Struct, NativeType.UInt32),
            KnownType.SystemSingle => (MemberKind.Struct, NativeType.Single),
            KnownType.SystemInt64 => (MemberKind.Struct, NativeType.Int64),
            KnownType.SystemUInt64 => (MemberKind.Struct, NativeType.UInt64),
            KnownType.SystemDouble => (MemberKind.Struct, NativeType.Double),
            KnownType.SystemInt128 => (MemberKind.Struct, NativeType.Int128),
            KnownType.SystemUInt128 => (MemberKind.Struct, NativeType.UInt128),
            KnownType.SystemGuid => (MemberKind.Struct, NativeType.Guid),
            KnownType.SystemDecimal => (MemberKind.Struct, NativeType.Decimal),
            KnownType.SystemString => (MemberKind.String, NativeType.String),
            // custom types
            KnownType.PairOfInt16 => (MemberKind.Struct, NativeType.PairOfInt16),
            KnownType.PairOfInt32 => (MemberKind.Struct, NativeType.PairOfInt32),
            KnownType.PairOfInt64 => (MemberKind.Struct, NativeType.PairOfInt64),
            KnownType.QuadOfInt32 => (MemberKind.Struct, NativeType.QuadOfInt32),
            KnownType.MemoryOctets => (MemberKind.Binary, NativeType.Binary),
            _ => (MemberKind.Undefined, NativeType.Undefined),
        };
    }

    private static int GetSyntheticId(NativeType nativeType)
    {
        return nativeType switch
        {
            NativeType.Boolean => 9001,
            NativeType.SByte => 9002,
            NativeType.Byte => 9003,
            NativeType.Int16 => 9004,
            NativeType.UInt16 => 9005,
            NativeType.Char => 9006,
            NativeType.Half => 9007,
            NativeType.Int32 => 9008,
            NativeType.UInt32 => 9009,
            NativeType.Single => 9010,
            NativeType.Int64 => 9011,
            NativeType.UInt64 => 9012,
            NativeType.Double => 9013,
            NativeType.Int128 => 9014,
            NativeType.UInt128 => 9015,
            NativeType.Guid => 9016,
            NativeType.Decimal => 9017,
            NativeType.String => 9018,
            // custom types
            NativeType.Binary => 9099,
            NativeType.PairOfInt64 => 9098,
            NativeType.PairOfInt32 => 9097,
            NativeType.PairOfInt16 => 9096,
            NativeType.QuadOfInt32 => 9095,
            _ => 0,
        };
    }

    private TypeFullName(ParsedName intf, ParsedName impl, MemberKind kind, bool isCustom, NativeType nativeType, int syntheticId, ImmutableArray<ITypeParameterSymbol> typeParameters, ImmutableArray<ITypeSymbol> typeArguments, string implSpaceSuffix)
    {
        Intf = intf;
        Impl = impl;
        _typeParameters = typeParameters;
        _typeArguments = typeArguments;
        _fullName = Impl.Space + "." + MakeCSImplName(Impl.Name, typeParameters, typeArguments, implSpaceSuffix);
        _syntheticId = syntheticId;
        _memberKind = kind;
        _isCustom = isCustom;
        _nativeType = nativeType;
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
        (_memberKind, _nativeType) = GetMemberKind(_fullName);
        _isCustom = false;
        _syntheticId = GetSyntheticId(_nativeType);
        if (_memberKind == MemberKind.Undefined && ids.TypeKind == TypeKind.Interface)
        {
            _memberKind = MemberKind.Entity;
        }
        _implSpaceSuffix = implSpaceSuffix;
    }

    /// <summary>
    /// Special constructor to create a TypeFullName for a custom type member 
    /// </summary>
    /// <param name="tfn"></param>
    /// <param name="memberKind"></param>
    /// <param name="nativeType"></param>
    public TypeFullName(TypeFullName tfn, MemberKind memberKind, bool isCustom, NativeType nativeType)
    {
        _memberKind = memberKind;
        _isCustom = isCustom;
        _nativeType = nativeType;
        _fullName = GetFullName(nativeType);
        Impl = new ParsedName(_fullName);
        Intf = tfn.Intf;
        _typeParameters = ImmutableArray<ITypeParameterSymbol>.Empty;
        _typeArguments = ImmutableArray<ITypeSymbol>.Empty;
        _syntheticId = GetSyntheticId(nativeType);
        _implSpaceSuffix = tfn._implSpaceSuffix;
        //_fullName = Impl.Space + "." + MakeCSImplName(Impl.Name, _typeParameters, _typeArguments, _implSpaceSuffix);
    }

    public string IntfNameSpace => Intf.Space;
    public string ImplNameSpace => Impl.Space;
    public string ShortImplName => MakeCSImplName(Impl.Name, _typeParameters, _typeArguments, _implSpaceSuffix);
    public string ShortIntfName => MakeCSIntfName(Intf.Name, _typeParameters, _typeArguments);
    public string FullName => _fullName;
    public int SyntheticId => _syntheticId;
    public MemberKind MemberKind => _memberKind;
    public bool IsCustom => _isCustom;
    public NativeType NativeType => _nativeType;
    public bool IsGeneric => _typeParameters.Length > 0;
    public bool IsClosed => (_typeArguments.Length == _typeParameters.Length)
                            && _typeArguments.All(ta => ta.Kind != SymbolKind.TypeParameter);

    public ImmutableArray<ITypeParameterSymbol> TypeParameters => _typeParameters;
    public ImmutableArray<ITypeSymbol> TypeArguments => _typeArguments;
    public TypeFullName AsOpenGeneric()
    {
        return new TypeFullName(Intf, Impl, _memberKind, _isCustom, _nativeType, _syntheticId, _typeParameters, ImmutableArray<ITypeSymbol>.Empty, _implSpaceSuffix);
    }
    public TypeFullName AsClosedGeneric(ImmutableArray<ITypeSymbol> typeArguments)
    {
        return new TypeFullName(Intf, Impl, _memberKind, _isCustom, _nativeType, _syntheticId, _typeParameters, typeArguments, _implSpaceSuffix);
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
                //var tp = typeParameters[i];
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
    string CommentPrefix { get; }
    string CommandPrefix { get; }
    string TokenPrefix { get; }
    string TokenSuffix { get; }
    string GetDataTypeToken(TypeFullName typeFullName);
    string GetDefaultValue(TypeFullName typeFullName);
    string GetValueAsCode(object? value);
}
public class Language_CSharp : ILanguage
{
    private static readonly Language_CSharp _instance = new Language_CSharp();
    public static Language_CSharp Instance => _instance;

    private Language_CSharp()
    {
        CommentPrefix = "//";
        CommandPrefix = "##";
        TokenPrefix = "T_";
        TokenSuffix = "_";
    }

    public string TokenPrefix { get; } = "";
    public string TokenSuffix { get; } = "";
    public string CommentPrefix { get; } = "";
    public string CommandPrefix { get; } = "";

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

    public string GetDataTypeToken(TypeFullName typeFullName)
    {
        return typeFullName.FullName switch
        {
            KnownType.SystemString => "String",
            KnownType.MemoryOctets => "Octets",
            KnownType.PairOfInt16 => "PairOfInt16",
            KnownType.PairOfInt32 => "PairOfInt32",
            KnownType.PairOfInt64 => "PairOfInt64",
            KnownType.QuadOfInt32 => "QuadOfInt32",
            _ => typeFullName.ShortImplName
        };
    }

    public string GetDefaultValue(TypeFullName typeFullName)
    {
        return typeFullName.FullName switch
        {
            KnownType.SystemString => "string.Empty",
            KnownType.MemoryOctets => "Octets.Empty",
            _ => "default"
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
public record BitAddress
{
    public int Instance { get; init; }
    public int Position { get; init; }
    public int FieldOffset { get; init; }
    public int FieldLength { get; init; }
    public BitAddress(int instance, int position, int fieldOffset, int fieldLength)
    {
        Instance = instance;
        Position = position;
        FieldOffset = fieldOffset;
        FieldLength = fieldLength;
    }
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
    public bool IsNullable { get; init; }
    public ObsoleteInformation? ObsoleteInfo { get; init; }
    public int FieldOffset { get; init; }
    public int FieldLength { get; init; }
    public bool IsBigEndian { get; init; }
    public string? ConverterSpace { get; init; }
    public string? ConverterName { get; init; }
    public string? FieldJsonName { get; init; }
    public EquatableArray<Diagnostic> Diagnostics { get; init; } = EquatableArray<Diagnostic>.Empty;

    public ParsedMember(Location location, string fullname, int sequence, TypeFullName memberType, bool isNullable, IEnumerable<Diagnostic> diagnostics)
    {
        Location = location;
        FullName = fullname;
        Sequence = sequence;
        MemberType = memberType;
        IsNullable = isNullable;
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
    public MemberKind Kind { get; init; }
    public bool IsCustom { get; init; }
    public bool IsNullable { get; init; }
    public ObsoleteInformation? ObsoleteInfo { get; init; }
    public bool IsObsolete => ObsoleteInfo is not null;
    public int FieldOffset { get; init; }
    public int FieldLength { get; init; }
    public BitAddress? NullAddress { get; init; }
    public bool IsBigEndian { get; init; }
    public string? ConverterSpace { get; init; }
    public string? ConverterName { get; init; }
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
    public int KeyOffset { get; init; }
    public int BlockOffset { get; init; }
    public int BlockLength { get; init; }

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
    public int KeyOffset { get; init; }
    public int BlockOffset { get; init; }
    public int BlockLength { get; init; }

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
    /// The MessagePack key offset for this entity. This value will be added to each 
    /// member's sequence number, replacing the default calculation of (ClassHeight - 1) * 100.
    /// </summary>
    public int KeyOffset { get; init; }

    /// <summary>
    /// The MemBlocks entity block offset in bytes.
    /// </summary>
    public int BlockOffset { get; init; }

    /// <summary>
    /// The MemBlocks entity block length in bytes.
    /// </summary>
    public int BlockLength { get; init; }

    /// <summary>
    /// The MemBlocks entity structure code.
    /// </summary>
    public long BlockStructureCode { get; init; }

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
    public static readonly DiagnosticDescriptor DME10 = Create(DiagnosticSeverity.Error, DiagnosticCategory.Design, nameof(DME10), "Invalid member type", "The member type is not supported. Are you missing a converter?");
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
    public int KeyOffset { get; init; }
    public int BlockLength { get; init; }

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
    //private const string DomainAttribute = nameof(DomainAttribute);
    public const string EntityAttribute = nameof(EntityAttribute);
    public const string MemberAttribute = nameof(MemberAttribute);
    public const string ObsoleteAttribute = nameof(ObsoleteAttribute);
    public const string KeyOffsetAttribute = nameof(KeyOffsetAttribute);
    public const string NameAttribute = nameof(NameAttribute);
    //public const string OffsetAttribute = nameof(OffsetAttribute);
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

        //string inputAsStr = input is null ? "(null)" : $"'{input}' <{input.GetType().Name}>";

        return Diagnostic.Create(DiagnosticsEN.DME02, location);
    }

    private static Diagnostic? CheckAttributeArguments(AttributeData attrData, Location location, int expectedCount)
    {
        var attrArgs = attrData.ConstructorArguments;
        if (attrArgs.Length == expectedCount)
            return null;

        return Diagnostic.Create(DiagnosticsEN.DME01, location);
    }

    protected abstract ParsedMember OnCustomizeParsedMember(ParsedMember parsedMember, Location location);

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

        (TypeFullName tfn, bool isNullable) = GetTypeInfo(propSymbol.Type, srcGenParams.ImplSpaceSuffix);

        // Get the namespace the enum is declared in, if any
        int sequence = 0;
        bool isObsolete = false;
        string obsoleteMessage = string.Empty;
        bool obsoleteIsError = false;
        bool isBigEndian = false;
        NativeType nativeType = NativeType.Undefined;
        string? fieldJsonName = null;
        string? converterFullName = null;
        string? converterSpace = null;
        string? converterName = null;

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
                    // get sequence and optional custom/native type conversion info
                    diagnostic = attributeArguments.Length switch
                    {
                        1 => TryGetAttributeArgumentValue<int>(attributeData, location, 0, true, (x) => { sequence = x; }),
                        3 => TryGetAttributeArgumentValue<int>(attributeData, location, 0, true, (x) => { sequence = x; })
                             ?? TryGetAttributeArgumentValue<short>(attributeData, location, 1, false, (x) => { nativeType = (NativeType)x; })
                             ?? TryGetAttributeArgumentValue<INamedTypeSymbol>(attributeData, location, 2, false, (x) => { converterFullName = x.ToDisplayString(); }),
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
                case EndianAttribute: // used by MemBlocks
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

        // adjust for custom string, binary and structs
        if (tfn.MemberKind == MemberKind.Undefined && converterFullName is not null)
        {
            var cpn = new ParsedName(converterFullName);
            converterSpace = cpn.Space;
            converterName = cpn.Name;
            MemberKind newMemberKind = nativeType switch
            {
                NativeType.Undefined => MemberKind.Undefined,
                NativeType.Binary => MemberKind.Binary,
                NativeType.String => MemberKind.String,
                _ => MemberKind.Struct,
            };
            if (newMemberKind != MemberKind.Undefined)
            {
                tfn = new TypeFullName(tfn, newMemberKind, true, nativeType);
            }
        }

        if (sequence <= 0)
        {
            diagnostics.Add(Diagnostic.Create(DiagnosticsEN.DME04, location));
        }

        if (tfn.MemberKind == MemberKind.Undefined)
        {
            diagnostics.Add(Diagnostic.Create(DiagnosticsEN.DME10, location));
        }

        var result = new ParsedMember(location, fullname, sequence, tfn, isNullable, diagnostics)
        {
            ObsoleteInfo = isObsolete
                ? new ObsoleteInformation() { Message = obsoleteMessage, IsError = obsoleteIsError }
                : null,
            IsBigEndian = isBigEndian,
            ConverterSpace = converterSpace,
            ConverterName = converterName,
            FieldJsonName = fieldJsonName,
        };

        result = OnCustomizeParsedMember(result, location);

        return result;
    }

    private static (TypeFullName tfn, bool isNullable) GetTypeInfo(ITypeSymbol typeSymbol, string implSpaceSuffix)
    {
        TypeFullName tfn = new TypeFullName(typeSymbol, implSpaceSuffix);
        bool isNullable = false;
        if (typeSymbol is INamedTypeSymbol namedTypeSymbol)
        {
            if (namedTypeSymbol.IsGenericType && namedTypeSymbol.Name == "Nullable" && namedTypeSymbol.TypeArguments.Length == 1)
            {
                // nullable value type
                isNullable = true;
                ITypeSymbol typeArg0 = namedTypeSymbol.TypeArguments[0];
                tfn = new TypeFullName(typeArg0, implSpaceSuffix);
            }
        }
        if (typeSymbol.NullableAnnotation == NullableAnnotation.Annotated)
        {
            // nullable ref type
            isNullable = true;
        }
        return (tfn, isNullable);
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
        int keyOffset = 0;
        int blockLength = 0;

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
                        ?? TryGetAttributeArgumentValue<int>(attributeData, location, 1, false, (x) => { blockLength = x; })
                        ;
                    break;
                case KeyOffsetAttribute: // used by MessagePack 
                    diagnostic =
                        CheckAttributeArguments(attributeData, location, 1)
                        ?? TryGetAttributeArgumentValue<int>(attributeData, location, 0, true, (x) => { keyOffset = x; });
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
            KeyOffset = keyOffset,
            //BlockOffset = 0,
            BlockLength = blockLength,
        };

        result = OnCustomizeParsedEntity(result, location);

        return result;
    }

    private static int GetClassHeight(ParsedEntity thisEntity, ImmutableArray<ParsedEntity> allEntities)
    {
        if (thisEntity.BaseTFN is null) return 1; //we are root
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

    protected abstract Phase1Entity OnCustomizePhase1Entity(Phase1Entity entity, Location location, IReadOnlyList<OutputMember> members);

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
                    Kind = member.MemberType.MemberKind,
                    IsCustom = member.MemberType.IsCustom,
                    IsNullable = member.IsNullable,
                    ObsoleteInfo = member.ObsoleteInfo,
                    Diagnostics = member.Diagnostics,
                    FieldOffset = member.FieldOffset,
                    NullAddress = null,
                    FieldLength = member.FieldLength,
                    IsBigEndian = member.IsBigEndian,
                    ConverterSpace = member.ConverterSpace,
                    ConverterName = member.ConverterName,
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
            KeyOffset = entity.KeyOffset,
            BlockOffset = 0,
            BlockLength = entity.BlockLength,
        };

        result = OnCustomizePhase1Entity(result, entity.Location, outputMembers);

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
            KeyOffset = entity.KeyOffset,
            BlockOffset = entity.BlockOffset,
            BlockLength = entity.BlockLength,
        };
    }

    protected abstract OutputEntity OnCustomizeOutputEntity(OutputEntity outputEntity, Phase2Entity inputEntity, ImmutableArray<Phase2Entity> allEntities);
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
            KeyOffset = entity.KeyOffset,
            BlockOffset = entity.BlockOffset,
            BlockLength = entity.BlockLength,
        };

        result = OnCustomizeOutputEntity(result, entity, allEnts);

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
        //string implSpaceSuffix = srcGenParams.ImplSpaceSuffix!;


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

        // add base entity
        //IncrementalValuesProvider<ParsedEntity> parsedEntities2 = parsedEntities1.Collect().Select((list1, _) => AddEntityBase(list1, implSpaceSuffix)).SelectMany((list2, _) => list2.ToImmutableArray());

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

internal readonly struct StructureCode
{
    private static readonly ReadOnlyMemory<int> _blockSizes
        = new ReadOnlyMemory<int>([0, 1, 2, 4, 8, 16, 32, 64, 128, 256, 512, 1024 * 1, 1024 * 2, 1024 * 4, 1024 * 8, 1024 * 16]);

    private static int GetBlockSizeCode(int blockLength)
    {
        ReadOnlySpan<int> blockSizes = _blockSizes.Span;
        for (int i = 0; i < blockSizes.Length; i++)
        {
            int blockSize = blockSizes[i];
            if (blockLength <= blockSize)
                return i;
        }

        return 15; // 16K max
    }
    private readonly long _bits;
    private StructureCode(long bits)
    {
        _bits = bits;
    }

    public long Bits => _bits;
    public StructureCode(int classHeight, int outerBlockLength)
    {
        int blockSizeCode = GetBlockSizeCode(outerBlockLength);
        long init = (long)classHeight & 0x0F;
        long bits = (long)blockSizeCode << (classHeight * 4);
        _bits = (init | bits);
    }

    public StructureCode AddInnerBlock(int innerHeight, int innerBlockLength)
    {
        int blockSizeCode = GetBlockSizeCode(innerBlockLength);
        long bits = (long)blockSizeCode << (innerHeight * 4);
        return new StructureCode(_bits | bits);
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

    protected virtual string OnBuildTokenName(OutputMember member, string name)
    {
        StringBuilder sb = new StringBuilder();
        sb.Append(member.IsNullable ? "Nullable" : "Required");
        if (member.Kind == MemberKind.Struct || member.Kind == MemberKind.String)
        {
            sb.Append(member.IsCustom ? "Custom" : "Native");
        }
        sb.Append(member.Kind switch
        {
            MemberKind.Struct => "Struct",
            MemberKind.String => "String",
            MemberKind.Binary => "Binary",
            MemberKind.Entity => "Entity",
            _ => "NoKind"
        });
        sb.Append(name);
        return sb.ToString();
    }
    private string BuildTokenName(OutputMember member, string name) => OnBuildTokenName(member, name);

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
            ["MemberIsNullable"] = member.IsNullable,
            ["MemberSequence"] = member.Sequence,
            ["MemberName"] = member.Name,
            ["MemberJsonName"] = memberJsonName,
            ["MemberDefaultValue"] = language.GetDefaultValue(member.MemberType)
        };
        tokens[BuildTokenName(member, "MemberName")] = member.Name;
        tokens[BuildTokenName(member, "MemberJsonName")] = memberJsonName;
        tokens[BuildTokenName(member, "MemberSequence")] = member.Sequence;

        string memberType = language.GetDataTypeToken(member.MemberType);
        tokens["MemberType"] = memberType;
        tokens["NativeStructType"] = member.MemberType.Impl.Name;
        if (member.IsCustom)
        {
            tokens["CustomStructType"] = member.MemberType.Intf.FullName;
            tokens["CustomStringType"] = member.MemberType.Intf.FullName;
        }
        if (member.ConverterSpace is not null && member.ConverterName is not null)
        {
            tokens["ConverterSpace"] = member.ConverterSpace;
            tokens["StructConverterName"] = member.ConverterName;   // for struct converters
            tokens["StringConverterName"] = member.ConverterName;   // for string converters
        }

        // ---------- MemBlocks tokens ----------
        tokens["FieldLength"] = member.FieldLength;
        tokens[BuildTokenName(member, "FieldOffset")] = member.FieldOffset;
        tokens["BitsFieldOffset"] = member.NullAddress?.FieldOffset ?? -1;
        tokens["BitsFieldLength"] = member.NullAddress?.FieldLength ?? 0;
        tokens["NullBitPosition"] = member.NullAddress?.Position ?? -1;
        //tokens[BuildTokenName(member, "FlagsOffset")] = member.FlagsOffset;
        //tokens["IsBigEndian"] = member.IsBigEndian;
        tokens["MemberSequenceR4"] = member.Sequence.ToString().PadLeft(4);
        tokens["FieldOffsetR4"] = member.FieldOffset.ToString().PadLeft(4);
        tokens["FieldLengthR4"] = member.FieldLength.ToString().PadLeft(4);
        tokens["BitsFieldOffsetR4"] = (member.NullAddress?.FieldOffset.ToString() ?? "").PadLeft(4);
        tokens["NullBitPositionR4"] = (member.NullAddress?.Position.ToString() ?? "").PadLeft(4);
        tokens["MemberBELE"] = member.IsBigEndian ? "BE" : "LE";
        tokens["MemberTypeL7"] = memberType.PadRight(7);

        // ---------- MessagePack tokens ----------
        var keyOffset = entity.KeyOffset;
        if (keyOffset == 0)
        {
            keyOffset = (entity.ClassHeight - 1) * 100;
        }
        int memberKey = keyOffset + member.Sequence;
        tokens[BuildTokenName(member, "MemberKey")] = memberKey;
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
            ["BlockOffset"] = entity.BlockOffset,
            ["BlockLength"] = entity.BlockLength,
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
            ["BlockOffset"] = entity.BlockOffset,
            ["BlockLength"] = entity.BlockLength,
            ["BlockStructureCode"] = $"0x{entity.BlockStructureCode:X8}",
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
public sealed partial class EntityGenerator : EntityGeneratorBase
{
    public EntityGenerator(SourceGeneratorParameters parameters) : base(parameters) { }
}
public partial class EntityGenerator
{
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
        Emit("#pragma warning disable CS0109 // Member does not hide an inherited member; new keyword is not required");
        Emit("#nullable enable");
        Emit("using DataFac.Memory;");
        Emit("using DTOMaker.Models;");
        Emit("using DTOMaker.Runtime;");
        Emit("using DTOMaker.Runtime.MemBlocks;");
        Emit("using DataFac.Storage;");
        Emit("using System;");
        Emit("using System.Buffers;");
        Emit("using System.IO;");
        Emit("using System.Runtime.CompilerServices;");
        Emit("using System.Runtime.InteropServices;");
        Emit("using System.Text;");
        Emit("using System.Threading;");
        Emit("using System.Threading.Tasks;");
        Emit("using T_ImplNameSpace_;");
        if (false)
        {
            Emit("#pragma warning disable CS0618 // Type or member is obsolete");
            Emit("#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member");
            Emit("using T_CustomStructType_ = System.DayOfWeek;");
            Emit("using T_NativeStructType_ = System.Int32;");
            Emit("using T_CustomStringType_ = System.Version;");
            Emit("namespace DataFac.Memory");
            Emit("{");
            Emit("    public sealed class Codec_T_NativeStructType__T_MemberBELE_ : ISpanCodec<T_NativeStructType_>");
            Emit("    {");
            Emit("        public static T_NativeStructType_ ReadFromSpan(ReadOnlySpan<byte> source) => Codec_Int32_LE.ReadFromSpan(source);");
            Emit("        public static void WriteToSpan(Span<byte> source, in T_NativeStructType_ value) => Codec_Int32_LE.WriteToSpan(source, value);");
            Emit("    }");
            Emit("}");
            Emit("namespace T_MemberTypeImplSpace_");
            Emit("{");
            Emit("    public class T_MemberTypeImplName_ : EntityBase, T_MemberTypeIntfSpace_.T_MemberTypeIntfName_, IEquatable<T_MemberTypeImplName_>");
            Emit("    {");
            Emit("        private const int ClassHeight = 1;");
            Emit("        private const int BlockOffset = 32;");
            Emit("        private const int BlockLength = 8;");
            Emit("        private const long StructureCode = 0x00_41L;");
            Emit("");
            Emit("        private static readonly Guid _entityId = new Guid(\"0f1c60ab-2a30-4325-8951-4fe89b3077c1\");");
            Emit("        private static readonly EntityMetadata _metadata = new EntityMetadata(_entityId, StructureCode);");
            Emit("");
            Emit("        public static T_MemberTypeImplName_ CreateRequired(T_MemberTypeImplName_ source)");
            Emit("        {");
            Emit("            if (source.IsFrozen()) return source;");
            Emit("            return new T_MemberTypeImplName_(source);");
            Emit("        }");
            Emit("        public static T_MemberTypeImplName_? CreateNullable(T_MemberTypeImplName_? source)");
            Emit("        {");
            Emit("            return (source is null) ? null : CreateRequired(source);");
            Emit("        }");
            Emit("        public static T_MemberTypeImplName_ CreateRequired(T_MemberTypeIntfSpace_.T_MemberTypeIntfName_ source)");
            Emit("        {");
            Emit("            if (source is T_MemberTypeImplName_ concrete && concrete.IsFrozen()) return concrete;");
            Emit("            return new T_MemberTypeImplName_(source);");
            Emit("        }");
            Emit("        public static T_MemberTypeImplName_? CreateNullable(T_MemberTypeIntfSpace_.T_MemberTypeIntfName_? source)");
            Emit("        {");
            Emit("            return (source is null) ? null : CreateRequired(source);");
            Emit("        }");
            Emit("        public static T_MemberTypeImplName_ DeserializeFrom(ReadOnlyMemory<byte> buffer)");
            Emit("        {");
            Emit("            return new T_MemberTypeImplName_(buffer);");
            Emit("        }");
            Emit("        private readonly Memory<byte> _writableLocalBlock;");
            Emit("        private readonly ReadOnlyMemory<byte> _readonlyLocalBlock;");
            Emit("        public T_MemberTypeImplName_() : base(_metadata)");
            Emit("        {");
            Emit("            _readonlyLocalBlock = _readonlyGlobalBlock.Slice(BlockOffset, BlockLength);");
            Emit("            _writableLocalBlock = _writableGlobalBlock.Slice(BlockOffset, BlockLength);");
            Emit("        }");
            Emit("        public T_MemberTypeImplName_(T_MemberTypeImplName_ source) : base(_metadata, source)");
            Emit("        {");
            Emit("            _readonlyLocalBlock = _readonlyGlobalBlock.Slice(BlockOffset, BlockLength);");
            Emit("            _writableLocalBlock = _writableGlobalBlock.Slice(BlockOffset, BlockLength);");
            Emit("        }");
            Emit("        public T_MemberTypeImplName_(T_MemberTypeIntfSpace_.T_MemberTypeIntfName_ source) : base(_metadata, source)");
            Emit("        {");
            Emit("            _readonlyLocalBlock = _readonlyGlobalBlock.Slice(BlockOffset, BlockLength);");
            Emit("            _writableLocalBlock = _writableGlobalBlock.Slice(BlockOffset, BlockLength);");
            Emit("            this.Field1 = source.Field1;");
            Emit("        }");
            Emit("        protected T_MemberTypeImplName_(EntityMetadata metadata, ReadOnlyMemory<byte> buffer) : base(metadata, buffer)");
            Emit("        {");
            Emit("            _readonlyLocalBlock = _readonlyGlobalBlock.Slice(BlockOffset, BlockLength);");
            Emit("            _writableLocalBlock = Memory<byte>.Empty;");
            Emit("        }");
            Emit("        public T_MemberTypeImplName_(ReadOnlyMemory<byte> buffer) : this(_metadata, buffer) { }");
            Emit("");
            Emit("        protected override IEntityBase OnShallowCopy() => throw new NotImplementedException();");
            Emit("        protected override Guid OnGetEntityId() => new Guid(\"156d9861-594a-432f-ac4d-d6aec2e084cf\");");
            Emit("        protected override ValueTask OnPack(IBlobStore blobStore, CancellationToken cancellation) => default;");
            Emit("        protected override ValueTask OnUnpack(IBlobStore blobStore, int depth, CancellationToken cancellation) => default;");
            Emit("");
            Emit("        public bool Equals(T_MemberTypeImplName_? other) => base.Equals(other);");
            Emit("");
            Emit("        public Int64 Field1");
            Emit("        {");
            Emit("            get => Codec_Int64_LE.ReadFromSpan(_readonlyLocalBlock.Slice(0, 8).Span);");
            Emit("            set => Codec_Int64_LE.WriteToSpan(_writableLocalBlock.Slice(0, 8).Span, IfNotFrozen(value));");
            Emit("        }");
            Emit("    }");
            Emit("}");
            Emit("namespace T_BaseImplNameSpace_");
            Emit("{");
            Emit("    public class T_BaseImplName_ : EntityBase, T_BaseIntfNameSpace_.T_BaseIntfName_, IEquatable<T_BaseImplName_>");
            Emit("    {");
            Emit("        private sealed class _EntityFactory : IMemBlocksEntityFactory<T_BaseImplName_>");
            Emit("        {");
            Emit("            public T_BaseImplName_ CreateInstance(ReadOnlyMemory<byte> buffer) => T_BaseImplName_.DeserializeFrom(buffer);");
            Emit("        }");
            Emit("        private static readonly _EntityFactory _factory = new _EntityFactory();");
            Emit("        public IMemBlocksEntityFactory<T_BaseImplName_> GetFactory() => _factory;");
            Emit("");
            Emit("        private static readonly Guid _entityId = new Guid(\"cc5585c8-c546-4c30-ae59-dd233afaa992\");");
            Emit("");
            Emit("        private const long T_BlockStructureCode_ = 0x0B00 + 0x0030 + 0x0001;");
            Emit("        private const long BlockStructureCode = T_BlockStructureCode_;");
            Emit("");
            Emit("        private static readonly EntityMetadata _metadata = new EntityMetadata(_entityId, BlockStructureCode);");
            Emit("");
            Emit("        private const int ClassHeight = 1;");
            Emit("        private const int BlockOffset = 32;");
            Emit("        private const int BlockLength = 4; // structure code = 0x0031L;");
            Emit("");
            Emit("        private readonly Memory<byte> _writableLocalBlock;");
            Emit("        private readonly ReadOnlyMemory<byte> _readonlyLocalBlock;");
            Emit("");
            Emit("        public new static T_BaseImplName_ DeserializeFrom(ReadOnlyMemory<byte> buffer)");
            Emit("        {");
            Emit("            var metadata = new EntityMetadata(buffer);");
            Emit("            return metadata.EntityId.ToString(\"D\") switch");
            Emit("            {");
            foreach (var derived in entity.DerivedEntities)
            {
                using var _ = NewScope(derived);
                Emit("                T_ImplNameSpace_.T_EntityImplName_.EntityIdAsStr => new T_ImplNameSpace_.T_EntityImplName_(buffer),");
            }
            Emit("                _ => throw new InvalidDataException($\"Header contains unexpected entity id: {metadata.EntityId:D}\")");
            Emit("            };");
            Emit("        }");
            Emit("        public static T_BaseImplName_ CreateInstance(ReadOnlyMemory<byte> buffer) => T_BaseImplName_.DeserializeFrom(buffer);");
            Emit("");
            Emit("        protected override Guid OnGetEntityId() => new Guid(\"b2eb716f-61a0-4870-b4c2-fffb3b572a29\");");
            Emit("        protected override void OnFreeze()");
            Emit("        {");
            Emit("            base.OnFreeze();");
            Emit("        }");
            Emit("");
            Emit("        protected override ValueTask OnPack(IBlobStore blobStore, CancellationToken cancellation)");
            Emit("        {");
            Emit("            return base.OnPack(blobStore, cancellation);");
            Emit("        }");
            Emit("");
            Emit("        protected override ValueTask OnUnpack(IBlobStore blobStore, int depth, CancellationToken cancellation)");
            Emit("        {");
            Emit("            return base.OnUnpack(blobStore, depth, cancellation);");
            Emit("        }");
            Emit("");
            Emit("        protected T_BaseImplName_(EntityMetadata metadata) : base(metadata)");
            Emit("        {");
            Emit("            _readonlyLocalBlock = _readonlyGlobalBlock.Slice(BlockOffset, BlockLength);");
            Emit("            _writableLocalBlock = _writableGlobalBlock.Slice(BlockOffset, BlockLength);");
            Emit("        }");
            Emit("");
            Emit("        protected T_BaseImplName_(EntityMetadata metadata, T_BaseImplName_ source) : base(metadata, source)");
            Emit("        {");
            Emit("            _readonlyLocalBlock = _readonlyGlobalBlock.Slice(BlockOffset, BlockLength);");
            Emit("            _writableLocalBlock = _writableGlobalBlock.Slice(BlockOffset, BlockLength);");
            Emit("            this.BaseField1 = source.BaseField1;");
            Emit("        }");
            Emit("");
            Emit("        protected T_BaseImplName_(EntityMetadata metadata, T_BaseIntfNameSpace_.T_BaseIntfName_ source) : base(metadata, source)");
            Emit("        {");
            Emit("            _readonlyLocalBlock = _readonlyGlobalBlock.Slice(BlockOffset, BlockLength);");
            Emit("            _writableLocalBlock = _writableGlobalBlock.Slice(BlockOffset, BlockLength);");
            Emit("            this.BaseField1 = source.BaseField1;");
            Emit("        }");
            Emit("");
            Emit("        protected T_BaseImplName_(EntityMetadata metadata, ReadOnlyMemory<byte> buffer) : base(metadata, buffer)");
            Emit("        {");
            Emit("            _readonlyLocalBlock = _readonlyGlobalBlock.Slice(BlockOffset, BlockLength);");
            Emit("            _writableLocalBlock = Memory<byte>.Empty;");
            Emit("        }");
            Emit("");
            Emit("        public T_BaseImplName_(ReadOnlyMemory<byte> buffer) : this(_metadata, buffer) { }");
            Emit("");
            Emit("        private const int T_FieldOffset_ = 0;");
            Emit("        private const int T_FieldLength_ = 4;");
            Emit("");
            Emit("        public T_NativeStructType_ BaseField1");
            Emit("        {");
            Emit("            get => (T_NativeStructType_)Codec_T_NativeStructType__T_MemberBELE_.ReadFromSpan(_readonlyLocalBlock.Slice(T_FieldOffset_, T_FieldLength_).Span);");
            Emit("            set => Codec_T_NativeStructType__T_MemberBELE_.WriteToSpan(_writableLocalBlock.Slice(T_FieldOffset_, T_FieldLength_).Span, IfNotFrozen(value));");
            Emit("        }");
            Emit("");
            Emit("        public bool Equals(T_BaseImplName_? other) => base.Equals(other);");
            Emit("    }");
            Emit("}");
            Emit("#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member");
        }
        Emit("namespace T_ImplNameSpace_");
        Emit("{");
        Emit("    /// <summary>");
        Emit("    /// The T_EntityImplName_ entity - the MemBlocks implementation of the T_IntfNameSpace_.T_EntityIntfName_ interface.");
        Emit("    /// </summary>");
        Emit("    public partial class T_EntityImplName_ : T_BaseImplNameSpace_.T_BaseImplName_, T_IntfNameSpace_.T_EntityIntfName_, IEquatable<T_EntityImplName_>");
        Emit("    {");
        Emit("        private sealed class _EntityFactory : IMemBlocksEntityFactory<T_EntityImplName_>");
        Emit("        {");
        Emit("            public T_EntityImplName_ CreateInstance(ReadOnlyMemory<byte> buffer) => T_EntityImplName_.DeserializeFrom(buffer);");
        Emit("        }");
        Emit("        private static readonly _EntityFactory _factory = new _EntityFactory();");
        Emit("        /// <summary>");
        Emit("        /// Gets the factory for the T_EntityImplName_ entity.");
        Emit("        /// </summary>");
        Emit("        public IMemBlocksEntityFactory<T_EntityImplName_> GetFactory() => _factory;");
        Emit("        /// <summary>");
        Emit("        /// Creates an instance if the T_EntityImplName_ entity (or derived entity) by deserializing the buffers.");
        Emit("        /// </summary>");
        Emit("        public static T_EntityImplName_ CreateInstance(ReadOnlyMemory<byte> buffer) => T_EntityImplName_.DeserializeFrom(buffer);");
        Emit("");
        if (false)
        {
            Emit("        private const int T_ClassHeight_ = 2;");
            Emit("        private const string T_EntityIdConst_ = \"f9fd0b06-14ff-4c41-ac25-a7a7be0995cf\";");
            Emit("        private const bool T_MemberObsoleteIsError_ = false;");
            Emit("        private const long T_BlockStructureCode_ = 0x0B00 + 0x0030 + 0x0002;");
        }
        Emit("        private const long BlockStructureCode = T_BlockStructureCode_;");
        Emit("        private const int ClassHeight = T_ClassHeight_;");
        Emit("        private readonly Memory<byte> _writableLocalBlock;");
        Emit("        private readonly ReadOnlyMemory<byte> _readonlyLocalBlock;");
        Emit("");
        Emit("        public const string EntityIdAsStr = T_EntityIdConst_;");
        Emit("        private static readonly Guid _entityId = new Guid(T_EntityIdConst_);");
        Emit("        private static readonly EntityMetadata _metadata = new EntityMetadata(_entityId, BlockStructureCode);");
        Emit("");
        Emit("        private static readonly int BlockOffset = _metadata.LocalBlockOffset;");
        Emit("        private static readonly int BlockLength = _metadata.LocalBlockLength;");
        Emit("");
        Emit("        /// <summary>");
        Emit("        /// Creates a required instance of the T_EntityImplName_ entity (or derived entity) from the source.");
        Emit("        /// </summary>");
        Emit("        public new static T_EntityImplName_ CreateRequired(T_EntityImplName_ source)");
        Emit("        {");
        Emit("            if (source.IsFrozen()) return source;");
        Emit("            return source switch");
        Emit("            {");
        foreach (var derived in entity.DerivedEntities.OrderByDescending(e => e.ClassHeight))
        {
            using var _ = NewScope(derived);
            Emit("                T_ImplNameSpace_.T_EntityImplName_ source2 => new T_ImplNameSpace_.T_EntityImplName_(source2),");
        }
        Emit("                _ => new T_ImplNameSpace_.T_EntityImplName_(source)");
        Emit("            };");
        Emit("        }");
        Emit("");
        Emit("        /// <summary>");
        Emit("        /// Creates an optional instance of the T_EntityImplName_ entity (or derived entity) from the source.");
        Emit("        /// </summary>");
        Emit("        public new static T_EntityImplName_? CreateNullable(T_EntityImplName_? source)");
        Emit("        {");
        Emit("            return (source is null) ? null : CreateRequired(source);");
        Emit("        }");
        Emit("");
        Emit("        /// <summary>");
        Emit("        /// Creates a required instance of the T_EntityImplName_ entity (or derived entity) from the source.");
        Emit("        /// </summary>");
        Emit("        public new static T_EntityImplName_ CreateRequired(T_IntfNameSpace_.T_EntityIntfName_ source)");
        Emit("        {");
        Emit("            if (source is T_EntityImplName_ concrete && concrete.IsFrozen()) return concrete;");
        Emit("            return source switch");
        Emit("            {");
        foreach (var derived in entity.DerivedEntities.OrderByDescending(e => e.ClassHeight))
        {
            using var _ = NewScope(derived);
            Emit("                T_IntfNameSpace_.T_EntityIntfName_ source2 => new T_ImplNameSpace_.T_EntityImplName_(source2),");
        }
        Emit("                _ => new T_ImplNameSpace_.T_EntityImplName_(source)");
        Emit("            };");
        Emit("        }");
        Emit("");
        Emit("        /// <summary>");
        Emit("        /// Creates an optional instance of the T_EntityImplName_ entity (or derived entity) from the source.");
        Emit("        /// </summary>");
        Emit("        public new static T_EntityImplName_? CreateNullable(T_IntfNameSpace_.T_EntityIntfName_? source)");
        Emit("        {");
        Emit("            return (source is null) ? null : CreateRequired(source);");
        Emit("        }");
        Emit("");
        Emit("        /// <summary>");
        Emit("        /// Creates an instance of T_EntityImplName_ (or derived entity) by deserializing the buffer.");
        Emit("        /// </summary>");
        Emit("        public new static T_EntityImplName_ DeserializeFrom(ReadOnlyMemory<byte> buffer)");
        Emit("        {");
        Emit("            var metadata = new EntityMetadata(buffer);");
        Emit("            if (metadata.EntityId == _entityId) return new T_ImplNameSpace_.T_EntityImplName_(buffer);");
        Emit("            return metadata.EntityId.ToString(\"D\") switch");
        Emit("            {");
        foreach (var derived in entity.DerivedEntities)
        {
            using var _ = NewScope(derived);
            Emit("                \"T_EntityId_\" => new T_ImplNameSpace_.T_EntityImplName_(buffer),");
        }
        Emit("                _ => throw new InvalidDataException($\"Header contains unexpected entity id: {metadata.EntityId:D}\")");
        Emit("            };");
        Emit("        }");
        Emit("");
        Emit("        /// <inheritdoc/>");
        Emit("        protected override Guid OnGetEntityId() => _entityId;");
        Emit("        /// <inheritdoc/>");
        Emit("        protected override IEntityBase OnShallowCopy() => new T_EntityImplName_(this);");
        Emit("");
        Emit("        /// <inheritdoc/>");
        Emit("        protected override void OnFreeze()");
        Emit("        {");
        Emit("            base.OnFreeze();");
        foreach (var member in entity.Members)
        {
            using var _ = NewScope(entity, member);
            switch (member.Kind)
            {
                case MemberKind.Struct:
                    break;
                case MemberKind.Entity:
                    if (member.IsNullable)
                    {
                        Emit("            _T_NullableEntityMemberName_?.Freeze();");
                    }
                    else
                    {
                        Emit("            _T_RequiredEntityMemberName_?.Freeze();");
                    }
                    break;
                case MemberKind.Binary:
                    break;
                case MemberKind.String:
                    break;
                default:
                    Emit($"#error Implementation for MemberKind '{member.Kind}' is missing");
                    break;
            } // switch
        }
        Emit("        }");
        Emit("");
        Emit("        /// <inheritdoc/>");
        Emit("        protected override async ValueTask OnPack(IBlobStore blobStore, CancellationToken cancellation)");
        Emit("        {");
        Emit("            await base.OnPack(blobStore, cancellation);");
        foreach (var member in entity.Members)
        {
            using var _ = NewScope(entity, member);
            switch (member.Kind)
            {
                case MemberKind.Struct:
                    break;
                case MemberKind.Entity:
                    if (member.IsNullable)
                    {
                        Emit("            await T_NullableEntityMemberName__Pack(blobStore, cancellation);");
                    }
                    else
                    {
                        Emit("            await T_RequiredEntityMemberName__Pack(blobStore, cancellation);");
                    }
                    break;
                case MemberKind.Binary:
                    if (member.IsNullable)
                    {
                        Emit("            await T_NullableBinaryMemberName__Pack(blobStore, cancellation);");
                    }
                    else
                    {
                        Emit("            await T_RequiredBinaryMemberName__Pack(blobStore, cancellation);");
                    }
                    break;
                case MemberKind.String:
                    if (member.IsNullable)
                    {
                        if (member.IsCustom)
                        {
                            Emit("            await T_NullableCustomStringMemberName__Pack(blobStore, cancellation);");
                        }
                        else
                        {
                            Emit("            await T_NullableNativeStringMemberName__Pack(blobStore, cancellation);");
                        }
                    }
                    else
                    {
                        if (member.IsCustom)
                        {
                            Emit("            await T_RequiredCustomStringMemberName__Pack(blobStore, cancellation);");
                        }
                        else
                        {
                            Emit("            await T_RequiredNativeStringMemberName__Pack(blobStore, cancellation);");
                        }
                    }
                    break;
                default:
                    Emit($"#error Implementation for MemberKind '{member.Kind}' is missing");
                    break;
            } // switch
        }
        Emit("        }");
        Emit("");
        Emit("        /// <inheritdoc/>");
        Emit("        protected override async ValueTask OnUnpack(IBlobStore blobStore, int depth, CancellationToken cancellation)");
        Emit("        {");
        Emit("            await base.OnUnpack(blobStore, depth, cancellation);");
        foreach (var member in entity.Members)
        {
            using var _ = NewScope(entity, member);
            switch (member.Kind)
            {
                case MemberKind.Struct:
                    break;
                case MemberKind.Entity:
                    if (member.IsNullable)
                    {
                        Emit("            await T_NullableEntityMemberName__Unpack(blobStore, depth, cancellation);");
                    }
                    else
                    {
                        Emit("            await T_RequiredEntityMemberName__Unpack(blobStore, depth, cancellation);");
                    }
                    break;
                case MemberKind.Binary:
                    if (member.IsNullable)
                    {
                        Emit("            await T_NullableBinaryMemberName__Unpack(blobStore, cancellation);");
                    }
                    else
                    {
                        Emit("            await T_RequiredBinaryMemberName__Unpack(blobStore, cancellation);");
                    }
                    break;
                case MemberKind.String:
                    if (member.IsNullable)
                    {
                        if (member.IsCustom)
                        {
                            Emit("            await T_NullableCustomStringMemberName__Unpack(blobStore, cancellation);");
                        }
                        else
                        {
                            Emit("            await T_NullableNativeStringMemberName__Unpack(blobStore, cancellation);");
                        }
                    }
                    else
                    {
                        if (member.IsCustom)
                        {
                            Emit("            await T_RequiredCustomStringMemberName__Unpack(blobStore, cancellation);");
                        }
                        else
                        {
                            Emit("            await T_RequiredNativeStringMemberName__Unpack(blobStore, cancellation);");
                        }
                    }
                    break;
                default:
                    Emit($"#error Implementation for MemberKind '{member.Kind}' is missing");
                    break;
            } // switch
        }
        Emit("        }");
        Emit("");
        Emit("        // -------------------- field map -----------------------------");
        Emit("        //  Seq.  Off.  Len.  End.  Type    Name");
        Emit("        //  ----  ----  ----  ----  ------- -------");
        foreach (var member in entity.Members)
        {
            using var _ = NewScope(entity, member);
            Emit("        //  T_MemberSequenceR4_  T_FieldOffsetR4_  T_FieldLengthR4_  T_MemberBELE_    T_MemberTypeL7_ T_MemberName_");
            if (member.NullAddress is not null)
            {
                Emit("        //        T_BitsFieldOffsetR4_  T_NullBitPositionR4_                T_MemberName_ (isNull bit)");
            }
        }
        Emit("        // ------------------------------------------------------------");
        Emit("");
        Emit("        /// <summary>");
        Emit("        /// Creates a new instance of the T_EntityImplName_ entity.");
        Emit("        /// </summary>");
        Emit("        protected T_EntityImplName_(EntityMetadata metadata) : base(metadata)");
        Emit("        {");
        Emit("            _readonlyLocalBlock = _readonlyGlobalBlock.Slice(BlockOffset, BlockLength);");
        Emit("            _writableLocalBlock = _writableGlobalBlock.Slice(BlockOffset, BlockLength);");
        Emit("        }");
        Emit("");
        Emit("        /// <summary>");
        Emit("        /// Creates a new instance of the T_EntityImplName_ entity.");
        Emit("        /// </summary>");
        Emit("        public T_EntityImplName_() : base(_metadata)");
        Emit("        {");
        Emit("            _readonlyLocalBlock = _readonlyGlobalBlock.Slice(BlockOffset, BlockLength);");
        Emit("            _writableLocalBlock = _writableGlobalBlock.Slice(BlockOffset, BlockLength);");
        Emit("");
        Emit("        }");
        Emit("");
        Emit("        /// <summary>");
        Emit("        /// Creates a new instance of the T_EntityImplName_ entity by copying from the source instance.");
        Emit("        /// </summary>");
        Emit("        protected T_EntityImplName_(EntityMetadata metadata, T_EntityImplName_ source) : base(metadata, source)");
        Emit("        {");
        Emit("            _readonlyLocalBlock = _readonlyGlobalBlock.Slice(BlockOffset, BlockLength);");
        Emit("            _writableLocalBlock = _writableGlobalBlock.Slice(BlockOffset, BlockLength);");
        foreach (var member in entity.Members)
        {
            using var _ = NewScope(entity, member);
            switch (member.Kind)
            {
                case MemberKind.Struct:
                    if (member.IsNullable)
                    {
                        if (member.IsCustom)
                        {
                            Emit("            this.T_NullableCustomStructMemberName_ = source.T_NullableCustomStructMemberName_;");
                        }
                        else
                        {
                            Emit("            this.T_NullableNativeStructMemberName_ = source.T_NullableNativeStructMemberName_;");
                        }
                    }
                    else
                    {
                        if (member.IsCustom)
                        {
                            Emit("            this.T_RequiredCustomStructMemberName_ = source.T_RequiredCustomStructMemberName_;");
                        }
                        else
                        {
                            Emit("            this.T_RequiredNativeStructMemberName_ = source.T_RequiredNativeStructMemberName_;");
                        }
                    }
                    break;
                case MemberKind.Entity:
                    if (member.IsNullable)
                    {
                        Emit("            _T_NullableEntityMemberName_ = source._T_NullableEntityMemberName_;");
                    }
                    else
                    {
                        Emit("            _T_RequiredEntityMemberName_ = source._T_RequiredEntityMemberName_;");
                    }
                    break;
                case MemberKind.Binary:
                    if (member.IsNullable)
                    {
                        Emit("            _T_NullableBinaryMemberName_ = source._T_NullableBinaryMemberName_;");
                    }
                    else
                    {
                        Emit("            _T_RequiredBinaryMemberName_ = source._T_RequiredBinaryMemberName_;");
                    }
                    break;
                case MemberKind.String:
                    if (member.IsNullable)
                    {
                        if (member.IsCustom)
                        {
                            Emit("            _T_NullableCustomStringMemberName_ = source._T_NullableCustomStringMemberName_;");
                        }
                        else
                        {
                            Emit("            _T_NullableNativeStringMemberName_ = source._T_NullableNativeStringMemberName_;");
                        }
                    }
                    else
                    {
                        if (member.IsCustom)
                        {
                            Emit("            _T_RequiredCustomStringMemberName_ = source._T_RequiredCustomStringMemberName_;");
                        }
                        else
                        {
                            Emit("            _T_RequiredNativeStringMemberName_ = source._T_RequiredNativeStringMemberName_;");
                        }
                    }
                    break;
                default:
                    Emit($"#error Implementation for MemberKind '{member.Kind}' is missing");
                    break;
            } // switch
        }
        Emit("        }");
        Emit("");
        Emit("        /// <summary>");
        Emit("        /// Creates a new instance of the T_EntityImplName_ entity by copying from the source instance.");
        Emit("        /// </summary>");
        Emit("        public T_EntityImplName_(T_EntityImplName_ source) : this(_metadata, source) { }");
        Emit("");
        Emit("        /// <summary>");
        Emit("        /// Creates a new instance of the T_EntityImplName_ entity by copying from the source interface.");
        Emit("        /// </summary>");
        Emit("        protected T_EntityImplName_(EntityMetadata metadata, T_IntfNameSpace_.T_EntityIntfName_ source) : base(metadata, source)");
        Emit("        {");
        Emit("            _readonlyLocalBlock = _readonlyGlobalBlock.Slice(BlockOffset, BlockLength);");
        Emit("            _writableLocalBlock = _writableGlobalBlock.Slice(BlockOffset, BlockLength);");
        foreach (var member in entity.Members)
        {
            using var _ = NewScope(entity, member);
            switch (member.Kind)
            {
                case MemberKind.Struct:
                    if (member.IsNullable)
                    {
                        if (member.IsCustom)
                        {
                            Emit("            this.T_NullableCustomStructMemberName_ = source.T_NullableCustomStructMemberName_;");
                        }
                        else
                        {
                            Emit("            this.T_NullableNativeStructMemberName_ = source.T_NullableNativeStructMemberName_;");
                        }
                    }
                    else
                    {
                        if (member.IsCustom)
                        {
                            Emit("            this.T_RequiredCustomStructMemberName_ = source.T_RequiredCustomStructMemberName_;");
                        }
                        else
                        {
                            Emit("            this.T_RequiredNativeStructMemberName_ = source.T_RequiredNativeStructMemberName_;");
                        }
                    }
                    break;
                case MemberKind.Entity:
                    if (member.IsNullable)
                    {
                        Emit("            _T_NullableEntityMemberName_ = source.T_NullableEntityMemberName_ is null ? null : T_MemberTypeImplSpace_.T_MemberTypeImplName_.CreateNullable(source.T_NullableEntityMemberName_);");
                    }
                    else
                    {
                        Emit("            _T_RequiredEntityMemberName_ = T_MemberTypeImplSpace_.T_MemberTypeImplName_.CreateRequired(source.T_RequiredEntityMemberName_);");
                    }
                    break;
                case MemberKind.Binary:
                    if (member.IsNullable)
                    {
                        Emit("            _T_NullableBinaryMemberName_ = source.T_NullableBinaryMemberName_;");
                    }
                    else
                    {
                        Emit("            _T_RequiredBinaryMemberName_ = source.T_RequiredBinaryMemberName_;");
                    }
                    break;
                case MemberKind.String:
                    if (member.IsNullable)
                    {
                        if (member.IsCustom)
                        {
                            Emit("            _T_NullableCustomStringMemberName_ = source.T_NullableCustomStringMemberName_ is null ? null : T_ConverterSpace_.T_StringConverterName_.ToNative(source.T_NullableCustomStringMemberName_);");
                        }
                        else
                        {
                            Emit("            _T_NullableNativeStringMemberName_ = source.T_NullableNativeStringMemberName_;");
                        }
                    }
                    else
                    {
                        if (member.IsCustom)
                        {
                            Emit("            _T_RequiredCustomStringMemberName_ = T_ConverterSpace_.T_StringConverterName_.ToNative(source.T_RequiredCustomStringMemberName_);");
                        }
                        else
                        {
                            Emit("            _T_RequiredNativeStringMemberName_ = source.T_RequiredNativeStringMemberName_;");
                        }
                    }
                    break;
                default:
                    Emit($"#error Implementation for MemberKind '{member.Kind}' is missing");
                    break;
            } // switch
        }
        Emit("        }");
        Emit("");
        Emit("        /// <summary>");
        Emit("        /// Creates a new instance of the T_EntityImplName_ entity by copying from the source interface.");
        Emit("        /// </summary>");
        Emit("        public T_EntityImplName_(T_IntfNameSpace_.T_EntityIntfName_ source) : this(_metadata, source) { }");
        Emit("");
        Emit("        /// <summary>");
        Emit("        /// Creates a new frozen instance of the T_EntityImplName_ entity by copying from the source.");
        Emit("        /// </summary>");
        Emit("        protected T_EntityImplName_(EntityMetadata metadata, ReadOnlyMemory<byte> buffer) : base(metadata, buffer)");
        Emit("        {");
        Emit("            _readonlyLocalBlock = _readonlyGlobalBlock.Slice(BlockOffset, BlockLength);");
        Emit("            _writableLocalBlock = Memory<byte>.Empty;");
        Emit("        }");
        Emit("");
        Emit("        /// <summary>");
        Emit("        /// Creates a new frozen instance of the T_EntityImplName_ entity by deserializing the received buffer.");
        Emit("        /// </summary>");
        Emit("        public T_EntityImplName_(ReadOnlyMemory<byte> buffer) : base(_metadata, buffer)");
        Emit("        {");
        Emit("            _readonlyLocalBlock = _readonlyGlobalBlock.Slice(BlockOffset, BlockLength);");
        Emit("            _writableLocalBlock = Memory<byte>.Empty;");
        Emit("        }");
        Emit("");
        if (false)
        {
            Emit("        private const int T_RequiredNativeStructFieldOffset_ = 0;");
            Emit("        private const int T_RequiredCustomStructFieldOffset_ = 4;");
            Emit("        private const int T_NullableCustomStructFieldOffset_ = 8;");
            Emit("        private const int T_NullableNativeStructFieldOffset_ = 12;");
            Emit("");
            Emit("        private const int T_NullableEntityFieldOffset_ = 64;");
            Emit("        private const int T_RequiredEntityFieldOffset_ = 128;");
            Emit("");
            Emit("        private const int T_NullableBinaryFieldOffset_ = 256;");
            Emit("        private const int T_RequiredBinaryFieldOffset_ = 320;");
            Emit("");
            Emit("        private const int T_NullableCustomStringFieldOffset_ = 448;");
            Emit("        private const int T_NullableNativeStringFieldOffset_ = 512;");
            Emit("        private const int T_RequiredCustomStringFieldOffset_ = 576;");
            Emit("        private const int T_RequiredNativeStringFieldOffset_ = 640;");
            Emit("");
            Emit("        private const int T_FieldLength_ = 4;");
            Emit("        private const bool T_IsBigEndian_ = false;");
            Emit("        private const int T_BitsFieldOffset_ = 0;");
            Emit("        private const int T_BitsFieldLength_ = 4;");
            Emit("        private const int T_NullBitPosition_ = 0;");
        }
        foreach (var member in entity.Members)
        {
            using var _ = NewScope(entity, member);
            switch (member.Kind)
            {
                case MemberKind.Struct:
                    if (member.IsNullable)
                    {
                        if (member.IsCustom)
                        {
                            Emit("        /// <inheritdoc/>");
                            if (member.IsObsolete)
                            {
                                Emit("        [Obsolete(\"T_MemberObsoleteMessage_\", T_MemberObsoleteIsError_)]");
                            }
                            Emit("        public T_CustomStructType_? T_NullableCustomStructMemberName_");
                            Emit("        {");
                            Emit("            get");
                            Emit("            {");
                            Emit("                var bits = new Bits32(Codec_UInt32_LE.ReadFromSpan(_readonlyLocalBlock.Slice(T_BitsFieldOffset_, T_BitsFieldLength_).Span));");
                            Emit("                if (!bits.GetBit(T_NullBitPosition_)) return null;");
                            Emit("                T_NativeStructType_ nativeValue = Codec_T_NativeStructType__T_MemberBELE_.ReadFromSpan(_readonlyLocalBlock.Slice(T_NullableCustomStructFieldOffset_, T_FieldLength_).Span);");
                            Emit("                return T_ConverterSpace_.T_StructConverterName_.ToCustom(nativeValue);");
                            Emit("            }");
                            Emit("            set");
                            Emit("            {");
                            Emit("                ThrowIfFrozen();");
                            Emit("                Bits32 oldBits = new Bits32(Codec_UInt32_LE.ReadFromSpan(_readonlyLocalBlock.Slice(T_BitsFieldOffset_, T_BitsFieldLength_).Span));");
                            Emit("                Bits32 newBits = oldBits.SetBit(T_NullBitPosition_, value.HasValue);");
                            Emit("                if (newBits != oldBits)");
                            Emit("                {");
                            Emit("                    Codec_UInt32_LE.WriteToSpan(_writableLocalBlock.Slice(T_BitsFieldOffset_, T_BitsFieldLength_).Span, newBits.Data);");
                            Emit("                }");
                            Emit("                if (value.HasValue)");
                            Emit("                {");
                            Emit("                    T_NativeStructType_ nativeValue = T_ConverterSpace_.T_StructConverterName_.ToNative(value.Value);");
                            Emit("                    Codec_T_NativeStructType__T_MemberBELE_.WriteToSpan(_writableLocalBlock.Slice(T_NullableCustomStructFieldOffset_, T_FieldLength_).Span, nativeValue);");
                            Emit("                }");
                            Emit("                else");
                            Emit("                {");
                            Emit("                    _writableLocalBlock.Slice(T_NullableCustomStructFieldOffset_, T_FieldLength_).Span.Clear();");
                            Emit("                }");
                            Emit("            }");
                            Emit("        }");
                        }
                        else
                        {
                            Emit("        /// <inheritdoc/>");
                            if (member.IsObsolete)
                            {
                                Emit("        [Obsolete(\"T_MemberObsoleteMessage_\", T_MemberObsoleteIsError_)]");
                            }
                            Emit("        public T_NativeStructType_? T_NullableNativeStructMemberName_");
                            Emit("        {");
                            Emit("            get");
                            Emit("            {");
                            Emit("                var bits = new Bits32(Codec_UInt32_LE.ReadFromSpan(_readonlyLocalBlock.Slice(T_BitsFieldOffset_, T_BitsFieldLength_).Span));");
                            Emit("                if (!bits.GetBit(T_NullBitPosition_)) return null;");
                            Emit("                return Codec_T_NativeStructType__T_MemberBELE_.ReadFromSpan(_readonlyLocalBlock.Slice(T_NullableNativeStructFieldOffset_, T_FieldLength_).Span);");
                            Emit("            }");
                            Emit("            set");
                            Emit("            {");
                            Emit("                ThrowIfFrozen();");
                            Emit("                Bits32 oldBits = new Bits32(Codec_UInt32_LE.ReadFromSpan(_readonlyLocalBlock.Slice(T_BitsFieldOffset_, T_BitsFieldLength_).Span));");
                            Emit("                Bits32 newBits = oldBits.SetBit(T_NullBitPosition_, value.HasValue);");
                            Emit("                if (newBits != oldBits)");
                            Emit("                {");
                            Emit("                    Codec_UInt32_LE.WriteToSpan(_writableLocalBlock.Slice(T_BitsFieldOffset_, T_BitsFieldLength_).Span, newBits.Data);");
                            Emit("                }");
                            Emit("                if (value.HasValue)");
                            Emit("                {");
                            Emit("                    Codec_T_NativeStructType__T_MemberBELE_.WriteToSpan(_writableLocalBlock.Slice(T_NullableNativeStructFieldOffset_, T_FieldLength_).Span, value.Value);");
                            Emit("                }");
                            Emit("                else");
                            Emit("                {");
                            Emit("                    _writableLocalBlock.Slice(T_NullableNativeStructFieldOffset_, T_FieldLength_).Span.Clear();");
                            Emit("                }");
                            Emit("            }");
                            Emit("        }");
                        }
                    }
                    else
                    {
                        if (member.IsCustom)
                        {
                            Emit("        /// <inheritdoc/>");
                            if (member.IsObsolete)
                            {
                                Emit("        [Obsolete(\"T_MemberObsoleteMessage_\", T_MemberObsoleteIsError_)]");
                            }
                            Emit("        public T_CustomStructType_ T_RequiredCustomStructMemberName_");
                            Emit("        {");
                            Emit("            get");
                            Emit("            {");
                            Emit("                T_NativeStructType_ nativeValue = Codec_T_NativeStructType__T_MemberBELE_.ReadFromSpan(_readonlyLocalBlock.Slice(T_RequiredCustomStructFieldOffset_, T_FieldLength_).Span);");
                            Emit("                return T_ConverterSpace_.T_StructConverterName_.ToCustom(nativeValue);");
                            Emit("            }");
                            Emit("            set");
                            Emit("            {");
                            Emit("                ThrowIfFrozen();");
                            Emit("                T_NativeStructType_ nativeValue = T_ConverterSpace_.T_StructConverterName_.ToNative(value);");
                            Emit("                Codec_T_NativeStructType__T_MemberBELE_.WriteToSpan(_writableLocalBlock.Slice(T_RequiredCustomStructFieldOffset_, T_FieldLength_).Span, nativeValue);");
                            Emit("            }");
                            Emit("        }");
                        }
                        else
                        {
                            Emit("        /// <inheritdoc/>");
                            if (member.IsObsolete)
                            {
                                Emit("        [Obsolete(\"T_MemberObsoleteMessage_\", T_MemberObsoleteIsError_)]");
                            }
                            Emit("        public T_NativeStructType_ T_RequiredNativeStructMemberName_");
                            Emit("        {");
                            Emit("            get");
                            Emit("            {");
                            Emit("                return Codec_T_NativeStructType__T_MemberBELE_.ReadFromSpan(_readonlyLocalBlock.Slice(T_RequiredNativeStructFieldOffset_, T_FieldLength_).Span);");
                            Emit("            }");
                            Emit("            set");
                            Emit("            {");
                            Emit("                ThrowIfFrozen();");
                            Emit("                Codec_T_NativeStructType__T_MemberBELE_.WriteToSpan(_writableLocalBlock.Slice(T_RequiredNativeStructFieldOffset_, T_FieldLength_).Span, value);");
                            Emit("            }");
                            Emit("        }");
                        }
                    }
                    break;
                case MemberKind.Entity:
                    if (member.IsNullable)
                    {
                        Emit("        private async ValueTask T_NullableEntityMemberName__Pack(IBlobStore blobStore, CancellationToken cancellation)");
                        Emit("        {");
                        Emit("            var writableField = _writableLocalBlock.Slice(T_NullableEntityFieldOffset_, 64);");
                        Emit("            if (_T_NullableEntityMemberName_ is null)");
                        Emit("            {");
                        Emit("                writableField.Span.Clear();");
                        Emit("            }");
                        Emit("            else");
                        Emit("            {");
                        Emit("                await _T_NullableEntityMemberName_.Pack(blobStore, cancellation);");
                        Emit("                ReadOnlyMemory<byte> buffer = _T_NullableEntityMemberName_.Serialize();");
                        Emit("                await PackData(buffer, writableField, blobStore, cancellation);");
                        Emit("            }");
                        Emit("        }");
                        Emit("        private async ValueTask T_NullableEntityMemberName__Unpack(IBlobStore blobStore, int depth, CancellationToken cancellation)");
                        Emit("        {");
                        Emit("            var readonlyField = _readonlyLocalBlock.Slice(T_NullableEntityFieldOffset_, 64);");
                        Emit("            var data = await UnpackData(readonlyField, blobStore, cancellation);");
                        Emit("            _T_NullableEntityMemberName_ = null;");
                        Emit("            if (data.HasValue)");
                        Emit("            {");
                        Emit("                _T_NullableEntityMemberName_ = T_MemberTypeImplSpace_.T_MemberTypeImplName_.DeserializeFrom(data.Value);");
                        Emit("                await _T_NullableEntityMemberName_.Unpack(blobStore, depth - 1, cancellation);");
                        Emit("            }");
                        Emit("        }");
                        Emit("        private T_MemberTypeImplSpace_.T_MemberTypeImplName_? _T_NullableEntityMemberName_;");
                        Emit("        /// <inheritdoc/>");
                        if (member.IsObsolete)
                        {
                            Emit("        [Obsolete(\"T_MemberObsoleteMessage_\", T_MemberObsoleteIsError_)]");
                        }
                        Emit("        public T_MemberTypeImplSpace_.T_MemberTypeImplName_? T_NullableEntityMemberName_");
                        Emit("        {");
                        Emit("            get => IfUnpacked(_T_NullableEntityMemberName_);");
                        Emit("            set => _T_NullableEntityMemberName_ = IfNotFrozen(value);");
                        Emit("        }");
                        Emit("        T_MemberTypeIntfSpace_.T_MemberTypeIntfName_? T_IntfNameSpace_.T_EntityIntfName_.T_NullableEntityMemberName_");
                        Emit("        {");
                        Emit("            get => IfUnpacked(_T_NullableEntityMemberName_);");
                        Emit("            set => _T_NullableEntityMemberName_ = IfNotFrozen(T_MemberTypeImplSpace_.T_MemberTypeImplName_.CreateNullable(value));");
                        Emit("        }");
                    }
                    else
                    {
                        Emit("        private async ValueTask T_RequiredEntityMemberName__Pack(IBlobStore blobStore, CancellationToken cancellation)");
                        Emit("        {");
                        Emit("            var writableField = _writableLocalBlock.Slice(T_RequiredEntityFieldOffset_, 64);");
                        Emit("            if (_T_RequiredEntityMemberName_ is null)");
                        Emit("            {");
                        Emit("                _T_RequiredEntityMemberName_ = await CreateEmpty<T_MemberTypeImplSpace_.T_MemberTypeImplName_>(blobStore, cancellation);");
                        Emit("            }");
                        Emit("            await _T_RequiredEntityMemberName_.Pack(blobStore, cancellation);");
                        Emit("            ReadOnlyMemory<byte> buffer = _T_RequiredEntityMemberName_.Serialize();");
                        Emit("            await PackData(buffer, writableField, blobStore, cancellation);");
                        Emit("        }");
                        Emit("        private async ValueTask T_RequiredEntityMemberName__Unpack(IBlobStore blobStore, int depth, CancellationToken cancellation)");
                        Emit("        {");
                        Emit("            var readonlyField = _readonlyLocalBlock.Slice(T_RequiredEntityFieldOffset_, 64);");
                        Emit("            var data = await UnpackData(readonlyField, blobStore, cancellation);");
                        Emit("            if (data.HasValue)");
                        Emit("            {");
                        Emit("                _T_RequiredEntityMemberName_ = T_MemberTypeImplSpace_.T_MemberTypeImplName_.DeserializeFrom(data.Value);");
                        Emit("                await _T_RequiredEntityMemberName_.Unpack(blobStore, depth - 1, cancellation);");
                        Emit("            }");
                        Emit("            else");
                        Emit("            {");
                        Emit("                _T_RequiredEntityMemberName_ = await CreateEmpty<T_MemberTypeImplSpace_.T_MemberTypeImplName_>(blobStore, cancellation);");
                        Emit("            }");
                        Emit("        }");
                        Emit("        private T_MemberTypeImplSpace_.T_MemberTypeImplName_? _T_RequiredEntityMemberName_ = null;");
                        Emit("        /// <inheritdoc/>");
                        if (member.IsObsolete)
                        {
                            Emit("        [Obsolete(\"T_MemberObsoleteMessage_\", T_MemberObsoleteIsError_)]");
                        }
                        Emit("        public T_MemberTypeImplSpace_.T_MemberTypeImplName_ T_RequiredEntityMemberName_");
                        Emit("        {");
                        Emit("            get => IfNotNull(IfUnpacked(_T_RequiredEntityMemberName_));");
                        Emit("            set => _T_RequiredEntityMemberName_ = IfNotFrozen(value);");
                        Emit("        }");
                        Emit("        T_MemberTypeIntfSpace_.T_MemberTypeIntfName_ T_IntfNameSpace_.T_EntityIntfName_.T_RequiredEntityMemberName_");
                        Emit("        {");
                        Emit("            get => IfNotNull(IfUnpacked(_T_RequiredEntityMemberName_));");
                        Emit("            set => _T_RequiredEntityMemberName_ = IfNotFrozen(T_MemberTypeImplSpace_.T_MemberTypeImplName_.CreateRequired(value));");
                        Emit("        }");
                    }
                    break;
                case MemberKind.Binary:
                    if (member.IsNullable)
                    {
                        Emit("        private async ValueTask T_NullableBinaryMemberName__Pack(IBlobStore blobStore, CancellationToken cancellation)");
                        Emit("        {");
                        Emit("            var writableField = _writableLocalBlock.Slice(T_NullableBinaryFieldOffset_, 64);");
                        Emit("            if (_T_NullableBinaryMemberName_ is null)");
                        Emit("            {");
                        Emit("                writableField.Span.Clear();");
                        Emit("            }");
                        Emit("            else");
                        Emit("            {");
                        Emit("                ReadOnlyMemory<byte> buffer = _T_NullableBinaryMemberName_.AsMemory();");
                        Emit("                await PackData(buffer, writableField, blobStore, cancellation);");
                        Emit("            }");
                        Emit("        }");
                        Emit("        private async ValueTask T_NullableBinaryMemberName__Unpack(IBlobStore blobStore, CancellationToken cancellation)");
                        Emit("        {");
                        Emit("            var readonlyField = _readonlyLocalBlock.Slice(T_NullableBinaryFieldOffset_, 64);");
                        Emit("            var data = await UnpackData(readonlyField, blobStore, cancellation);");
                        Emit("            _T_NullableBinaryMemberName_ = data.HasValue ? Octets.Wrap(data.Value) : null;");
                        Emit("        }");
                        Emit("        private Octets? _T_NullableBinaryMemberName_;");
                        Emit("        /// <inheritdoc/>");
                        if (member.IsObsolete)
                        {
                            Emit("        [Obsolete(\"T_MemberObsoleteMessage_\", T_MemberObsoleteIsError_)]");
                        }
                        Emit("        public Octets? T_NullableBinaryMemberName_");
                        Emit("        {");
                        Emit("            get => IfUnpacked(_T_NullableBinaryMemberName_);");
                        Emit("            set => _T_NullableBinaryMemberName_ = IfNotFrozen(value);");
                        Emit("        }");
                    }
                    else
                    {
                        Emit("        private async ValueTask T_RequiredBinaryMemberName__Pack(IBlobStore blobStore, CancellationToken cancellation)");
                        Emit("        {");
                        Emit("            var writableField = _writableLocalBlock.Slice(T_RequiredBinaryFieldOffset_, 64);");
                        Emit("            var buffer = _T_RequiredBinaryMemberName_.AsMemory();");
                        Emit("            await PackData(buffer, writableField, blobStore, cancellation);");
                        Emit("        }");
                        Emit("        private async ValueTask T_RequiredBinaryMemberName__Unpack(IBlobStore blobStore, CancellationToken cancellation)");
                        Emit("        {");
                        Emit("            var readonlyField = _readonlyLocalBlock.Slice(T_RequiredBinaryFieldOffset_, 64);");
                        Emit("            var data = await UnpackData(readonlyField, blobStore, cancellation);");
                        Emit("            _T_RequiredBinaryMemberName_ = data.HasValue ? Octets.Wrap(data.Value) : Octets.Empty;");
                        Emit("        }");
                        Emit("        private Octets _T_RequiredBinaryMemberName_ = Octets.Empty;");
                        Emit("        /// <inheritdoc/>");
                        if (member.IsObsolete)
                        {
                            Emit("        [Obsolete(\"T_MemberObsoleteMessage_\", T_MemberObsoleteIsError_)]");
                        }
                        Emit("        public Octets T_RequiredBinaryMemberName_");
                        Emit("        {");
                        Emit("            get => IfUnpacked(_T_RequiredBinaryMemberName_);");
                        Emit("            set => _T_RequiredBinaryMemberName_ = IfNotFrozen(value);");
                        Emit("        }");
                    }
                    break;
                case MemberKind.String:
                    if (member.IsNullable)
                    {
                        if (member.IsCustom)
                        {
                            Emit("        private async ValueTask T_NullableCustomStringMemberName__Pack(IBlobStore blobStore, CancellationToken cancellation)");
                            Emit("        {");
                            Emit("            var writableField = _writableLocalBlock.Slice(T_NullableCustomStringFieldOffset_, 64);");
                            Emit("            await PackText(_T_NullableCustomStringMemberName_, writableField, blobStore, cancellation);");
                            Emit("        }");
                            Emit("        private async ValueTask T_NullableCustomStringMemberName__Unpack(IBlobStore blobStore, CancellationToken cancellation)");
                            Emit("        {");
                            Emit("            var readonlyField = _readonlyLocalBlock.Slice(T_NullableCustomStringFieldOffset_, 64);");
                            Emit("            var data = await UnpackData(readonlyField, blobStore, cancellation);");
                            Emit("#if NET8_0_OR_GREATER");
                            Emit("            _T_NullableCustomStringMemberName_ = data.HasValue ? System.Text.Encoding.UTF8.GetString(data.Value.Span) : null;");
                            Emit("#else");
                            Emit("            _T_NullableCustomStringMemberName_ = data.HasValue ? System.Text.Encoding.UTF8.GetString(data.Value.ToArray()) : null;");
                            Emit("#endif");
                            Emit("        }");
                            Emit("        private string? _T_NullableCustomStringMemberName_;");
                            Emit("        /// <inheritdoc/>");
                            if (member.IsObsolete)
                            {
                                Emit("        [Obsolete(\"T_MemberObsoleteMessage_\", T_MemberObsoleteIsError_)]");
                            }
                            Emit("        public T_CustomStringType_? T_NullableCustomStringMemberName_");
                            Emit("        {");
                            Emit("            get");
                            Emit("            {");
                            Emit("                ThrowIfNotUnpacked();");
                            Emit("                return _T_NullableCustomStringMemberName_ is null ? null : T_ConverterSpace_.T_StringConverterName_.ToCustom(_T_NullableCustomStringMemberName_);");
                            Emit("            }");
                            Emit("            set");
                            Emit("            {");
                            Emit("                ThrowIfFrozen();");
                            Emit("                _T_NullableCustomStringMemberName_ = value is null ? null : T_ConverterSpace_.T_StringConverterName_.ToNative(value);");
                            Emit("            }");
                            Emit("        }");
                        }
                        else
                        {
                            Emit("        private async ValueTask T_NullableNativeStringMemberName__Pack(IBlobStore blobStore, CancellationToken cancellation)");
                            Emit("        {");
                            Emit("            var writableField = _writableLocalBlock.Slice(T_NullableNativeStringFieldOffset_, 64);");
                            Emit("            await PackText(_T_NullableNativeStringMemberName_, writableField, blobStore, cancellation);");
                            Emit("        }");
                            Emit("        private async ValueTask T_NullableNativeStringMemberName__Unpack(IBlobStore blobStore, CancellationToken cancellation)");
                            Emit("        {");
                            Emit("            var readonlyField = _readonlyLocalBlock.Slice(T_NullableNativeStringFieldOffset_, 64);");
                            Emit("            var data = await UnpackData(readonlyField, blobStore, cancellation);");
                            Emit("#if NET8_0_OR_GREATER");
                            Emit("            _T_NullableNativeStringMemberName_ = data.HasValue ? System.Text.Encoding.UTF8.GetString(data.Value.Span) : null;");
                            Emit("#else");
                            Emit("            _T_NullableNativeStringMemberName_ = data.HasValue ? System.Text.Encoding.UTF8.GetString(data.Value.ToArray()) : null;");
                            Emit("#endif");
                            Emit("        }");
                            Emit("        private string? _T_NullableNativeStringMemberName_;");
                            Emit("        /// <inheritdoc/>");
                            if (member.IsObsolete)
                            {
                                Emit("        [Obsolete(\"T_MemberObsoleteMessage_\", T_MemberObsoleteIsError_)]");
                            }
                            Emit("        public string? T_NullableNativeStringMemberName_");
                            Emit("        {");
                            Emit("            get => IfUnpacked(_T_NullableNativeStringMemberName_);");
                            Emit("            set => _T_NullableNativeStringMemberName_ = IfNotFrozen(value);");
                            Emit("        }");
                        }
                    }
                    else
                    {
                        if (member.IsCustom)
                        {
                            Emit("        private async ValueTask T_RequiredCustomStringMemberName__Pack(IBlobStore blobStore, CancellationToken cancellation)");
                            Emit("        {");
                            Emit("            var writableField = _writableLocalBlock.Slice(T_RequiredCustomStringFieldOffset_, 64);");
                            Emit("            await PackText(_T_RequiredCustomStringMemberName_, writableField, blobStore, cancellation);");
                            Emit("        }");
                            Emit("        private async ValueTask T_RequiredCustomStringMemberName__Unpack(IBlobStore blobStore, CancellationToken cancellation)");
                            Emit("        {");
                            Emit("            var readonlyField = _readonlyLocalBlock.Slice(T_RequiredCustomStringFieldOffset_, 64);");
                            Emit("            var data = await UnpackData(readonlyField, blobStore, cancellation);");
                            Emit("#if NET8_0_OR_GREATER");
                            Emit("            _T_RequiredCustomStringMemberName_ = data.HasValue ? System.Text.Encoding.UTF8.GetString(data.Value.Span) : string.Empty;");
                            Emit("#else");
                            Emit("            _T_RequiredCustomStringMemberName_ = data.HasValue ? System.Text.Encoding.UTF8.GetString(data.Value.ToArray()) : string.Empty;");
                            Emit("#endif");
                            Emit("        }");
                            Emit("        private string _T_RequiredCustomStringMemberName_ = string.Empty;");
                            Emit("        /// <inheritdoc/>");
                            if (member.IsObsolete)
                            {
                                Emit("        [Obsolete(\"T_MemberObsoleteMessage_\", T_MemberObsoleteIsError_)]");
                            }
                            Emit("        public T_CustomStringType_ T_RequiredCustomStringMemberName_");
                            Emit("        {");
                            Emit("            get");
                            Emit("            {");
                            Emit("                ThrowIfNotUnpacked();");
                            Emit("                return T_ConverterSpace_.T_StringConverterName_.ToCustom(_T_RequiredCustomStringMemberName_);");
                            Emit("            }");
                            Emit("            set");
                            Emit("            {");
                            Emit("                ThrowIfFrozen();");
                            Emit("                _T_RequiredCustomStringMemberName_ = T_ConverterSpace_.T_StringConverterName_.ToNative(value);");
                            Emit("            }");
                            Emit("        }");
                        }
                        else
                        {
                            Emit("        private async ValueTask T_RequiredNativeStringMemberName__Pack(IBlobStore blobStore, CancellationToken cancellation)");
                            Emit("        {");
                            Emit("            var writableField = _writableLocalBlock.Slice(T_RequiredNativeStringFieldOffset_, 64);");
                            Emit("            await PackText(_T_RequiredNativeStringMemberName_, writableField, blobStore, cancellation);");
                            Emit("        }");
                            Emit("        private async ValueTask T_RequiredNativeStringMemberName__Unpack(IBlobStore blobStore, CancellationToken cancellation)");
                            Emit("        {");
                            Emit("            var readonlyField = _readonlyLocalBlock.Slice(T_RequiredNativeStringFieldOffset_, 64);");
                            Emit("            var data = await UnpackData(readonlyField, blobStore, cancellation);");
                            Emit("#if NET8_0_OR_GREATER");
                            Emit("            _T_RequiredNativeStringMemberName_ = data.HasValue ? System.Text.Encoding.UTF8.GetString(data.Value.Span) : string.Empty;");
                            Emit("#else");
                            Emit("            _T_RequiredNativeStringMemberName_ = data.HasValue ? System.Text.Encoding.UTF8.GetString(data.Value.ToArray()) : string.Empty;");
                            Emit("#endif");
                            Emit("        }");
                            Emit("        private string _T_RequiredNativeStringMemberName_ = string.Empty;");
                            Emit("        /// <inheritdoc/>");
                            if (member.IsObsolete)
                            {
                                Emit("        [Obsolete(\"T_MemberObsoleteMessage_\", T_MemberObsoleteIsError_)]");
                            }
                            Emit("        public string T_RequiredNativeStringMemberName_");
                            Emit("        {");
                            Emit("            get => IfUnpacked(_T_RequiredNativeStringMemberName_);");
                            Emit("            set => _T_RequiredNativeStringMemberName_ = IfNotFrozen(value);");
                            Emit("        }");
                        }
                    }
                    break;
                default:
                    Emit($"#error Implementation for MemberKind '{member.Kind}' is missing");
                    break;
            } // switch
            Emit("");
        }
        Emit("");
        Emit("        /// <inheritdoc/>");
        Emit("        public bool Equals(T_EntityImplName_? other) => base.Equals(other);");
        Emit("        /// <inheritdoc/>");
        Emit("        public override bool Equals(object? obj) => obj is T_EntityImplName_ other && Equals(other);");
        Emit("        /// <inheritdoc/>");
        Emit("        public override int GetHashCode() => base.GetHashCode();");
        Emit("        /// <inheritdoc/>");
        Emit("        public static bool operator ==(T_EntityImplName_? left, T_EntityImplName_? right) => left is not null ? left.Equals(right) : (right is null);");
        Emit("        /// <inheritdoc/>");
        Emit("        public static bool operator !=(T_EntityImplName_? left, T_EntityImplName_? right) => left is not null ? !left.Equals(right) : (right is not null);");
        Emit("");
        Emit("    }");
        Emit("}");
    }
}

public enum Fill
{
    Zero,
    Part,
    Full
}

public record BinaryMap
{
    public Fill State { get; }
    public BinaryMap? A { get; }
    public BinaryMap? B { get; }

    private readonly sbyte _lenLog2;
    public int SizeInBits => PowerOf2(_lenLog2);
    public (int ByteCount, int BitsRemain) Sizes => (SizeInBits / 8, SizeInBits % 8);

    private readonly struct Result
    {
        public readonly bool Found;
        public readonly BinaryMap? NewMap;
        public readonly int Offset;
        public Result(bool found, BinaryMap? newMap, int offset)
        {
            Found = found;
            NewMap = newMap;
            Offset = offset;
        }
    }

    /// <summary>
    /// Default initial map contains 2^3 or 8 bits (1 byte)
    /// </summary>
    public static BinaryMap Empty { get; } = new BinaryMap(3, Fill.Zero, null, null);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int PowerOf2(sbyte x)
    {
        return 1 << x;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static sbyte Log2(int x)
    {
        sbyte result = 0;
        int test = 1;
        while (test < x)
        {
            result += 1;
            test *= 2;
        }
        return result;
    }

    private BinaryMap(sbyte lenLog2, Fill fill, BinaryMap? a, BinaryMap? b)
    {
        if (lenLog2 < 0)
            throw new ArgumentOutOfRangeException(nameof(lenLog2), lenLog2, $"Must be >= 0");
        _lenLog2 = lenLog2;
        A = a;
        B = b;
        State = fill;
    }

    public BinaryMap Expand()
    {
        var currentSizeInBytes = PowerOf2(_lenLog2) / 8;
        if (_lenLog2 >= 16)
            throw new InvalidOperationException($"Cannot expand block map beyond 8KiB (yet)");
        switch (State)
        {
            case Fill.Zero:
                return new BinaryMap((sbyte)(_lenLog2 + 1), Fill.Zero, null, null);
            case Fill.Part:
                return new BinaryMap((sbyte)(_lenLog2 + 1), Fill.Part, this, new BinaryMap(_lenLog2, Fill.Zero, null, null));
            case Fill.Full:
                return new BinaryMap((sbyte)(_lenLog2 + 1), Fill.Part, this, new BinaryMap(_lenLog2, Fill.Zero, null, null));
            default:
                throw new ArgumentOutOfRangeException(nameof(State), State, null);
        }
    }

    private static Fill CalcFill(Fill? a, Fill? b)
    {
        Fill ax = a ?? Fill.Zero;
        Fill bx = b ?? Fill.Zero;
        if (ax == Fill.Zero && bx == Fill.Zero)
            return Fill.Zero;
        if (ax == Fill.Full && bx == Fill.Full)
            return Fill.Full;
        return Fill.Part;
    }

    private Result assignField(sbyte bitlenLog2)
    {
        if (bitlenLog2 > _lenLog2)
            return new Result(false, null, 0);
        if (State == Fill.Full)
            return new Result(false, null, 0);
        if (bitlenLog2 == _lenLog2)
        {
            if (State == Fill.Zero)
                return new Result(true, new BinaryMap(_lenLog2, Fill.Full, null, null), 0);
            else
                return new Result(false, null, 0);
        }
        // check legs
        int half = 0;
        {
            var a = A ?? new BinaryMap((sbyte)(_lenLog2 - 1), Fill.Zero, null, null);
            var x = a.assignField(bitlenLog2);
            if (x.Found)
                return new Result(true, new BinaryMap(_lenLog2, CalcFill(x.NewMap?.State, B?.State), x.NewMap, B), x.Offset);
            half = a.SizeInBits;
        }
        {
            var b = B ?? new BinaryMap((sbyte)(_lenLog2 - 1), Fill.Zero, null, null);
            var x = b.assignField(bitlenLog2);
            if (x.Found)
                return new Result(true, new BinaryMap(_lenLog2, CalcFill(A?.State, x.NewMap?.State), A, x.NewMap), half + x.Offset);
        }
        return new Result(false, null, 0);
    }

    /// <summary>
    /// Finds and assigns a field of the given size (in bits).
    /// </summary>
    /// <param name="lengthInBits">The length of the field to assign (eg. byte = 8 bits, Int32 = 32 bits)</param>
    /// <returns>An updated map conatining the assignment.</returns>
    public (BinaryMap, int) AssignField(int lengthInBits)
    {
        const int maxLengthInBits = 8 * 1024 * 8; // 64KiB * 8 bits
        if (lengthInBits <= 0)
            throw new ArgumentOutOfRangeException(nameof(lengthInBits), lengthInBits, $"Must be > 0");
        if (lengthInBits > maxLengthInBits)
            throw new InvalidOperationException($"Cannot add fields larger than 8KiB (yet)");
        sbyte lengthLog2 = Log2(lengthInBits);
        bool found = false;
        BinaryMap? map = this;
        int offset = 0;
        while (!found)
        {
            var x = map!.assignField(lengthLog2);
            found = x.Found;
            if (found)
            {
                map = x.NewMap;
                offset = x.Offset;
            }
            else
            {
                map = map.Expand();
            }
        }
        return (map!, offset);
    }
}

public abstract record FieldDef
{
    public int Offset { get; init; }
    public int Length { get; init; }
    public FieldDef(int offset, int length)
    {
        Offset = offset;
        Length = length;
    }

}

public record ExternalFieldDef : FieldDef
{
    public int Sequence { get; init; }
    public BitAddress? NullAddress { get; init; }
    public ExternalFieldDef(string name, int offset, int length, int sequence, BitAddress? nullAddress) : base(offset, length)
    {
        Sequence = sequence;
        NullAddress = nullAddress;
    }
}

public record InternalFieldDef : FieldDef
{
    public int Instance { get; init; }
    public InternalFieldDef(string name, int offset, int length, int instance) : base(offset, length)
    {
        Instance = instance;
    }
}

public record BlockMap
{
    public static bool Vacant(BitArray map, int position, int length)
    {
        for (int i = position; i < (position + length); i++)
        {
            if (map[i]) return false;
        }

        return true;
    }

    public static void Reserve(BitArray map, int position, int length)
    {
        for (int i = position; i < position + length; i++)
        {
            if (map[i]) throw new InvalidOperationException($"Cannot reserve map[{position}..{position + length - 1}] - map[{i}] is already reserved");
            map[i] = true;
        }
    }

    public int BlockSize { get; init; }
    public EquatableArray<FieldDef> Fields { get; init; } = EquatableArray<FieldDef>.Empty;

    public BlockMapBuilder ToBuilder()
    {
        var builder = new BlockMapBuilder();
        builder.AddFields(Fields);
        return builder;
    }

    private string? GetFirstValidationError()
    {
        var map = new BitArray(BlockSize);
        foreach (FieldDef field in Fields)
        {
            // check alignment
            if (field.Offset % field.Length != 0)
                return
                    $"Field incorrectly aligned (Offset={field.Offset},Length={field.Length})";

            // check memory overlaps
            var bytesNeeded = field.Length;
            if (Vacant(map, field.Offset, bytesNeeded))
            {
                Reserve(map, field.Offset, bytesNeeded);
            }
            else
            {
                return $"Field incorrectly mapped (Offset={field.Offset},Length={field.Length})";
            }
        }

        return null;
    }

    public bool IsValid(bool throwOnError = false)
    {
        string? reason = GetFirstValidationError();
        if (reason is null)
            return true;
        if (throwOnError)
            throw new InvalidOperationException(reason);
        return false;
    }

}

public sealed class BlockMapBuilder
{
    private BinaryMap _map = BinaryMap.Empty;
    private List<FieldDef> _fields = new List<FieldDef>();

    public BlockMapBuilder() { }

    public BlockMapBuilder AddField(FieldDef fieldDef)
    {
        int lengthInBits = fieldDef.Length * 8;
        (BinaryMap newMap, int bitOffset) = _map.AssignField(lengthInBits);
        var bitsRemain = bitOffset % 8;
        if (bitsRemain != 0)
            throw new InvalidOperationException($"Can't do bit offsets yet");
        int byteOffset = bitOffset / 8;
        _map = newMap;
        _fields.Add(fieldDef with { Offset = byteOffset });
        return this;
    }

    public BlockMapBuilder AddFields(IEnumerable<FieldDef> fields)
    {
        foreach (var field in fields)
        {
            AddField(field);
        }
        return this;
    }

    public BlockMap Build()
    {
        if (_map.Sizes.BitsRemain != 0)
            throw new InvalidOperationException($"Cannot build maps with bit remainders (yet)");

        return _map.State == Fill.Zero
            ? new BlockMap() { BlockSize = 0 }
            : new BlockMap() { BlockSize = _map.Sizes.ByteCount, Fields = new EquatableArray<FieldDef>(_fields) };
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
        ImplSpaceSuffix = "MemBlocks"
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

    protected override OutputEntity OnCustomizeOutputEntity(OutputEntity outputEntity, Phase2Entity inputEntity, ImmutableArray<Phase2Entity> allEntities)
    {
        // calculate structure code and block offset
        int blockOffset = 0;
        var structureCode = new StructureCode(inputEntity.ClassHeight, inputEntity.BlockLength);
        Phase2Entity? parent = allEntities.FirstOrDefault(e => e.TFN == inputEntity.BaseEntity?.TFN);
        while (parent is not null)
        {
            blockOffset += parent.BlockLength;
            structureCode = structureCode.AddInnerBlock(parent.ClassHeight, parent.BlockLength);
            parent = parent.BaseEntity is not null
                ? allEntities.FirstOrDefault(e => e.TFN == parent.BaseEntity.TFN)
                : null;
        }

        return outputEntity with
        {
            BlockStructureCode = structureCode.Bits,
            BlockOffset = blockOffset
        };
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
        if (!IsValidBlockLength(parsedEntity.BlockLength))
        {
            newDiagnostics.Add(Diagnostic.Create(DME05, location));
        }

        if (newDiagnostics.Count == 0) return parsedEntity;

        return parsedEntity with
        {
            Diagnostics = new EquatableArray<Diagnostic>(parsedEntity.Diagnostics.Concat(newDiagnostics)),
        };
    }

    private static bool IsValidFieldLength(int fieldLength)
    {
        const int minimum = 1;
        const int maximum = 1024;
        if (fieldLength < minimum) return false;
        if (fieldLength > maximum) return false;
        int comparand = 1;
        while (true)
        {
            if (comparand > fieldLength) return false;
            if (fieldLength == comparand) return true;
            comparand = comparand * 2;
        }
    }

    private static int GetFieldLengthNotUsed(TypeFullName tfn)
    {
        string typeName = tfn.Impl.FullName;
        switch (typeName)
        {
            case KnownType.SystemBoolean:
            case KnownType.SystemByte:
            case KnownType.SystemSByte:
                return 1;
            case KnownType.SystemInt16:
            case KnownType.SystemUInt16:
            case KnownType.SystemChar:
            case KnownType.SystemHalf:
                return 2;
            case KnownType.SystemInt32:
            case KnownType.SystemUInt32:
            case KnownType.SystemSingle:
            case KnownType.PairOfInt16:
                return 4;
            case KnownType.SystemInt64:
            case KnownType.SystemUInt64:
            case KnownType.SystemDouble:
            case KnownType.PairOfInt32:
                return 8;
            case KnownType.SystemInt128:
            case KnownType.SystemUInt128:
            case KnownType.SystemGuid:
            case KnownType.SystemDecimal:
            case KnownType.PairOfInt64:
            case KnownType.QuadOfInt32:
                return 16;
            default:
                return 0;
        }
    }

    private static int GetFieldLength(MemberKind kind, NativeType fieldType)
    {
        return kind switch
        {
            MemberKind.Entity or MemberKind.String or MemberKind.Binary => 64,
            MemberKind.Struct => fieldType switch
            {
                NativeType.Boolean
                    or NativeType.Byte
                    or NativeType.SByte => 1,
                NativeType.Int16
                    or NativeType.UInt16
                    or NativeType.Char
                    or NativeType.Half => 2,
                NativeType.Int32
                    or NativeType.UInt32
                    or NativeType.PairOfInt16
                    or NativeType.Single => 4,
                NativeType.Int64
                    or NativeType.UInt64
                    or NativeType.PairOfInt32
                    or NativeType.Double => 8,
                NativeType.Decimal
                    or NativeType.Int128
                    or NativeType.UInt128
                    or NativeType.PairOfInt64
                    or NativeType.QuadOfInt32
                    or NativeType.Guid => 16,
                NativeType.String
                    or NativeType.Binary => 64,
                _ => 0,
            },
            _ => 0,
        };
    }

    protected override ParsedMember OnCustomizeParsedMember(ParsedMember parsedMember, Location location)
    {
        // nothing to do yet
        return parsedMember;
    }

    private static Diagnostic? CheckMemberLayout(int blockLength, IEnumerable<OutputMember> members)
    {
        BitArray blockMap = new BitArray(blockLength);
        foreach (var member in members.OrderBy(m => m.Sequence))
        {
            if (member.FieldOffset < 0)
                return Diagnostic.Create(DME07, member.Location);

            if (member.FieldOffset + member.FieldLength > blockLength)
                return Diagnostic.Create(DME13, member.Location);

            if (member.FieldLength > 0 && (member.FieldOffset % member.FieldLength != 0))
                return Diagnostic.Create(DME13, member.Location);

            // check value bytes layout
            for (var i = 0; i < member.FieldLength; i++)
            {
                int offset = member.FieldOffset + i;
                if (blockMap.Get(offset))
                {
                    return Diagnostic.Create(DME13, member.Location);
                }

                // not assigned
                blockMap.Set(offset, true);
            }
        }
        return null;
    }

    protected override Phase1Entity OnCustomizePhase1Entity(Phase1Entity entity, Location location, IReadOnlyList<OutputMember> members)
    {
        List<Diagnostic> newDiagnostics = new();
        // calculate field offsets
        int flagBitsFieldLength = GetFieldLength(MemberKind.Struct, NativeType.UInt32);
        int lastFlagBitsInstance = -1;
        int lastFlagBitsPosition = 31;
        var memberMap = members.ToDictionary(m => m.Sequence);
        var builder = new BlockMapBuilder();
        foreach (var member in members.OrderBy(m => m.Sequence))
        {
            int fieldLength = GetFieldLength(member.Kind, member.MemberType.NativeType);
            if (!IsValidFieldLength(fieldLength))
            {
                newDiagnostics.Add(Diagnostic.Create(DME06, member.Location));
            }
            else
            {
                if (member.Kind == MemberKind.Struct)
                {
                    // allocate null bit for all structs to support nullability
                    lastFlagBitsPosition++;
                    if (lastFlagBitsPosition >= 32)
                    {
                        lastFlagBitsInstance++;
                        builder.AddField(
                            new InternalFieldDef($"_NullBitsField{lastFlagBitsInstance:D2}", 0, flagBitsFieldLength, lastFlagBitsInstance));
                        lastFlagBitsPosition = 0;
                    }
                    BitAddress nullAddress = new BitAddress(lastFlagBitsInstance, lastFlagBitsPosition, 0, 0);
                    builder.AddField(
                        new ExternalFieldDef(member.Name, 0, fieldLength, member.Sequence, nullAddress));
                }
                else
                {
                    builder.AddField(
                        new ExternalFieldDef(member.Name, 0, fieldLength, member.Sequence, null));
                }
            }
        }
        BlockMap blockMap = builder.Build();
        Dictionary<int, InternalFieldDef> internalFieldDefs = new Dictionary<int, InternalFieldDef>();
        foreach (FieldDef fd in blockMap.Fields.Array)
        {
            switch (fd)
            {
                case InternalFieldDef ifd:
                    internalFieldDefs[ifd.Instance] = ifd;
                    break;
                case ExternalFieldDef efd:
                    BitAddress? nullAddr = efd.NullAddress;
                    if (nullAddr is not null)
                    {
                        InternalFieldDef ifd = internalFieldDefs[nullAddr.Instance];
                        memberMap[efd.Sequence] = memberMap[efd.Sequence] with
                        {
                            FieldOffset = fd.Offset,
                            FieldLength = fd.Length,
                            NullAddress = nullAddr with { FieldOffset = ifd.Offset, FieldLength = ifd.Length },
                        };
                    }
                    else
                    {
                        memberMap[efd.Sequence] = memberMap[efd.Sequence] with
                        {
                            FieldOffset = fd.Offset,
                            FieldLength = fd.Length,
                        };
                    }
                    break;
            }
        }
        int blockLength = blockMap.BlockSize;
        Phase1Entity result = entity with
        {
            BlockLength = blockLength,
            Members = new EquatableArray<OutputMember>(memberMap.Values.OrderBy(m => m.Sequence)),
        };

        // check for layout issues
        var newDiagnostic = CheckMemberLayout(result.BlockLength, result.Members);
        if (newDiagnostic is not null)
        {
            newDiagnostics.Add(newDiagnostic);
        }

        if (newDiagnostics.Count == 0) return result;

        return result with
        {
            Diagnostics = new EquatableArray<Diagnostic>(entity.Diagnostics.Concat(newDiagnostics)),
        };
    }
}
