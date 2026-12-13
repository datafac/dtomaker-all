using DTOMaker.Models;
using DTOMaker.Runtime;
using System;

namespace Testing.ModelsPackable;

[Entity(1)]
public interface IPackedString : IEntityBase
{
    [Member(1)] PackableString StringContent { get; set; }
}

[Entity(2)]
public interface IPackedOctets : IEntityBase
{
    [Member(1)] PackableOctets BinaryContent { get; set; }
}

[Entity(3)]
public interface IPackedEntity : IEntityBase
{
    [Member(1)] Packable<IEntityBase> Entity { get; set; }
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
