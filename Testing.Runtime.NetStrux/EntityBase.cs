using DataFac.Memory;
using DTOMaker.Models;
using System;
using System.Buffers.Binary;
using System.Collections.Concurrent;
using System.IO;
using System.Runtime.CompilerServices;

namespace DTOMaker.Runtime.NetStrux
{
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

        // todo? register built-in codecs?
        private readonly static ConcurrentDictionary<Type, SpanReaderWriterBase> _codecsByType = new ConcurrentDictionary<Type, SpanReaderWriterBase>();
        public static SpanReaderWriterBase? FindEntityCodec<T>()
        {
            return _codecsByType.TryGetValue(typeof(T), out var codec) ? codec : null;
        }

        private readonly static ConcurrentDictionary<int, IntfImplTypePair> _implementationsByEntityId = new ConcurrentDictionary<int, IntfImplTypePair>();
        private readonly static ConcurrentDictionary<Type, IntfImplTypePair> _implementationsByIntf = new ConcurrentDictionary<Type, IntfImplTypePair>();
        protected static string? RegisterEntity<TIntf, TImpl>(int entityId)
            where TIntf : class, IEntityBase
            where TImpl : TIntf, IBinarySerializable<TImpl>
        {
            {
                SpanReaderWriter<IPackable2<TIntf>> codec = SpanReaderWriter_PackableEntity<TIntf, TImpl>.Instance;
                if (!_codecsByType.TryAdd(typeof(IPackable2<TIntf>), codec))
                {
                    return $"Cannot register codec 'SpanReaderWriter_PackableEntity<{typeof(TIntf).FullName}, {typeof(TImpl).FullName}>'";
                }
            }

            var registration = new IntfImplTypePair(entityId, typeof(TIntf), typeof(TImpl));
            {
                var key = typeof(TIntf);
                bool registered = _implementationsByIntf.TryAdd(key, registration);
                if (!registered)
                {
                    var existing = _implementationsByIntf[key];
                    return $"Cannot register '{typeof(TImpl).FullName}' for interface '{typeof(TIntf).FullName}' due to an existing registration: '{existing.ImplType.FullName}'";
                }
            }
            {
                var key = entityId;
                bool registered = _implementationsByEntityId.TryAdd(key, registration);
                if (!registered)
                {
                    var existing = _implementationsByEntityId[key];
                    return $"Cannot register '{typeof(TImpl).FullName}' for entity id ({entityId}) due to an existing registration: '{existing.ImplType.FullName}'";
                }
            }

            return null;
        }

        [MethodImpl(MethodImplOptions.NoInlining)] private static void ThrowIsFrozenException(string? methodName) => throw new InvalidOperationException($"Cannot set {methodName} when frozen.");
        [MethodImpl(MethodImplOptions.NoInlining)] private static void ThrowIsNotFrozenException(string? methodName) => throw new InvalidOperationException($"Cannot call {methodName} when not frozen.");
        [MethodImpl(MethodImplOptions.NoInlining)] protected static void ThrowIsNotPackedException([CallerMemberName] string? methodName = null) => throw new InvalidOperationException($"Cannot call {methodName} when value is not packed.");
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

        private Memory<byte> _memory = new byte[BlockLength];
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

        protected static Header GetHeader(ReadOnlySpan<byte> buffer)
        {
            int entityId = BinaryPrimitives.ReadInt32LittleEndian(buffer);
            return new Header(entityId);
        }

        public int GetEntityId() => Codec_Int32_LE.ReadFromSpan(_memory.Span);
        protected EntityBase(int entityId) => Codec_Int32_LE.WriteToSpan(_memory.Span, entityId);
        protected EntityBase(int entityId, ReadOnlySpan<byte> _) => Codec_Int32_LE.WriteToSpan(_memory.Span, entityId);
        protected EntityBase(EntityBase source) => Codec_Int32_LE.WriteToSpan(_memory.Span, source.GetEntityId());

        /// <summary>
        /// When implemented in a derived class, serializes the entity's data into a byte array.
        /// </summary>
        /// <returns></returns>
        protected virtual void OnSerialize(Span<byte> target)
        {
            _memory.Span.CopyTo(target.Slice(BlockOffset, BlockLength));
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

}
