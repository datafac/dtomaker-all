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
    protected readonly struct EntityRegistration
    {
        public readonly int EntityId;
        public readonly Type IntfType;
        public readonly Type ImplType;
        public readonly int BlockSize;
        public EntityRegistration(int entityId, Type intfType, Type implType, int blockSize)
        {
            EntityId = entityId;
            IntfType = intfType;
            ImplType = implType;
            BlockSize = blockSize;
        }
    }

    private readonly static ConcurrentDictionary<Type, SpanReaderWriterBase> _codecsByIntfType = new ConcurrentDictionary<Type, SpanReaderWriterBase>();
    public static SpanReaderWriterBase? FindEntityCodec<T>()
    {
        return _codecsByIntfType.TryGetValue(typeof(T), out var codec) ? codec : null;
    }

    private readonly static ConcurrentDictionary<Guid, EntityRegistration> _implTypeByExternalEId = new ConcurrentDictionary<Guid, EntityRegistration>();
    private readonly static ConcurrentDictionary<int, EntityRegistration> _implTypeByInternalEId = new ConcurrentDictionary<int, EntityRegistration>();
    private readonly static ConcurrentDictionary<Type, EntityRegistration> _implTypeByIntfType = new ConcurrentDictionary<Type, EntityRegistration>();
    protected static int GetRegisteredBlockSize<TIntf>()
        where TIntf : class, IEntityBase
    {
        var key = typeof(TIntf);
        bool registered = _implTypeByIntfType.TryGetValue(key, out var registration);
        if (registered)
        {
            return registration.BlockSize;
        }
        else
        {
            return 0;
        }
    }

    protected static string? RegisterEntity<TIntf, TImpl>(int entityId)
        where TIntf : class, IEntityBase
        where TImpl : TIntf, IBinarySerializable<TImpl>
    {
        // check [Entity] attribute
        int internalEntityId = 0;
        Guid externalEntityId = Guid.Empty;
        int blockSize = 0;
        bool hasEntityAttribute = false;
        foreach (var customAttr in typeof(TIntf).GetCustomAttributesData())
        {
            if (customAttr.AttributeType.FullName == "DTOMaker.Models.EntityAttribute")
            {
                hasEntityAttribute = true;
                string step = "processing EntityAttribute";
                try
                {
                    // check entity id
                    {
                        step = "parsing internal entity id";
                        var ctorArg0 = customAttr.ConstructorArguments[0];
                        if (ctorArg0.Value is int customAttrEntityId)
                        {
                            internalEntityId = customAttrEntityId;
                        }
                        if (internalEntityId != entityId)
                        {
                            return $"Cannot register '{typeof(TImpl).FullName}' - internal entity id ({entityId}) does not match entity id ({internalEntityId}) on interface '{typeof(TIntf).FullName}'";
                        }
                    }

                    // check EEId
                    {
                        step = "parsing external entity GUID";
                        var ctorArg1 = customAttr.ConstructorArguments[1];
                        string? eeidText = ctorArg1.Value as string;
                        externalEntityId = Guid.TryParse(eeidText, out var eeid) ? eeid : Guid.Empty;
                    }

                    // check block size
                    {
                        step = "checking entity block size";
                        var ctorArg2 = customAttr.ConstructorArguments[2];
                        if (ctorArg2.Value is int customBlockSize)
                        {
                            blockSize = customBlockSize;
                        }
                        if (!FieldMap.IsValidBlockSize(blockSize))
                        {
                            return $"Cannot register '{typeof(TImpl).FullName}' - invalid block size: {blockSize}";
                        }
                    }
                }
                catch (Exception ex)
                {
                    return $"Cannot register '{typeof(TImpl).FullName}' - unexpected exception while {step}: '{ex.Message}'";
                }
            }
        }
        if (!hasEntityAttribute)
        {
            return $"Cannot register '{typeof(TImpl).FullName}' - [EntityAttribute] not found on interface '{typeof(TIntf).FullName}'";
        }
        if (externalEntityId == Guid.Empty)
        {
            return $"Cannot register '{typeof(TImpl).FullName}' - external entity id not found on interface '{typeof(TIntf).FullName}'";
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
        var registration = new EntityRegistration(entityId, typeof(TIntf), typeof(TImpl), blockSize);
        {
            var key = typeof(TIntf);
            bool registered = _implTypeByIntfType.TryAdd(key, registration);
            if (!registered)
            {
                var existing = _implTypeByIntfType[key];
                return $"Cannot register '{typeof(TImpl).FullName}' for interface '{typeof(TIntf).FullName}' due to an existing registration: '{existing.ImplType.FullName}'";
            }
        }

        // regsiter internal entity id
        {
            int key = entityId;
            bool registered = _implTypeByInternalEId.TryAdd(key, registration);
            if (!registered)
            {
                var existing = _implTypeByInternalEId[key];
                return $"Cannot register '{typeof(TImpl).FullName}' for internal entity id ({key}) due to an existing registration: '{existing.ImplType.FullName}'";
            }
        }

        // regsiter external entity id
        {
            Guid key = externalEntityId;
            bool registered = _implTypeByExternalEId.TryAdd(key, registration);
            if (!registered)
            {
                var existing = _implTypeByExternalEId[key];
                return $"Cannot register '{typeof(TImpl).FullName}' for external entity id ({key:D}) due to an existing registration: '{existing.ImplType.FullName}'";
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
