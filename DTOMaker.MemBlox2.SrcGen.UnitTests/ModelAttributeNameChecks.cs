using Shouldly;
using Xunit;

namespace DTOMaker.MemBlox2.SrcGen.UnitTests;

public class ModelAttributeNameChecks
{
    [Fact] public void EntityAttributeName() => SourceGeneratorBase.EntityAttribute.ShouldBe(nameof(DTOMaker.Models.EntityAttribute));
    [Fact] public void MemberAttributeName() => SourceGeneratorBase.MemberAttribute.ShouldBe(nameof(DTOMaker.Models.MemberAttribute));
    [Fact] public void ObsoleteAttributeName() => SourceGeneratorBase.ObsoleteAttribute.ShouldBe(nameof(System.ObsoleteAttribute));
    [Fact] public void EndianAttributeName() => SourceGeneratorBase.EndianAttribute.ShouldBe(nameof(DTOMaker.Models.EndianAttribute));
    [Fact] public void NameAttributeName() => SourceGeneratorBase.NameAttribute.ShouldBe(nameof(DTOMaker.Models.NameAttribute));

    [Fact] public void CheckClassModifierValues()
    {
        ((int)ClassModifier.Open).ShouldBe(0);
        ((int)ClassModifier.Abstract).ShouldBe(1);
        ((int)ClassModifier.Sealed).ShouldBe(2);
    }

}

