using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;

namespace DTOMaker.SrcGen.Core
{
    //internal static class StringBuilderExtensions
    //{
    //    public static StringBuilder AppendLine(this StringBuilder sb, string value)
    //    {
    //        sb.Append(value);
    //        sb.Append('\n');
    //        return sb;
    //    }
    //}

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

        protected static Diagnostic? TryGetAttributeRequiredArgumentValueqqq<T>(AttributeData attrData, Location location, int index, Action<T> action)
        {
            object? input = attrData.ConstructorArguments[index].Value;
            if (input is T value)
            {
                action(value);
                return null;
            }

            //string inputAsStr = input is null ? "(null)" : $"'{input}' <{input.GetType().Name}>";

            return Diagnostic.Create(DiagnosticsEN.DME02, location);
        }

        protected static Diagnostic? TryGetAttributeOptionalArgumentValueqqq<T>(AttributeData attrData, Location location, int index, Action<T> action)
        {
            object? input = attrData.ConstructorArguments[index].Value;
            if (input is null) return null;
            if (input is T value)
            {
                action(value);
                return null;
            }

            string inputAsStr = input is null ? "(null)" : $"'{input}' <{input.GetType().Name}>";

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
            //string generatedNamespace = GetNamespace(intfDeclarationSyntax);
            int internalEId = 0;
            Guid externalEId = Guid.Empty;
            int keyOffset = 0;
            int blockOffset = 0;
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
                            ?? TryGetAttributeArgumentValue<int>(attributeData, location, 0, true, (x) => { internalEId = x; })
                            ?? TryGetAttributeArgumentValue<Guid>(attributeData, location, 1, false, (x) => { externalEId = x; }, (s) => Guid.TryParse(s, out var eeid) ? eeid : Guid.Empty);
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

            if (internalEId <= 0)
            {
                diagnostics.Add(Diagnostic.Create(DiagnosticsEN.DME03, location));
            }
            // todo? check external EId?

            var baseIntf = intfSymbol.Interfaces.FirstOrDefault();
            TypeFullName? baseTFN = baseIntf is not null ? new TypeFullName(baseIntf, srcGenParams.ImplSpaceSuffix) : null;
            var result = new ParsedEntity(location, new TypeFullName(intfSymbol, srcGenParams.ImplSpaceSuffix), internalEId, baseTFN, diagnostics)
            {
                KeyOffset = keyOffset,
                BlockOffset = blockOffset,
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
                BlockOffset = entity.BlockOffset,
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
                //var otherProperties = ImmutableDictionary<string, string?>.Empty.Add("OtherEntity", clashingEntity.TFN.FullName);
                //var usedIds = allEnts.Select(e => e.EntityId).ToImmutableHashSet();
                //var allIds = Enumerable.Range(1, allEnts.Max(e => e.EntityId) + 3).ToImmutableHashSet();
                //var freeIds = allIds.Except(usedIds).OrderBy(id => id).ToArray();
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

            // generate closed generic entities
            //IncrementalValuesProvider<Phase2Entity> phase2Entities = phase1Entities.Combine(phase1Entities.Where(e => e.TFN.IsGeneric && !e.TFN.IsClosed).Collect())
            //    .Select((pair, _) =>
            //    {
            //        var entity = pair.Left;
            //        var openGenericEntities = pair.Right;
            //        return new Phase2Entity()
            //        {
            //            TFN = entity.TFN,
            //            EntityId = entity.EntityId,
            //            ClassHeight = entity.ClassHeight,
            //            Members = entity.Members,
            //            BaseEntity = baseEntity,
            //            DerivedEntities = new EquatableArray<Phase1Entity>(derivedEntities.OrderBy(e => e.Intf.FullName))
            //            Diagnostics = entity.Diagnostics,    
            //        };
            //    });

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
                var sortedEntities = entities.OrderBy(e => e.EntityId).ToImmutableArray();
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
}
