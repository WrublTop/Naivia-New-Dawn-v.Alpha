using C__Programming_Project.GameSystems.Entities;

namespace C__Programming_Project.GameSystems.Managers;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                          TEAM MANAGER                                                                                                                      ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

internal static class TeamManager
{
    private static readonly List<TeamMember> Team = [];
    private static bool _isVisible = true;
    private static bool _isDirty = true;

    public static bool IsVisible => _isVisible;
    public static bool IsDirty => _isDirty;
    public static IReadOnlyList<TeamMember> Members => Team.ToArray();
    public static IReadOnlyList<TeamMember> GetActiveMembers() => Team.Where(m => !m.IsDismissed).ToArray();
    public static int ActivePartySize => Team.Count(m => !m.IsDismissed);

    public static void ToggleVisibility() => _isVisible = !_isVisible;
    public static void SetVisibility(bool visible) => _isVisible = visible;

    public static void MarkDirty() => _isDirty = true;
    public static void ClearDirty() => _isDirty = false;

    public static void Add(TeamMember member)
    {
        if (member is null) return;
        Team.Add(member);
        MarkDirty();
    }

    public static void Clear()
    {
        Team.Clear();
        MarkDirty();
    }

    public static bool DismissMember(string name)
    {
        var member = Team.FirstOrDefault(m => m.Name == name && !m.IsDismissed);
        if (member is null) return false;
        member.IsDismissed = true;
        MarkDirty();
        return true;
    }

    public static bool IsPartyFull() => ActivePartySize >= GameConfiguration.MAX_TEAM_SIZE + 1;

    public static void InitializeDefaults()
    {
        Clear();
        // Companions are recruited narratively during gameplay
        _isVisible = true;
    }
}
