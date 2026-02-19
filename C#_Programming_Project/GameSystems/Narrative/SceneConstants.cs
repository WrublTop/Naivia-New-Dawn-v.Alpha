namespace C__Programming_Project.GameSystems.Narrative;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                                             SCENE CONSTANTS                                                                                                ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

/// <summary>
/// Central registry of scene IDs. Use these constants instead of magic strings.
/// Provides compile-time safety, IntelliSense support, and refactoring capabilities.
/// </summary>
internal static class SceneIds
{
    // ──────────────────────────────────────────────────────── System Scenes ────────────────────────────────────────────────────────────

    /// <summary>End of demo placeholder.</summary>
    public const string DemoEnd = "demo_end";

    /// <summary>Return to main menu trigger.</summary>
    public const string ReturnToMenu = "return_to_menu";

    // ──────────────────────────────────────────────────────── Act 1 Scenes ─────────────────────────────────────────────────────────────

    /// <summary>ACT 1 Scene 001 - Immersion in darkness.</summary>
    public const string Act1_001 = "act1_001_immersion_in_darkness";
    public const string Act1_002 = "act1_002_first_stay";
    public const string Act1_002_resist = "act1_002_resist";
    public const string Act1_002_accept = "act1_002_accept";
    public const string Act1_002_shared = "act1_002_shared";
    public const string Act1_003 = "act1_003_vergium_in_the_pocket";
    public const string Act1_004 = "act1_004_space_taking_shape";
    public const string Act1_005 = "act1_005_five_days";
    public const string Act1_006 = "act1_006_eldric";
    public const string Act1_007 = "act1_007_leaving_through_the_north";
    public const string Act1_007a = "act1_007a_bow_down";
    public const string Act1_007b = "act1_007b_make_them_bow";
    public const string Act1_007c = "act1_007c_act_the_fool";
    public const string Act1_008 = "act1_008_the_body_on_the_road";
    public const string Act1_008a = "act1_008a_sitting_with_stranger";
    public const string Act1_008a1 = "act1_008a1_crime_scene";
    public const string Act1_008a2 = "act1_008a2_crime_scene";
    public const string Act1_008a3 = "act1_008a3_crime_scene";
    public const string Act1_008b = "act1_008b_recoiling";
    public const string Act1_008c = "act1_008c_performing_indiference";
    public const string Act1_008d = "act1_008d_performing_indiference";
    public const string Act1_008e = "act1_008e_performing_indiference";
    public const string Act1_009 = "act1_009_the_boy_at_the_edge";
    public const string Act1_010 = "act1_010_the_village_edge";
    public const string Act1_010a = "act1_010a_curiosity";
    public const string Act1_010b = "act1_010b_refusal";
    public const string Act1_010c = "act1_010c_hesitation";

    // Test Scenes
    public const string DualStreamTest = "test_dual_stream";
}
