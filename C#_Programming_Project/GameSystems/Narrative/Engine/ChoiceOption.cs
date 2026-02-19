namespace C__Programming_Project.GameSystems.Narrative.Engine;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                                             CHOICE OPTION                                                                                                  ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

/// <summary>Represents a single player choice.</summary>
internal record ChoiceOption(
    string Text,
    string NextSceneId,
    string? RequiresFlag = null,
    string? Description = null,
    NarrativeCheck? SkillCheck = null
);
