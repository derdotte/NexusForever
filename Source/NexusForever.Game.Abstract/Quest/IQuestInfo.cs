using NexusForever.GameTable.Model;
using System.Collections.Immutable;

namespace NexusForever.Game.Abstract.Quest
{
    public interface IQuestInfo
    {
        Quest2Entry Entry { get; }
        Quest2DifficultyEntry DifficultyEntry { get; }
        PeriodicQuestGroupEntry PeriodicQuestGroupEntry { get; }

        ImmutableList<Quest2Entry> PrerequisiteQuests { get; }
        ImmutableList<IQuestObjectiveInfo> Objectives { get; }
        ImmutableDictionary<uint, Quest2RewardEntry> Rewards { get; }

        bool IsAutoComplete();
        bool IsCommunicatorReceived();

        /// <summary>
        /// Returns if the quest can only be completed via the communicator while one of its messages applies.
        /// </summary>
        bool IsCommunicatorReceivedByMessage();

        /// <summary>
        /// Returns if there is no way to hand in the quest, it is completed together with its last objective.
        /// </summary>
        bool IsCompletedByServer();

        bool CanBeCalledBack();
        bool CannotAbandon();
        bool CannotAbandonWhenAchieved();
        bool IsContract();

        /// <summary>
        /// Returns if the quest can be taken again after it was completed.
        /// </summary>
        bool IsRepeatable();

        /// <summary>
        /// Returns if a unit or an item only offers the quest once the player knows it.
        /// </summary>
        bool IsCommunicatorOnly();

        /// <summary>
        /// Return experience rewarded on completion.
        /// </summary>
        uint GetRewardExperience();

        /// <summary>
        /// Return money rewarded on completion.
        /// </summary>
        uint GetRewardMoney();
    }
}