using System;

namespace DTOMaker.Models
{
    [AttributeUsage(AttributeTargets.Interface, AllowMultiple = false)]
    public class EntityAttribute : Attribute
    {
        /// <summary>
        /// The unique identifier for the entity associated with the interface.
        /// </summary>
        public readonly int EntityId;

        /// <summary>
        /// The optional globally unique identifier for the entity associated with the interface.
        /// This is required by MemBlox2 entities... todo
        /// </summary>
        public readonly Guid EEId;

        /// <summary>
        /// todo
        /// </summary>
        public readonly int BlockSize;

        public EntityAttribute(int entityId, string? eeidText = null, int blockSize = 0)
        {
            EntityId = entityId;
            EEId = Guid.TryParse(eeidText, out var eeid) ? eeid : Guid.Empty;
            BlockSize = blockSize < 0 ? 0 : blockSize;
        }
    }
}
