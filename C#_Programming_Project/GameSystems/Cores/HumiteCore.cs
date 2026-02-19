namespace C__Programming_Project.GameSystems.Cores;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                           HUMITE CORE                                                                                                                      ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

public class HumiteCore : CoreItem
{
    public HumiteCore() : base("Humite Fragment", "A porous, grey-yellow stone. It feels like solidified fear.")
    {
        // Passive Stats
        VigorBonus = 0;
        ResolveBonus = -1; // Constant anxiety
        InsightBonus = 2; // Heightened paranoia/senses

        // Passive Narrative
        PassiveNarrative = "The sky feels heavy, like a ceiling about to collapse. You have a constant ache in your neck.";

        // Use Ability
        UseAbilityName = "Deterrent Pulse";
        UseAbilityDescription = "Emits a weak wave of anxiety. Enemies hesitate to attack.";

        // Consume Ability
        ConsumeAbilityName = "Terror Shockwave";
        ConsumeAbilityDescription = "Crush the core to release absolute panic. Paralyzes all nearby enemies.";

        // Echo
        EchoWhisper = "DON'T LOOK UP. IT SEES YOU. HIDE.";
    }
}
