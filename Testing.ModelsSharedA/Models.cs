using DTOMaker.Models;
using System;

namespace Testing.ModelsSharedA;

[Entity("3b7d9a75-b187-4bd1-8895-d83d684a0783", 0)] public interface IVariant : IEntityBase { }
[Entity("a6c51bfa-8b51-491a-9b8a-a11e092e3431", 0)] public interface IVarNull : IVariant { }
[Entity("bffde9ff-41f2-4813-a5b1-849d918e9631", 1)] public interface IVarBool : IVariant { [Member(1)] Boolean Value { get; set; } }
[Entity("b73f889b-728f-4d57-a548-9e1d8849edff", 0)] public interface IVarNumber : IVariant { }
//[Entity("434a72c2-c5d6-4b36-9fae-74d1da218201", 2)] public interface IVarSInt16 : IVarNumber { [Member(1)] Int16 Value { get; set; } }
//[Entity("2e0e3cba-7a78-4873-aa4e-78a8946000fb", 4)] public interface IVarSInt32 : IVarNumber { [Member(1)] Int32 Value { get; set; } }
[Entity("da86efd9-f5b5-4a62-a918-22c002ba7cdb", 8)] public interface IVarSInt64 : IVarNumber { [Member(1)] Int64 Value { get; set; } }
//[Entity("6bcd6bfd-5eca-4142-90dd-e14163c1575c", 2)] public interface IVarReal16 : IVarNumber { [Member(1)] Half Value { get; set; } }
//[Entity("e41cf3c8-3c33-4529-8624-937dc398fb0c", 4)] public interface IVarReal32 : IVarNumber { [Member(1)] Single Value { get; set; } }
[Entity("b14badc0-eb6b-489d-b1d9-96faf3c32199", 8)] public interface IVarReal64 : IVarNumber { [Member(1)] Double Value { get; set; } }

[Entity("9d3a1344-9624-494d-afb4-9f08e77f32ff", 0)] public interface IVarString : IVariant { }
//[Entity("be2f2a56-5de8-446f-906f-48f1378044dd", 16)] public interface IVarStr016 : IVarString { [Member(1)] String Value { get; set; } } // todo member size
//[Entity("9b2d78fe-bf52-4f69-bf81-b7775d62e9df", 32)] public interface IVarStr032 : IVarString { [Member(1)] String Value { get; set; } } // todo member size
//[Entity("47eda902-6e9c-4e98-bedf-25bae22660fa", 64)] public interface IVarStr064 : IVarString { [Member(1)] String Value { get; set; } } // todo member size
//[Entity("1e89b5fb-bd86-4c76-9f6d-e4ef8f44bcd9",128)] public interface IVarStr128 : IVarString { [Member(1)] String Value { get; set; } } // todo member size
[Entity("9ddcb7e2-8b78-4f0c-89be-353bfa3dfac8",256)] public interface IVarStr256 : IVarString { [Member(1)] String Value { get; set; } } // todo member size
