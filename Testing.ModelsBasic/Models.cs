using DTOMaker.Models;
using MemoryPack;
using System;

namespace Testing.ModelsBasic;

[Entity(1)]
public interface INothing : IEntityBase
{
}

[Entity(2)]
public interface ISimple : IEntityBase
{
    [Member(1)] Int64 Field1 { get; set; }
    [Member(2)] Int64? Field2 { get; set; }
    [Member(3)] String? Field3 { get; set; } // todo 32 bytes
}

[Entity(3)]
public interface ILarge : IEntityBase
{
    [Member(1)] String Field1 { get; set; } // todo 256 bytes
    [Member(2)] String Field2 { get; set; } // todo 256 bytes
    [Member(3)] String Field3 { get; set; } // todo 256 bytes
    [Member(4)] String Field4 { get; set; } // todo 256 bytes
}
