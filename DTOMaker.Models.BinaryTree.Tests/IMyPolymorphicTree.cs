using DTOMaker.Models;
using DTOMaker.Models.BinaryTree;
using System;

namespace TestOrg.TestApp.Models
{
    [Entity("4c3f0116-e7ac-45de-9f25-4b9bf4547652")]
    public interface IVarSet : IEntityBase
    {
        [Member(1)][Name("set")] IVarSetNode? Root { get; set; }
    }

    [Entity("c088d84a-5ae4-4580-bfa9-1a9941517d2f")]
    public interface IVarSetNode : IEntityBase
    {
        [Member(1)][Name("N")] int Count { get; set; }
        [Member(2)][Name("D")] byte Depth { get; set; }
        [Member(3)][Name("key")] string Key { get; set; }
        [Member(4)][Name("val")] IVarBase Value { get; set; }
        [Member(5)][Name("L")] IVarSetNode? Left { get; set; }
        [Member(6)][Name("R")] IVarSetNode? Right { get; set; }
    }

    [Entity("5b0953ca-a41b-476a-b37a-82b6c55f0e29")]
    public interface IVarBase : IEntityBase
    {
    }

    [Entity("08dc8904-224f-44aa-b06e-65d6c214e32c")]
    public interface IVarBoolean : IVarBase
    {
        [Member(1)][Name("val")] Boolean Value { get; set; }
    }

    [Entity("cbec66c0-1a02-4397-af3e-f45aec4a58aa")]
    public interface IVarString : IVarBase
    {
        [Member(1)][Name("val")] String Value { get; set; }
    }

    [Entity("d55ba2c8-fa9b-4dfb-b14d-b484044c57d0")]
    public interface IVarInt64 : IVarBase
    {
        [Member(1)][Name("val")] Int64 Value { get; set; }
    }
}

namespace TestOrg.TestApp.Models.JsonSystemText
{
    public partial class VarSetNode : IBinaryTree<string, IVarBase, VarSetNode>
    {
        IVarBase IBinaryTree<string, IVarBase, VarSetNode>.Value
        {
            get => Value;
            set => Value = value is VarBase concrete
                    ? VarBase.CreateFrom(concrete)
                    : value is IVarBase contract
                        ? VarBase.CreateFrom(contract)
                        : throw new ArgumentException($"Unexpected argument: '{value}' [{value.GetType().Name}]", nameof(value));
        }
    }
}
namespace TestOrg.TestApp.Models.MemBlocks
{
    public partial class VarSetNode : IBinaryTree<string, IVarBase, VarSetNode>
    {
        IVarBase IBinaryTree<string, IVarBase, VarSetNode>.Value
        {
            get => Value;
            set => Value = value is VarBase concrete
                    ? VarBase.CreateRequired(concrete)
                    : value is IVarBase contract
                        ? VarBase.CreateRequired(contract)
                        : throw new ArgumentException($"Unexpected argument: '{value}' [{value.GetType().Name}]", nameof(value));
        }
    }
}

