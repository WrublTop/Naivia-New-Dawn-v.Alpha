using C__Programming_Project.GameSystems.Entities;
using C__Programming_Project.GameSystems.Managers;
using C__Programming_Project.GameSystems.Stats;
using Spectre.Console;

namespace C__Programming_Project;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                                          CHARACTER CREATION                                                                                                ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

/// <summary>
/// Handles player character creation via interactive UI prompts.
/// Extracted from PlayerCharacter to separate UI concerns from entity logic.
/// ADR-010: Separation of concerns - UI logic moved to Core/, entities remain pure data containers.
/// </summary>
internal static class CharacterCreation
{
    /// <summary>
    /// Creates a new player character via interactive menu.
    /// Prompts for name and class selection, then adds to TeamManager.
    /// </summary>
    /// <returns>The newly created PlayerCharacter instance.</returns>
    public static PlayerCharacter CreatePlayer()
    {
        ConsoleHelper.SetCursorVisible(true);

        // Prompt for player name
        string name = AnsiConsole.Prompt(
            new TextPrompt<string>($"[{Theme.ForestGreen}]Enter your name:[/]")
                .DefaultValue("Hero")
                .PromptStyle(Theme.MossGreen));

        // Prompt for class selection
        string playableClass = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title($"[{Theme.ForestGreen}]Choose your class:[/]")
                .PageSize(6)
                .HighlightStyle(new Style(Theme.MossColor, decoration: Decoration.Bold))
                .AddChoices(PlayerCharacter.AvailableClasses));

        ConsoleHelper.SetCursorVisible(false);

        // Create player character with Level 1 stats
        var player = PlayerCharacter.Create(name, playableClass);

        // Add to team manager
        TeamManager.Add(player);

        // Display confirmation with class description
        var classModifiers = ClassRegistry.GetClassModifiers(playableClass);
        AnsiConsole.MarkupLine($"[{Theme.MossGreen}][[+]][/] [white]{name}[/] the [{Theme.ForestGreen}]{playableClass}[/] joins the party!");
        AnsiConsole.MarkupLine($"[dim {Theme.StoneGray}]{classModifiers.Description}[/]");

        return player;
    }
}
