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
        public readonly bool HasValue;
        public readonly Guid ExtEntId;
        public readonly Type IntfType;
        public readonly Type ImplType;
        public readonly int BlockSize;
        private readonly Func<EntityBase>? CreateFn;
        public EntityRegistration(Guid entityId, Type intfType, Type implType, int blockSize, Func<EntityBase>? createFn)
        {
            HasValue = true;
            ExtEntId = entityId;
            IntfType = intfType;
            ImplType = implType;
            BlockSize = blockSize;
            CreateFn = createFn;
        }

        public EntityBase? CreateNew()
        {
            return CreateFn is null ? null : CreateFn();
        }
    }

    private readonly static ConcurrentDictionary<Type, SpanReaderWriterBase> _codecsByIntfType = new ConcurrentDictionary<Type, SpanReaderWriterBase>();
    public static SpanReaderWriterBase? FindEntityCodec<T>()
    {
        return _codecsByIntfType.TryGetValue(typeof(T), out var codec) ? codec : null;
    }

    private readonly static ConcurrentDictionary<Guid, EntityRegistration> _regByEntityId = new ConcurrentDictionary<Guid, EntityRegistration>();
    private readonly static ConcurrentDictionary<Type, EntityRegistration> _regByIntfType = new ConcurrentDictionary<Type, EntityRegistration>();
    protected static EntityRegistration GetRegisteredEntity(Guid entityId)
    {
        var key = entityId;
        bool registered = _regByEntityId.TryGetValue(key, out var registration);
        if (registered)
        {
            return registration;
        }
        else
        {
            return default;
        }
    }
    protected static EntityRegistration GetRegisteredEntity<TIntf>()
        where TIntf : class, IEntityBase
    {
        bool registered = _regByIntfType.TryGetValue(typeof(TIntf), out var registration);
        if (registered)
        {
            return registration;
        }
        else
        {
            return default;
        }
    }

    // todo remove
    protected static int GetRegisteredBlockSize<TIntf>()
        where TIntf : class, IEntityBase
    {
        var key = typeof(TIntf);
        bool registered = _regByIntfType.TryGetValue(key, out var registration);
        if (registered)
        {
            return registration.BlockSize;
        }
        else
        {
            return 0;
        }
    }

    private static string? RegisterAnyEntity<TIntf, TImpl>(Func<EntityBase>? createFn)
        where TIntf : class, IEntityBase
        where TImpl : EntityBase, TIntf, IBinarySerializable<TImpl>, IEquatable<TImpl>
    {
        // check [Entity] attribute
        Guid intfExtEntId = Guid.Empty;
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
                        step = "checking entity id";
                        var ctorArg1 = customAttr.ConstructorArguments[0];
                        string? eeidText = ctorArg1.Value as string;
                        if (Guid.TryParse(eeidText, out var eeid) && eeid != Guid.Empty)
                        {
                            intfExtEntId = eeid;
                        }
                        else
                        {
                            return $"Cannot register '{typeof(TImpl).FullName}' - entity id '{eeidText}' found on interface '{typeof(TIntf).FullName}' is not a valid GUID";
                        }
                    }

                    // check block size
                    {
                        step = "checking entity block size";
                        var ctorArg2 = customAttr.ConstructorArguments[1];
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
        if (intfExtEntId == Guid.Empty)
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

        // entity registration
        var registration = new EntityRegistration(intfExtEntId, typeof(TIntf), typeof(TImpl), blockSize, createFn);
        {
            var key = typeof(TIntf);
            bool registered = _regByIntfType.TryAdd(key, registration);
            if (!registered)
            {
                var existing = _regByIntfType[key];
                return $"Cannot register '{typeof(TImpl).FullName}' for interface '{typeof(TIntf).FullName}' due to an existing registration: '{existing.ImplType.FullName}'";
            }
        }

        // regsiter entity id
        {
            Guid key = intfExtEntId;
            bool registered = _regByEntityId.TryAdd(key, registration);
            if (!registered)
            {
                var existing = _regByEntityId[key];
                return $"Cannot register '{typeof(TImpl).FullName}' for external entity id ({key:D}) due to an existing registration: '{existing.ImplType.FullName}'";
            }
        }

        return null;
    }

    protected static string? RegisterAbstractEntity<TIntf, TImpl>()
        where TIntf : class, IEntityBase
        where TImpl : EntityBase, TIntf, IBinarySerializable<TImpl>, IEquatable<TImpl>
    {
        return RegisterAnyEntity<TIntf, TImpl>(null);
    }

    protected static string? RegisterConcreteEntity<TIntf, TImpl>()
        where TIntf : class, IEntityBase
        where TImpl : EntityBase, TIntf, IBinarySerializable<TImpl>, IEquatable<TImpl>, new()
    {
        return RegisterAnyEntity<TIntf, TImpl>(static () => new TImpl());
    }

    protected static TImpl CreateNewFromSpan<TImpl>(ReadOnlySpan<byte> source)
        where TImpl : EntityBase
    {
        var entityId = GetHeader(source).ExtEntId;
        var registration = GetRegisteredEntity(entityId);
        if (!registration.HasValue) throw new InvalidDataException($"No entity type regsietered for id: {entityId:D}");
        EntityBase? untyped = registration.CreateNew() ?? throw new InvalidDataException($"Create failed for entity id: {entityId:D}");
        untyped.Deserialize(source);
        var entity = untyped as TImpl ?? throw new InvalidDataException($"Entity of type '{untyped.GetType().FullName}' cannot be cast to '{typeof(TImpl).FullName}'");
        return entity;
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

    private readonly Guid _extEntId;
    public static readonly int BlockOffset = 0;
    public static readonly int BlockLength = 16;
    public static readonly int TotalLength = BlockOffset + BlockLength;

    protected readonly struct Header
    {
        public readonly Guid ExtEntId;
        public Header(Guid extEntId)
        {
            ExtEntId = extEntId;
        }
    }

    protected static Header GetHeader(ReadOnlySpan<byte> source)
    {
        var header = source.Slice(BlockOffset, BlockLength);
        Guid extEntId = Codec_Guid_LE.ReadFromSpan(header);
        return new Header(extEntId);
    }

    public Guid GetExtEntId() => _extEntId;
    protected EntityBase(Guid extEntId) => _extEntId = extEntId;
    protected EntityBase(Guid extEntId, ReadOnlySpan<byte> _) => _extEntId = extEntId;
    protected EntityBase(EntityBase source) => _extEntId = source.GetExtEntId();

    protected virtual void OnDeserialize(ReadOnlySpan<byte> source)
    {
        // no need to read header (yet)
    }
    /// <inheritdoc/>
    public void Deserialize(ReadOnlySpan<byte> source) => OnDeserialize(source);


    /// <summary>
    /// When implemented in a derived class, serializes the entity's data into a byte array.
    /// </summary>
    /// <returns></returns>
    protected virtual void OnSerialize(Span<byte> target)
    {
        // write header
        Codec_Guid_LE.WriteToSpan(target.Slice(BlockOffset, BlockLength), _extEntId);
    }
    // todo remove OnOuterSerialize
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
