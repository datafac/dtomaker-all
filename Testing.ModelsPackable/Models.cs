using DataFac.Memory;
using DTOMaker.Models;
using DTOMaker.Runtime;
using System;

namespace Testing.ModelsPackable;

[Entity("8b67ea6d-679c-4f4f-836a-747beb7e77d1", 64)]
public interface IExternalString : IEntityBase
{
    [Member(1)] PackedString StringContent { get; set; }
}

[Entity("da7d9ed3-a3c8-461b-90c8-dbc9dacd57b6", 64)]
public interface IExternalBinary : IEntityBase
{
    [Member(1)] IPackable<Octets> BinaryContent { get; set; }
}

[Entity("a72e301d-10f3-4560-b2fc-413a8c1059fb", 64)]
public interface ISimple : IEntityBase
{
    [Member(1)] Int64 Field1 { get; set; }
    [Member(2)] Int64? Field2 { get; set; }
    [Member(3)] String? Field3 { get; set; } // todo 32 bytes
}

[Entity("ffac88d9-3a07-42a5-bc7e-96e3c7de5eeb", 64)]
public interface IExternalEntity : IEntityBase
{
    [Member(1)] IPackable<ISimple> Entity { get; set; }
}

//[Entity("a2169272-0244-4bff-8ccb-a58299ae812a")]
//public interface IBinaryTreeBase : IEntityBase
//{
//}

//[Entity("936460b1-5117-4a07-8f51-c7249227281b")]
//public interface IBinaryTree<TKey, TValue> : IEntityBase where TKey : IComparable<TKey>
//{
//    [Member(1)] int Count { get; set; }
//    [Member(2)] byte Depth { get; set; }
//    [Member(3)] TKey Key { get; set; }
//    [Member(4)] TValue Value { get; set; }
//    [Member(5)] Packable<IBinaryTree<TKey, TValue>> Left { get; set; }
//    [Member(6)] Packable<IBinaryTree<TKey, TValue>> Right { get; set; }
//}

//[Entity("86e5c8dd-b456-45fa-b6e2-09ba0b055856")]
//public interface IMySourceCodeTree : IBinaryTree<int, PackableString>
//{
//}
