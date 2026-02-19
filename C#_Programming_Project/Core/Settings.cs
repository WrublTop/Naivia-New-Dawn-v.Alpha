namespace C__Programming_Project;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                                          SETTINGS                                                                                                          ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

public static class Settings
{
    // ──────────────────────────────────────────────────────── Text Speed ────────────────────────────────────────────────────────────

    public static readonly (string Name, int DelayMs)[] TextSpeedPresets =
    [
        ("Instant", 0),
        ("Fast", 15),
        ("Normal", 35),
        ("Slow", 70),
        ("Very Slow", 120)
    ];

    private static int _textSpeedIndex = 2; // Normal

    public static int TextSpeedIndex
    {
        get => _textSpeedIndex;
        set => _textSpeedIndex = Math.Clamp(value, 0, TextSpeedPresets.Length - 1);
    }

    public static string TextSpeedName => TextSpeedPresets[_textSpeedIndex].Name;

    public static string LocalizedTextSpeedName => _textSpeedIndex switch
    {
        0 => Loc.Get("options.speed_instant"),
        1 => Loc.Get("options.speed_fast"),
        2 => Loc.Get("options.speed_normal"),
        3 => Loc.Get("options.speed_slow"),
        4 => Loc.Get("options.speed_very_slow"),
        _ => TextSpeedPresets[_textSpeedIndex].Name
    };

    public static int TypewriterDelayMs => TextSpeedPresets[_textSpeedIndex].DelayMs;

    // ──────────────────────────────────────────────────────── Skip Typewriter ──────────────────────────────────────────────────────

    public static bool SkipTypewriterEnabled { get; set; } = true;

    // ──────────────────────────────────────────────────────── Audio ────────────────────────────────────────────────────────────────

    public static float MusicVolume
    {
        get => AudioManager.MusicVolume;
        set => AudioManager.MusicVolume = Math.Clamp(value, 0f, 1f);
    }

    public static float TypewriterVolume
    {
        get => AudioManager.SfxVolume;
        set => AudioManager.SfxVolume = Math.Clamp(value, 0f, 1f);
    }

    public static bool TypewriterSoundEnabled { get; set; } = true;

    // ──────────────────────────────────────────────────────── Language ─────────────────────────────────────────────────────────────

    public static GameLanguage Language { get; set; } = GameLanguage.English;

    public static string LanguageName => Language switch
    {
        GameLanguage.Polish => "Polski",
        _ => "English"
    };

    // ──────────────────────────────────────────────────────── Methods ──────────────────────────────────────────────────────────────

    public static void CycleTextSpeedUp() =>
        _textSpeedIndex = (_textSpeedIndex + 1) % TextSpeedPresets.Length;

    public static void CycleTextSpeedDown() =>
        _textSpeedIndex = (_textSpeedIndex - 1 + TextSpeedPresets.Length) % TextSpeedPresets.Length;

    public static void IncreaseMusicVolume(float amount = 0.1f)
    {
        MusicVolume = Math.Min(1f, MusicVolume + amount);
        AudioManager.PlaySfx("Assets/Audio/820348__bryansaraiva__typewriter-key-press-01.wav");
    }

    public static void DecreaseMusicVolume(float amount = 0.1f)
    {
        MusicVolume = Math.Max(0f, MusicVolume - amount);
        AudioManager.PlaySfx("Assets/Audio/820348__bryansaraiva__typewriter-key-press-01.wav");
    }

    public static void IncreaseTypewriterVolume(float amount = 0.1f)
    {
        TypewriterVolume = Math.Min(1f, TypewriterVolume + amount);
        if (TypewriterSoundEnabled)
            AudioManager.PlaySfx("Assets/Audio/820348__bryansaraiva__typewriter-key-press-01.wav");
    }

    public static void DecreaseTypewriterVolume(float amount = 0.1f)
    {
        TypewriterVolume = Math.Max(0f, TypewriterVolume - amount);
        if (TypewriterSoundEnabled)
            AudioManager.PlaySfx("Assets/Audio/820348__bryansaraiva__typewriter-key-press-01.wav");
    }

    public static void ToggleTypewriterSound() => TypewriterSoundEnabled = !TypewriterSoundEnabled;
    public static void ToggleSkipTypewriter() => SkipTypewriterEnabled = !SkipTypewriterEnabled;

    public static void CycleLanguage()
    {
        var values = Enum.GetValues<GameLanguage>();
        int current = (int)Language;
        Language = values[(current + 1) % values.Length];
        Loc.Reload();
    }
}
