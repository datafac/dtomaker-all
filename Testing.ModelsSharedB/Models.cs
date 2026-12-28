using DTOMaker.Models;
using DTOMaker.Runtime;
using System;
using Testing.ModelsSharedA;

namespace Testing.ModelsSharedB;

[Entity("c8248c11-4dbc-4e92-910e-6bf97fb75bb7", 128)]
public interface INamedValue : IEntityBase
{
    [Member(1)] String Name { get; set; } // todo size 64
    [Member(2)] IPackable<IVariant> Value { get; set; }
}
