using DTOMaker.Models;
using System;

namespace Testing.ModelsPolymorphic;

[Entity(1)] public interface INumberBase : IEntityBase { }
[Entity(2)] public interface IFloatNumber : INumberBase { [Member(1)] Double Value { get; set; } }
[Entity(4)] public interface IWholeNumber : INumberBase { [Member(1)] Int64 Value { get; set; } }

