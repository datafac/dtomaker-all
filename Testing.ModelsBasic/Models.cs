using DTOMaker.Models;
using MemoryPack;
using System;

namespace Testing.ModelsBasic;

[Entity(1, "8595122f-6509-4801-bd23-0c1e1c90b321", 0)]
public interface INothing : IEntityBase
{
}

[Entity(2, "c1fd462c-1a99-41e1-92a0-23f9a4db2d66", 64)]
public interface ISimple : IEntityBase
{
    [Member(1)] Int64 Field1 { get; set; }
    [Member(2)] Int64? Field2 { get; set; }
    [Member(3)] String? Field3 { get; set; } // todo 32 bytes
}

[Entity(3, "7a6cc17f-c3a4-4d3a-aff8-1cbff07a483f", 1024)]
public interface ILarge : IEntityBase
{
    [Member(1)] String Field1 { get; set; } // todo 256 bytes
    [Member(2)] String Field2 { get; set; } // todo 256 bytes
    [Member(3)] String Field3 { get; set; } // todo 256 bytes
    [Member(4)] String Field4 { get; set; } // todo 256 bytes
}
