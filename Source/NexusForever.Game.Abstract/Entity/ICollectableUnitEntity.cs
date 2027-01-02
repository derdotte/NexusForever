namespace NexusForever.Game.Abstract.Entity
{
    public interface ICollectableUnitEntity : IUnitEntity
    {
        /// <summary>
        /// Collect the <see cref="ICollectableUnitEntity"/> without casting a spell on it.
        /// </summary>
        /// <remarks>
        /// Does nothing if the creature has an activation spell, those are collected when the cast succeeds.
        /// </remarks>
        void Collect(IPlayer collector);
    }
}
