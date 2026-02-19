namespace C__Programming_Project.GameSystems.Cores;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                          VERGIUM CORE                                                                                                                      ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

public class VergiumCore : CoreItem
{
    public VergiumCore() : base("Vergium Shard", "A dull black stone that absorbs light. Warm to the touch.")
    {
        // Passive Stats
        VigorBonus = -1; // Cold fingers, slight weakness
        ResolveBonus = 1; // Mental stability from warmth

        // Passive Narrative
        PassiveNarrative = "Shadows seem deeper around you. Your fingers feel cold unless touching the stone.";

        // Use Ability
        UseAbilityName = "Kindle";
        UseAbilityDescription = "Generates steady warmth. Restores +2 Resolve/hour.";

        // Consume Ability
        ConsumeAbilityName = "Burnout";
        ConsumeAbilityDescription = "Destroys the core to release a burst of healing heat. Restores 20 HP.";

        // Echo
        EchoWhisper = "Hide. Stay low. The cold is waiting.";
    }
}
