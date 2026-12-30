using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DTOMaker.MemBlox2.SrcGen;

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

}
