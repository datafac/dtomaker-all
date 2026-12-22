using DataFac.Memory;
using DTOMaker.Models;
using DTOMaker.Runtime;
using System;

namespace Testing.ModelsPackable;

[Entity(11, "8b67ea6d-679c-4f4f-836a-747beb7e77d1", 64)]
public interface IPackedString : IEntityBase
{
    [Member(1)] IPackable<String> StringContent { get; set; }
}

[Entity(12, "da7d9ed3-a3c8-461b-90c8-dbc9dacd57b6", 64)]
public interface IPackedOctets : IEntityBase
{
    [Member(1)] IPackable<Octets> BinaryContent { get; set; }
}

[Entity(14, "a72e301d-10f3-4560-b2fc-413a8c1059fb", 64)]
public interface ISimple : IEntityBase
{
    [Member(1)] Int64 Field1 { get; set; }
    [Member(2)] Int64? Field2 { get; set; }
    [Member(3)] String? Field3 { get; set; } // todo 32 bytes
}

[Entity(13, "ffac88d9-3a07-42a5-bc7e-96e3c7de5eeb", 64)]
public interface IPackedEntity : IEntityBase
{
    [Member(1)] IPackable<ISimple> Entity { get; set; }
}

//[Entity(3)]
//public interface IBinaryTreeBase : IEntityBase
//{
//}

//[Entity(4)]
//public interface IBinaryTree<TKey, TValue> : IEntityBase where TKey : IComparable<TKey>
//{
//    [Member(1)] int Count { get; set; }
//    [Member(2)] byte Depth { get; set; }
//    [Member(3)] TKey Key { get; set; }
//    [Member(4)] TValue Value { get; set; }
//    [Member(5)] Packable<IBinaryTree<TKey, TValue>> Left { get; set; }
//    [Member(6)] Packable<IBinaryTree<TKey, TValue>> Right { get; set; }
//}

//[Entity(5)]
//public interface IMySourceCodeTree : IBinaryTree<int, PackableString>
//{
//}
