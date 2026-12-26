using System;

namespace DTOMaker.Models
{
    [AttributeUsage(AttributeTargets.Interface, AllowMultiple = false)]
    public class EntityAttribute : Attribute
    {
        /// <summary>
        /// A globally unique identifier for the entity associated with the interface.
        /// </summary>
        public readonly Guid ExtEntId;

        /// <summary>
        /// This is required by MemBlox2 entities, used to correctly size the internal state of the entity.
        /// </summary>
        public readonly int BlockSize;

        public EntityAttribute(string eeidText, int blockSize = 0)
        {
            ExtEntId = Guid.TryParse(eeidText, out var eeid) ? eeid : Guid.Empty;
            BlockSize = blockSize < 0 ? 0 : blockSize;
        }
    }
}
