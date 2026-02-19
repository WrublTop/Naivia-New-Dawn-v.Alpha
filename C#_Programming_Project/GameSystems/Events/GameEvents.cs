namespace C__Programming_Project.GameSystems.Events;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                                                 GAME EVENTS                                                                                                ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

/// <summary>
/// Static event hub for game-wide notifications.
/// Provides a simple publish-subscribe mechanism for decoupling systems.
/// </summary>
public static class GameEvents
{
    // ────────────────────────────────────────────────────────── Level Up Events ────────────────────────────────────────────────────────

    /// <summary>
    /// Event data for level-up notifications.
    /// </summary>
    public sealed class LevelUpEventArgs : EventArgs
    {
        /// <summary>Name of the character who leveled up.</summary>
        public string CharacterName { get; }

        /// <summary>Previous level before level-up.</summary>
        public int OldLevel { get; }

        /// <summary>New level after level-up.</summary>
        public int NewLevel { get; }

        /// <summary>Number of levels gained (usually 1, but could be more with large XP rewards).</summary>
        public int LevelsGained => NewLevel - OldLevel;

        public LevelUpEventArgs(string characterName, int oldLevel, int newLevel)
        {
            CharacterName = characterName ?? throw new ArgumentNullException(nameof(characterName));
            OldLevel = oldLevel;
            NewLevel = newLevel;
        }
    }

    /// <summary>
    /// Fired when any party member gains a level.
    /// Subscribe to display level-up notifications in UI.
    /// </summary>
    public static event EventHandler<LevelUpEventArgs>? OnLevelUp;

    /// <summary>
    /// Raises the OnLevelUp event.
    /// Call from TeamMember.AddExperience or QuestManager.CompleteQuestWithRewards.
    /// </summary>
    public static void RaiseLevelUp(string characterName, int oldLevel, int newLevel)
    {
        OnLevelUp?.Invoke(null, new LevelUpEventArgs(characterName, oldLevel, newLevel));
    }

    // ────────────────────────────────────────────────────────── Quest Events ────────────────────────────────────────────────────────────

    /// <summary>
    /// Event data for quest completion notifications.
    /// </summary>
    public sealed class QuestCompletedEventArgs : EventArgs
    {
        /// <summary>Title of the completed quest.</summary>
        public string QuestTitle { get; }

        /// <summary>XP reward distributed to each party member.</summary>
        public int XPReward { get; }

        /// <summary>List of party members who leveled up from this quest's XP.</summary>
        public IReadOnlyList<(string name, int oldLevel, int newLevel)> LevelUps { get; }

        public QuestCompletedEventArgs(string questTitle, int xpReward,
            IReadOnlyList<(string, int, int)> levelUps)
        {
            QuestTitle = questTitle ?? throw new ArgumentNullException(nameof(questTitle));
            XPReward = xpReward;
            LevelUps = levelUps ?? Array.Empty<(string, int, int)>();
        }
    }

    /// <summary>
    /// Fired when a quest is completed.
    /// Subscribe to display quest completion and XP gain notifications.
    /// </summary>
    public static event EventHandler<QuestCompletedEventArgs>? OnQuestCompleted;

    /// <summary>
    /// Raises the OnQuestCompleted event.
    /// </summary>
    public static void RaiseQuestCompleted(string questTitle, int xpReward,
        IReadOnlyList<(string, int, int)> levelUps)
    {
        OnQuestCompleted?.Invoke(null, new QuestCompletedEventArgs(questTitle, xpReward, levelUps));
    }

    // ──────────────────────────────────────────────────────── Team Events ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Fired when team composition changes (member added, removed, or dismissed).
    /// Subscribe to refresh team panel.
    /// </summary>
    public static event EventHandler? OnTeamChanged;

    /// <summary>
    /// Raises the OnTeamChanged event.
    /// </summary>
    public static void RaiseTeamChanged()
    {
        OnTeamChanged?.Invoke(null, EventArgs.Empty);
    }

    // ──────────────────────────────────────────────────────── Stat Events ─────────────────────────────────────────────────────────────

    /// <summary>
    /// Event data for stat changes (damage, healing, buffs).
    /// </summary>
    public sealed class StatChangedEventArgs : EventArgs
    {
        /// <summary>Name of the character whose stats changed.</summary>
        public string CharacterName { get; }

        /// <summary>Which stat changed (HP, ATK, DEF, SPD).</summary>
        public string StatName { get; }

        /// <summary>Old value before change.</summary>
        public int OldValue { get; }

        /// <summary>New value after change.</summary>
        public int NewValue { get; }

        /// <summary>Difference (positive = gain, negative = loss).</summary>
        public int Delta => NewValue - OldValue;

        public StatChangedEventArgs(string characterName, string statName, int oldValue, int newValue)
        {
            CharacterName = characterName ?? throw new ArgumentNullException(nameof(characterName));
            StatName = statName ?? throw new ArgumentNullException(nameof(statName));
            OldValue = oldValue;
            NewValue = newValue;
        }
    }

    /// <summary>
    /// Fired when a character's stats change (damage taken, healing, etc.).
    /// Subscribe to update HP bars and trigger visual feedback.
    /// </summary>
    public static event EventHandler<StatChangedEventArgs>? OnStatChanged;

    /// <summary>
    /// Raises the OnStatChanged event.
    /// </summary>
    public static void RaiseStatChanged(string characterName, string statName, int oldValue, int newValue)
    {
        OnStatChanged?.Invoke(null, new StatChangedEventArgs(characterName, statName, oldValue, newValue));
    }

    // ──────────────────────────────────────────────────────── Cleanup ─────────────────────────────────────────────────────────────────

    /// <summary>
    /// Clears all event subscriptions.
    /// Call when starting a new game to prevent stale handlers.
    /// </summary>
    public static void ClearAllSubscriptions()
    {
        OnLevelUp = null;
        OnQuestCompleted = null;
        OnTeamChanged = null;
        OnStatChanged = null;
    }
}
