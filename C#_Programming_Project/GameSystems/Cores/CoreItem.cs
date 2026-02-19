using C__Programming_Project.GameSystems.Equipment;

namespace C__Programming_Project.GameSystems.Cores;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                            CORE ITEM                                                                                                                       ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

/// <summary>
/// Represents a Monster Core - solidified life energy.
/// Cores are the foundation of Naivia's magic and ecosystem.
/// They have 3 layers of interaction: Passive, Use, Consume.
/// </summary>
public class CoreItem : Equipment.Equipment
{
    // ────────────────────────────────────────────────────────── Passive Layer ─────────────────────────────────────────────────────────

    /// <summary>
    /// Narrative description of the passive "noise" or sensation provided by the core.
    /// Example: "Shadows seem deeper around you." (Vergium)
    /// </summary>
    public string PassiveNarrative { get; set; } = string.Empty;

    // ──────────────────────────────────────────────────────────── Use Layer ───────────────────────────────────────────────────────────

    /// <summary>
    /// Name of the active ability (e.g., "Warmth of the Void").
    /// </summary>
    public string UseAbilityName { get; set; } = string.Empty;

    /// <summary>
    /// Description of the active ability effect.
    /// </summary>
    public string UseAbilityDescription { get; set; } = string.Empty;

    /// <summary>
    /// Checks if the active ability is ready to use (not on cooldown).
    /// </summary>
    public bool IsUseReady { get; set; } = true;

    // ────────────────────────────────────────────────────────── Consume Layer ─────────────────────────────────────────────────────────

    /// <summary>
    /// Name of the consume ability (e.g., "Implode").
    /// Using this DESTROYS the core permanently.
    /// </summary>
    public string ConsumeAbilityName { get; set; } = string.Empty;

    /// <summary>
    /// Description of the consume ability effect (usually powerful).
    /// </summary>
    public string ConsumeAbilityDescription { get; set; } = string.Empty;

    // ─────────────────────────────────────────────────────────── Echo Layer ───────────────────────────────────────────────────────────

    /// <summary>
    /// The "whisper" or thought fragment associated with this core.
    /// Displayed in dialogue or internal monologue.
    /// Example: "HIDE. DON'T LOOK. HIDE." (Humite)
    /// </summary>
    public string EchoWhisper { get; set; } = string.Empty;

    // ────────────────────────────────────────────────────────── Constructors ──────────────────────────────────────────────────────────

    public CoreItem() : base()
    {
        Slot = EquipmentSlot.Core;
    }

    public CoreItem(string name, string description) : base(name, description, EquipmentSlot.Core)
    {
    }
}
