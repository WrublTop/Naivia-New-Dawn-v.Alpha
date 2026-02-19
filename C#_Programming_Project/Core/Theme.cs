namespace C__Programming_Project;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                                VERGIUM EMBER - Cold Shadows + Warm Light                                                                                   ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝


internal static class Theme
{
    // ─────────────────────────────────── Vergium Scale - Structure Only ───────────────────────────────────────────

    public const string VergiumAbyss = "#0A0A12";   // deepest void
    public const string VergiumShadow = "#14141E";
    public const string VergiumDark = "#1E1E2C";
    public const string VergiumBorder = "#2A2A3A";   // main frame borders
    public const string VergiumMid = "#3A3A4C";
    public const string VergiumLight = "#4A4A60";
    public const string VergiumPale = "#6A6A82";   // hints, dim prompts

    // ─────────────────────────────────── Ember Glow - All Text (#C15B4D) ───────────────────────────────────────────

    public const string EmberDim = "#8A6A5A";
    public const string EmberMuted = "#A87A68";
    public const string EmberText = "#C15B4D";   // THE primary color
    public const string EmberGlow = "#D87060";   // headers
    public const string EmberBright = "#E88070";   // max emphasis

    // ─────────────────────────────────── Aetherite - Selection ───────────────────────────────────────────

    public const string AetheriteDim = EmberDim;
    public const string AetheriteMuted = EmberMuted;
    public const string AetheriteActive = EmberText;
    public const string AetheriteBright = EmberGlow;
    public const string AetheriteGlow = EmberBright;

    // ─────────────────────────────────── Mirha Silver - Cool Neutral ───────────────────────────────────────────

    public const string MirhaDim = "#707888";
    public const string MirhaText = "#909AA8";
    public const string MirhaGlow = "#B0BAC8";
    public const string MirhaBright = "#D0D8E0";

    // ─────────────────────────────────── Veylith Pulse - HP States ───────────────────────────────────────────
    // burnt orange → blood red progression

    public const string VeylithBright = "#E88070";  // 100-85%
    public const string VeylithActive = "#D87060";  // 84-65%
    public const string VeylithMuted = "#C15B4D";  // 64-45%
    public const string VeylithDim = "#A84840";  // 44-25%
    public const string VeylithCritical = "#903834";  // 24-10%
    public const string VeylithDying = "#782828";  // 9-1%

    // ─────────────────────────────────── Skill Check Colors ───────────────────────────────────────────

    public const string SkillResolve = "#D4A574";  // warm amber
    public const string SkillInsight = "#74A8B4";  // cool teal
    public const string SkillVigor = "#8BA878";  // muted green

    // ─────────────────────────────────── Rivinite - Danger ───────────────────────────────────────────

    public const string RiviniteDim = "#382028";
    public const string RiviniteMuted = "#684048";
    public const string RiviniteActive = "#A06068";
    public const string RiviniteBright = "#C08088";

    // ─────────────────────────────────── Solium - Quests ───────────────────────────────────────────

    public const string SoliumDim = EmberDim;
    public const string SoliumMuted = EmberMuted;
    public const string SoliumActive = EmberText;
    public const string SoliumBright = EmberGlow;

    // ─────────────────────────────────── Markup Helpers ───────────────────────────────────────────

    public static string Vergium(string text) => $"[{VergiumMid}]{text}[/]";
    public static string VergiumDimText(string text) => $"[{VergiumPale}]{text}[/]";
    public static string VergiumBold(string text) => $"[bold {VergiumLight}]{text}[/]";

    public static string Ember(string text) => $"[{EmberText}]{text}[/]";
    public static string EmberFaint(string text) => $"[{EmberMuted}]{text}[/]";
    public static string EmberBold(string text) => $"[bold {EmberGlow}]{text}[/]";
    public static string EmberMax(string text) => $"[bold {EmberBright}]{text}[/]";

    public static string Aetherite(string text) => $"[{AetheriteActive}]{text}[/]";
    public static string AetheriteDimText(string text) => $"[{AetheriteDim}]{text}[/]";
    public static string AetheriteGlowText(string text) => $"[bold {AetheriteBright}]{text}[/]";

    public static string Mirha(string text) => $"[{MirhaText}]{text}[/]";
    public static string MirhaFaint(string text) => $"[{MirhaDim}]{text}[/]";
    public static string MirhaBold(string text) => $"[bold {MirhaGlow}]{text}[/]";

    public static string Veylith(string text) => $"[{VeylithActive}]{text}[/]";
    public static string VeylithBold(string text) => $"[bold {VeylithBright}]{text}[/]";

    public static string Rivinite(string text) => $"[{RiviniteActive}]{text}[/]";
    public static string RiviniteBold(string text) => $"[bold {RiviniteBright}]{text}[/]";

    public static string Solium(string text) => $"[{SoliumActive}]{text}[/]";
    public static string SoliumBold(string text) => $"[bold {SoliumBright}]{text}[/]";

    public static string Dim(string text) => $"[{VergiumPale}]{text}[/]";
    public static string Highlight(string text) => $"[bold {AetheriteBright}]{text}[/]";
    public static string Title(string text) => $"[bold {EmberGlow}]{text}[/]";

    // ─────────────────────────────────── Color Objects ───────────────────────────────────────────

    public static Spectre.Console.Color VergiumColor => Spectre.Console.Color.FromHex(VergiumBorder);
    public static Spectre.Console.Color VergiumDarkColor => Spectre.Console.Color.FromHex(VergiumDark);
    public static Spectre.Console.Color VergiumMidColor => Spectre.Console.Color.FromHex(VergiumMid);
    public static Spectre.Console.Color VergiumLightColor => Spectre.Console.Color.FromHex(VergiumLight);
    public static Spectre.Console.Color VergiumPaleColor => Spectre.Console.Color.FromHex(VergiumPale);

    public static Spectre.Console.Color EmberColor => Spectre.Console.Color.FromHex(EmberText);
    public static Spectre.Console.Color EmberDimColor => Spectre.Console.Color.FromHex(EmberDim);
    public static Spectre.Console.Color EmberMutedColor => Spectre.Console.Color.FromHex(EmberMuted);
    public static Spectre.Console.Color EmberGlowColor => Spectre.Console.Color.FromHex(EmberGlow);
    public static Spectre.Console.Color EmberBrightColor => Spectre.Console.Color.FromHex(EmberBright);

    public static Spectre.Console.Color AetheriteColor => Spectre.Console.Color.FromHex(AetheriteActive);
    public static Spectre.Console.Color AetheriteDimColor => Spectre.Console.Color.FromHex(AetheriteDim);
    public static Spectre.Console.Color AetheriteBrightColor => Spectre.Console.Color.FromHex(AetheriteBright);

    public static Spectre.Console.Color MirhaColor => Spectre.Console.Color.FromHex(MirhaText);
    public static Spectre.Console.Color MirhaDimColor => Spectre.Console.Color.FromHex(MirhaDim);
    public static Spectre.Console.Color MirhaGlowColor => Spectre.Console.Color.FromHex(MirhaGlow);
    public static Spectre.Console.Color MirhaBrightColor => Spectre.Console.Color.FromHex(MirhaBright);

    public static Spectre.Console.Color VeylithColor => Spectre.Console.Color.FromHex(VeylithActive);
    public static Spectre.Console.Color VeylithBrightColor => Spectre.Console.Color.FromHex(VeylithBright);

    public static Spectre.Console.Color RiviniteColor => Spectre.Console.Color.FromHex(RiviniteActive);
    public static Spectre.Console.Color RiviniteBrightColor => Spectre.Console.Color.FromHex(RiviniteBright);

    public static Spectre.Console.Color SoliumColor => Spectre.Console.Color.FromHex(SoliumActive);
    public static Spectre.Console.Color SoliumBrightColor => Spectre.Console.Color.FromHex(SoliumBright);

    // ─────────────────────────────────── Legacy Aliases ───────────────────────────────────────────

    public const string ForestGreen = EmberText;
    public const string MossGreen = AetheriteActive;
    public const string DeepGreen = VergiumDark;
    public const string StoneGray = VergiumPale;
    public const string BarkBrown = VergiumMid;
    public const string MistBlue = EmberMuted;
    public const string AlertAmber = SoliumActive;
    public const string DangerRed = RiviniteActive;

    public static Spectre.Console.Color ForestColor => EmberColor;
    public static Spectre.Console.Color MossColor => AetheriteColor;
    public static Spectre.Console.Color DeepColor => VergiumDarkColor;
    public static Spectre.Console.Color StoneColor => VergiumPaleColor;
    public static Spectre.Console.Color BarkColor => VergiumMidColor;

    public const string VergiumDivider = VergiumDark;
}
