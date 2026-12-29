using DTOMaker.Models;
using System;

namespace Testing.ModelsSharedA;

[Entity("3b7d9a75-b187-4bd1-8895-d83d684a0783", 0)] public interface IVariant : IEntityBase { }
[Entity("a6c51bfa-8b51-491a-9b8a-a11e092e3431", 0)] public interface IVarNull : IVariant { }
[Entity("bffde9ff-41f2-4813-a5b1-849d918e9631", 1)] public interface IVarBool : IVariant { [Member(1)] Boolean Value { get; set; } }
