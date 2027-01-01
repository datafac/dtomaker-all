using DTOMaker.Models;
using System;

namespace Testing.ModelsPolymorphic;

[Entity("ae3a863c-25e0-4f6f-8d1f-db5b52f2ec0c", 0, ClassModifier.Abstract)]
public interface INumberBase : IEntityBase
{
}

[Entity("9b7cfc0b-a7ad-4179-8d43-d321885ff84a", 8, ClassModifier.Sealed)]
public interface IFloatNumber : INumberBase
{
    [Member(1)] Double Value { get; set; }
}

[Entity("ae36fa62-5a62-4ed5-8a8b-b26a4601fdb5", 8, ClassModifier.Sealed)]
public interface IWholeNumber : INumberBase
{
    [Member(1)] Int64 Value { get; set; }
}
