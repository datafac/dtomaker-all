using DataFac.Memory;
using DTOMaker.Models;
using DTOMaker.Runtime;
using System;
using System.Collections.Concurrent;
using System.IO;
using System.Runtime.CompilerServices;

namespace DTOMaker.MemBlox2.Runtime;

public abstract class EntityBase : IEntityBase, IBinarySerializable, IEquatable<EntityBase>
{
    protected readonly struct IntfImplTypePair
    {
        public readonly int EntityId;
        public readonly Type IntfType;
        public readonly Type ImplType;
        public IntfImplTypePair(int entityId, Type intfType, Type implType)
        {
            EntityId = entityId;
            IntfType = intfType;
            ImplType = implType;
        }
    }

    private readonly static ConcurrentDictionary<Type, SpanReaderWriterBase> _codecsByIntfType = new ConcurrentDictionary<Type, SpanReaderWriterBase>();
    public static SpanReaderWriterBase? FindEntityCodec<T>()
    {
        return _codecsByIntfType.TryGetValue(typeof(T), out var codec) ? codec : null;
    }

    private readonly static ConcurrentDictionary<int, IntfImplTypePair> _implTypeByEntityId = new ConcurrentDictionary<int, IntfImplTypePair>();
    private readonly static ConcurrentDictionary<Type, IntfImplTypePair> _implTypeByIntfType = new ConcurrentDictionary<Type, IntfImplTypePair>();
    protected static string? RegisterEntity<TIntf, TImpl>(int entityId)
        where TIntf : class, IEntityBase
        where TImpl : TIntf, IBinarySerializable<TImpl>
    {
        // check [Entity] attribute
        bool hasEntityAttribute = false;
        foreach (var customAttr in typeof(TIntf).GetCustomAttributesData())
        {
            if (customAttr.AttributeType.FullName == "DTOMaker.Models.EntityAttribute")
            {
                hasEntityAttribute = true;
                try
                {
                    var customAttrArg0 = customAttr.ConstructorArguments[0];
                    int customAttrEntityId = (int)customAttrArg0.Value;
                    if (customAttrEntityId != entityId)
                    {
                        return $"Cannot register '{typeof(TImpl).FullName}' - internal entity id ({entityId}) does not match entity id ({customAttrEntityId}) on interface '{typeof(TIntf).FullName}'";
                    }
                }
                catch (Exception ex)
                {
                    return $"Cannot register '{typeof(TImpl).FullName}' - unexpected exception while processing EntityAttribute: '{ex.Message}'";
                }
            }
        }
        if (!hasEntityAttribute)
        {
            return $"Cannot register '{typeof(TImpl).FullName}' - [EntityAttribute] not found on interface '{typeof(TIntf).FullName}'";
        }

        // register serialization codec
        {
            SpanReaderWriter<IPackable<TIntf>> codec = SpanReaderWriter_PackableEntity<TIntf, TImpl>.Instance;
            var key = typeof(IPackable<TIntf>);
            if (!_codecsByIntfType.TryAdd(key, codec))
            {
                return $"Cannot register codec 'SpanReaderWriter_PackableEntity<{typeof(TIntf).FullName}, {typeof(TImpl).FullName}>'";
            }
        }

        // register interface
        var registration = new IntfImplTypePair(entityId, typeof(TIntf), typeof(TImpl));
        {
            var key = typeof(TIntf);
            bool registered = _implTypeByIntfType.TryAdd(key, registration);
            if (!registered)
            {
                var existing = _implTypeByIntfType[key];
                return $"Cannot register '{typeof(TImpl).FullName}' for interface '{typeof(TIntf).FullName}' due to an existing registration: '{existing.ImplType.FullName}'";
            }
        }

        // regsiter entity id
        {
            var key = entityId;
            bool registered = _implTypeByEntityId.TryAdd(key, registration);
            if (!registered)
            {
                var existing = _implTypeByEntityId[key];
                return $"Cannot register '{typeof(TImpl).FullName}' for entity id ({entityId}) due to an existing registration: '{existing.ImplType.FullName}'";
            }
        }

        return null;
    }

    [MethodImpl(MethodImplOptions.NoInlining)] private static void ThrowIsFrozenException(string? methodName) => throw new InvalidOperationException($"Cannot set {methodName} when frozen.");
    [MethodImpl(MethodImplOptions.NoInlining)] private static void ThrowIsNotFrozenException(string? methodName) => throw new InvalidOperationException($"Cannot call {methodName} when not frozen.");
    [MethodImpl(MethodImplOptions.NoInlining)] protected static void ThrowInvalidDataException(Type type, string message) => throw new InvalidDataException($"{type}: {message}");

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected void ThrowIfFrozen([CallerMemberName] string? methodName = null)
    {
        if (_frozen) ThrowIsFrozenException(methodName);
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected void ThrowIfNotFrozen([CallerMemberName] string? methodName = null)
    {
        if (!_frozen) ThrowIsNotFrozenException(methodName);
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected T IfNotFrozen<T>(in T value, [CallerMemberName] string? methodName = null)
    {
        if (_frozen) ThrowIsFrozenException(methodName);
        return value;
    }

    private volatile bool _frozen;
    public bool IsFrozen() => _frozen;
    protected virtual void OnFreeze() { }
    public void Freeze()
    {
        if (_frozen) return;
        OnFreeze();
        _frozen = true;
    }

    protected abstract IEntityBase OnShallowCopy();
    public IEntityBase ShallowCopy() => OnShallowCopy();

    //private Memory<byte> _memory = new byte[BlockLength];
    private readonly int _entityId;
    public static readonly int BlockOffset = 0;
    public static readonly int BlockLength = 4;
    public static readonly int TotalLength = BlockOffset + BlockLength;

    protected readonly struct Header
    {
        public readonly int EntityId;
        public Header(int entityId)
        {
            EntityId = entityId;
        }
    }

    protected static Header GetHeader(ReadOnlySpan<byte> source)
    {
        var header = source.Slice(BlockOffset, BlockLength);
        int entityId = Codec_Int32_LE.ReadFromSpan(header);
        return new Header(entityId);
    }

    public int GetEntityId() => _entityId;
    protected EntityBase(int entityId) => _entityId = entityId;
    protected EntityBase(int entityId, ReadOnlySpan<byte> _) => _entityId = entityId;
    protected EntityBase(EntityBase source) => _entityId = source.GetEntityId();

    /// <summary>
    /// When implemented in a derived class, serializes the entity's data into a byte array.
    /// </summary>
    /// <returns></returns>
    protected virtual void OnSerialize(Span<byte> target)
    {
        Codec_Int32_LE.WriteToSpan(target.Slice(BlockOffset, BlockLength), _entityId);
    }
    protected abstract ReadOnlyMemory<byte> OnOuterSerialize();
    public ReadOnlyMemory<byte> Serialize() => OnOuterSerialize();

    /// <summary>
    /// Determines whether the this entity is equal to another entity of the same type.
    /// </summary>
    public bool Equals(EntityBase? other) => true;
    /// <summary>
    /// Determines whether the this entity is equal to another entity of the same type.
    /// </summary>
    public override bool Equals(object? obj) => obj is EntityBase;
    /// <summary>
    /// The hash function for the current entity.
    /// </summary>
    public override int GetHashCode() => HashCode.Combine<Type>(typeof(EntityBase));
}
