using System;

namespace DTOMaker.Models
{
    public static class ClassModifier
    {
        public const int Open = 0;
        public const int Abstract = 1;
        public const int Sealed = 2;
    }

    [AttributeUsage(AttributeTargets.Interface, AllowMultiple = false)]
    public class EntityAttribute : Attribute
    {
        /// <summary>
        /// A globally unique identifier for the entities implementing the interface.
        /// </summary>
        public readonly Guid EntityId;

        /// <summary>
        /// This is required by MemBlox2 entities, used to correctly size the internal state of the entity.
        /// </summary>
        public readonly int BlockSize;

        /// <summary>
        /// A class modifier indicating whether the generated implementation class should be open, abstract, or sealed.
        /// </summary>
        public readonly int Modifier;

        public EntityAttribute(string eeidText, int blockSize = 0, int modifier = ClassModifier.Open)
        {
            EntityId = Guid.TryParse(eeidText, out var eeid) ? eeid : Guid.Empty;
            BlockSize = blockSize < 0 ? 0 : blockSize;
            Modifier = modifier;
        }
    }
}
