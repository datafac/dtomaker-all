using DTOMaker.Models;
using System;

namespace Testing.ModelsPolymorphic;

[Entity(4)] public interface INumberBase : IEntityBase { }
[Entity(5)] public interface IFloatNumber : INumberBase { [Member(1)] Double Value { get; set; } }
[Entity(6)] public interface IWholeNumber : INumberBase { [Member(1)] Int64 Value { get; set; } }

