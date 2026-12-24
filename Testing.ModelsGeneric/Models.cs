using DataFac.Storage;
using DTOMaker.Models;
using DTOMaker.Runtime;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Testing.ModelsGeneric;

[Entity(7, "b1ca60c0-3eb1-42d4-96d6-cdcb3461064e", 0)]
public interface ICoupleBase : IEntityBase
{
}

[Entity(8, "ffa5e12d-ac78-4eab-bfb7-dfdf33f0aae4", 64)]
public interface ICouple<T1, T2> : ICoupleBase
{
    [Member(1)] T1 Item1 { get; set; }
    [Member(2)] T2 Item2 { get; set; }
}

[Entity(9, "a88982ff-d139-4e7f-b49d-45c43be26789", 0)]
public interface IMyCoupleA : ICouple<int, string>
{
}

[Entity(10, "25326b48-cfd3-4119-b55d-65127b3c444e", 64)]
public interface IMyCoupleB : IEntityBase
{
    [Member(1)] IPackable<ICouple<int, string>> Pair { get; set; }
}

[Entity(15, "e370f741-d124-49d7-9cb4-4c1aee6eb9f7", 0)]
public interface IBinaryTreeBase : IEntityBase
{
}

[Entity(16, "0f03950d-8e99-449f-a85e-5fc48d47e9e0", 256)]
public interface IBinaryTree256<TKey, TValue> : IBinaryTreeBase
{
    int Count { get; set; }
    byte Depth { get; set; }
    TKey Key { get; set; }
    TValue Value { get; set; }
    IPackable<IBinaryTree256<TKey, TValue>> Left { get; set; }
    IPackable<IBinaryTree256<TKey, TValue>> Right { get; set; }
}

[Entity(17, "4a73287a-a3d8-4d3e-9cb3-ecb33ff2e1f2", 0)]
public interface IMyBinaryTree : IBinaryTree256<int, string>
{
}

public static class BinaryTreeExtensions
{
    public static async ValueTask<(bool found, TValue? value)> Get<TKey, TValue>(this IBinaryTree256<TKey, TValue>? tree, TKey key, IBlobStore blobStore, CancellationToken cancellation)
        where TKey : notnull, IComparable<TKey>
    {
        if (tree is null) return (false, default);
        int comparison = tree.Key.CompareTo(key);
        if (comparison == 0) return (true, tree.Value);
        if ((comparison > 0))
        {
            // go left
            var lTree = tree.Left;
            if (!lTree.HasValue && lTree.IsPacked)
            {
                lTree = await lTree.Unpack(blobStore, cancellation);
            }
            if (lTree.HasValue)
            {
                return await lTree.Value.Get(key, blobStore, cancellation);
            }
        }
        else
        {
            // go right
            var rTree = tree.Right;
            if (!rTree.HasValue && rTree.IsPacked)
            {
                rTree = await rTree.Unpack(blobStore, cancellation);
            }
            if (rTree.HasValue)
            {
                return await rTree.Value.Get(key, blobStore, cancellation);
            }
        }
        return (false, default);
    }
}

[Entity(18, "3046ec70-84a7-4eb9-91e2-a9d5d69bb1f8", 8)]
public interface IVectorNode<T> : IEntityBase
{
    [Member(1)] int Count { get; set; }
}

[Entity(19, "ed5c1b5b-08ad-40da-8f20-0e98d2300b82", 512)]
public interface IVectorTree7<T> : IVectorNode<T>
{
    [Member(1)] int Tree0Count { get; set; }
    [Member(2)] IPackable<IVectorNode<T>> Tree0 { get; set; }
    [Member(3)] int Tree1Count { get; set; }
    [Member(4)] IPackable<IVectorNode<T>> Tree1 { get; set; }
    [Member(5)] int Tree2Count { get; set; }
    [Member(6)] IPackable<IVectorNode<T>> Tree2 { get; set; }
    [Member(7)] int Tree3Count { get; set; }
    [Member(8)] IPackable<IVectorNode<T>> Tree3 { get; set; }
    [Member(9)] int Tree4Count { get; set; }
    [Member(10)] IPackable<IVectorNode<T>> Tree4 { get; set; }
    [Member(11)] int Tree5Count { get; set; }
    [Member(12)] IPackable<IVectorNode<T>> Tree5 { get; set; }
    [Member(13)] int Tree6Count { get; set; }
    [Member(14)] IPackable<IVectorNode<T>> Tree6 { get; set; }
}

[Entity(20, "e71bb4f3-a09a-4167-b66d-5101263d6898", 256)]
public interface IVector16x16<T> : IVectorNode<T>
{
    [Member(1)] T Item0 { get; set; }
    [Member(2)] T Item1 { get; set; }
    [Member(3)] T Item2 { get; set; }
    [Member(4)] T Item3 { get; set; }
    [Member(5)] T Item4 { get; set; }
    [Member(6)] T Item5 { get; set; }
    [Member(7)] T Item6 { get; set; }
    [Member(8)] T Item7 { get; set; }
    [Member(9)] T Item8 { get; set; }
    [Member(10)] T Item9 { get; set; }
    [Member(11)] T ItemA { get; set; }
    [Member(12)] T ItemB { get; set; }
    [Member(13)] T ItemC { get; set; }
    [Member(14)] T ItemD { get; set; }
    [Member(15)] T ItemE { get; set; }
    [Member(16)] T ItemF { get; set; }
}

[Entity(21, "2d499109-6e6e-4ad5-8b61-f8373dfcefb2", 1024)]
public interface IVector16x64<T> : IVectorNode<T>
{
    [Member(1)] T Item0 { get; set; }
    [Member(2)] T Item1 { get; set; }
    [Member(3)] T Item2 { get; set; }
    [Member(4)] T Item3 { get; set; }
    [Member(5)] T Item4 { get; set; }
    [Member(6)] T Item5 { get; set; }
    [Member(7)] T Item6 { get; set; }
    [Member(8)] T Item7 { get; set; }
    [Member(9)] T Item8 { get; set; }
    [Member(10)] T Item9 { get; set; }
    [Member(11)] T ItemA { get; set; }
    [Member(12)] T ItemB { get; set; }
    [Member(13)] T ItemC { get; set; }
    [Member(14)] T ItemD { get; set; }
    [Member(15)] T ItemE { get; set; }
    [Member(16)] T ItemF { get; set; }
}

////[Struct]
//public readonly struct Pair<T1,T2>
//{
//    [Member(1)] T1 Item1 { get; }
//    [Member(2)] T2 Item2 { get; }
//    public Pair(T1 item1, T2 item2)
//    {
//        Item1 = item1;
//        Item2 = item2;
//    }
//}

//[Entity(13)]
//public interface IMyVector : IVector8<Pair<int, string>>
//{
//}
