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
    [Member(2)] PackableString StringContent { get; set; }
    [Member(3)] PackableOctets BinaryContent { get; set; }
}

//[Entity(2)]
//public interface IDocumentPair : IEntityBase
//{
//    [Member(1)] Packable<IDocument> Document1 { get; set; }
//    [Member(2)] Packable<IDocument> Document2 { get; set; }
//}
