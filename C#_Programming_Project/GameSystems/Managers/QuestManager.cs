using C__Programming_Project.GameSystems.Entities;
using C__Programming_Project.GameSystems.Events;

namespace C__Programming_Project.GameSystems.Managers;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                          QUEST MANAGER                                                                                                                     ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

internal static class QuestManager
{
    private static readonly List<Quest> Quests = [];
    private static bool _isVisible = true;

    public static bool IsVisible => _isVisible;
    public static IReadOnlyList<Quest> GetAll() => Quests.ToArray();
    public static IReadOnlyList<Quest> GetActive() => Quests.Where(q => !q.IsComplete).ToArray();
    public static IReadOnlyList<Quest> GetCompleted() => Quests.Where(q => q.IsComplete).ToArray();

    public static void ToggleVisibility() => _isVisible = !_isVisible;
    public static void SetVisibility(bool visible) => _isVisible = visible;

    public static void Add(Quest quest)
    {
        if (quest is null) return;
        Quests.Add(quest);
    }

    public static void Clear() => Quests.Clear();

    public static Quest? FindByTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title)) return null;
        return Quests.FirstOrDefault(q => q.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
    }

    public static bool CompleteQuest(string title)
    {
        var quest = FindByTitle(title);
        if (quest is null) return false;
        quest.MarkComplete();
        return true;
    }

    /// <summary>
    /// Completes quest and distributes XP to active party. Returns level-up info.
    /// </summary>
    public static (bool success, List<(string name, int oldLevel, int newLevel)> levelUps) CompleteQuestWithRewards(string title)
    {
        var quest = FindByTitle(title);
        if (quest is null || quest.IsComplete)
            return (false, []);

        quest.MarkComplete();

        var levelUps = new List<(string name, int oldLevel, int newLevel)>();
        foreach (var member in TeamManager.GetActiveMembers())
        {
            if (member.Stats is null) continue;

            int oldLevel = member.Stats.Level;
            if (member.AddExperience(quest.XPReward))
                levelUps.Add((member.Name, oldLevel, member.Stats.Level));
        }

        TeamManager.MarkDirty();
        UIState.QueueLevelUps(levelUps);

        foreach (var (name, oldLevel, newLevel) in levelUps)
            GameEvents.RaiseLevelUp(name, oldLevel, newLevel);

        if (levelUps.Count > 0 || quest.XPReward > 0)
            GameEvents.RaiseQuestCompleted(quest.Title, quest.XPReward, levelUps);

        return (true, levelUps);
    }

    public static void InitializeDefaults()
    {
        Clear();
        Add(new Quest(Loc.Get("defaults.quest_title"), Loc.Get("defaults.quest_desc")));
        _isVisible = true;
    }
}
