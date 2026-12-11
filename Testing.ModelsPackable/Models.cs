using DataFac.Memory;
using DTOMaker.Models;
using DTOMaker.Runtime;
using DTOMaker.Runtime.NetStrux;
using System;

namespace Testing.ModelsPackable;

[Entity(1)]
public interface IDocument : IEntityBase
{
    [Member(1)] string Name { get; set; }
    [Member(2)] Packable<string> StringContent { get; set; }
    [Member(3)] Packable<Octets> BinaryContent { get; set; }
}
