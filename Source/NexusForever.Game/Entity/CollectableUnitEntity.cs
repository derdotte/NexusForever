using NexusForever.Game.Abstract;
using NexusForever.Game.Abstract.Entity;
using NexusForever.Game.Abstract.Entity.Movement;
using NexusForever.Game.Abstract.Entity.Stat;
using NexusForever.Game.Abstract.Spell;
using NexusForever.Game.Static.Entity;
using NexusForever.Network.World.Entity;
using NexusForever.Network.World.Entity.Model;

namespace NexusForever.Game.Entity
{
    public class CollectableUnitEntity : UnitEntity, ICollectableUnitEntity
    {
        public override EntityType Type => EntityType.CollectableUnit;

        #region Dependency Injection

        private readonly IAssetManager assetManager;

        public CollectableUnitEntity(
            IMovementManager movementManager,
            IEntitySummonFactory entitySummonFactory,
            IStatUpdateManager<IUnitEntity> statUpdateManager,
            ISpellFactory spellFactory,
            IAssetManager assetManager)
            : base(movementManager, entitySummonFactory, statUpdateManager, spellFactory, null)
        {
            this.assetManager = assetManager;

            statUpdateManager.Initialise(this);
        }

        #endregion

        protected override IEntityModel BuildEntityModel()
        {
            return new CollectableUnitEntityModel
            {
                CreatureId        = CreatureId,
                QuestChecklistIdx = QuestChecklistIdx
            };
        }

        /// <summary>
        /// Invoked when <see cref="ICollectableUnitEntity"/>'s activate succeeds.
        /// </summary>
        public override void OnActivateSuccess(IPlayer activator)
        {
            base.OnActivateSuccess(activator);
            GiveLoot(activator);
        }

        /// <summary>
        /// Collect the <see cref="ICollectableUnitEntity"/> without casting a spell on it.
        /// </summary>
        /// <remarks>
        /// Does nothing if the creature has an activation spell, those are collected when the cast succeeds.
        /// </remarks>
        public void Collect(IPlayer collector)
        {
            if (CreatureInfo.Entry == null || CreatureInfo.Entry.Spell4IdActivate[0] != 0u)
                return;

            GiveLoot(collector);
        }

        private void GiveLoot(IPlayer looter)
        {
            // only the first player gets the loot
            if (PendingRemoval)
                return;

            if (Map.LootManager.CollectLoot(looter, this))
                RemoveFromMap();
        }
    }
}
