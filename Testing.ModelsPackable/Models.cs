using DataFac.Memory;
using DTOMaker.Models;
using DTOMaker.Runtime;
using System;

namespace Testing.ModelsPackable;

[Entity(11)]
public interface IPackedString : IEntityBase
{
    [Member(1)] IPackable2<String> StringContent { get; set; }
}

[Entity(12)]
public interface IPackedOctets : IEntityBase
{
    [Member(1)] IPackable2<Octets> BinaryContent { get; set; }
}

[Entity(14)]
public interface ISimple : IEntityBase
{
    [Member(1)] Int64 Field1 { get; set; }
    [Member(2)] Int64? Field2 { get; set; }
    [Member(3)] String? Field3 { get; set; } // todo 32 bytes
}

[Entity(13)]
public interface IPackedEntity : IEntityBase
{
    [Member(1)] IPackable2<ISimple> Entity { get; set; }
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
