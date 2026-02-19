namespace C__Programming_Project;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                                             GAME CONFIGURATION                                                                                             ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

public static class GameConfiguration
{
    // ──────────────────────────────────────────────────────── Audio ───────────────────────────────────────────────────────────

    public const float DEFAULT_MUSIC_VOLUME = 0.5f;
    public const float DEFAULT_SFX_VOLUME = 0.25f;
    public const int MAX_CONCURRENT_SFX = 5;
    public const int SONG_TRANSITION_DELAY_MS = 100;
    public const int SFX_PLAYBACK_TIMEOUT_SECONDS = 10;
    public const bool TYPEWRITER_SOUND_ENABLED = true;

    public static readonly string[] TYPEWRITER_SOUND_PATHS =
    [
        "Assets/Audio/820348__bryansaraiva__typewriter-key-press-01.wav",
        "Assets/Audio/820349__bryansaraiva__typewriter-key-press-02.wav",
        "Assets/Audio/820350__bryansaraiva__typewriter-key-press-03.wav",
        "Assets/Audio/820351__bryansaraiva__typewriter-key-press-04.wav",
        "Assets/Audio/820352__bryansaraiva__typewriter-key-press-05.wav",
        "Assets/Audio/820353__bryansaraiva__typewriter-key-press-06.wav"
    ];

    // Pitch: 0 = original, 12 = one octave lower. 15 gives a warm mechanical click.
    public const int TYPEWRITER_PITCH_SHIFT_SEMITONES = 15;
    public const int TYPEWRITER_PITCH_VARIATION = 3;       // ± semitones random
    public const float TYPEWRITER_VOLUME_VARIATION = 0.3f; // ± 30% volume per click

    // ───────────────────────────────────────────────────────── Input ──────────────────────────────────────────────────────────

    public const int UI_REFRESH_RATE_FPS = 60;
    public const int INPUT_POLL_INTERVAL_MS = 1000 / UI_REFRESH_RATE_FPS;  // ~16ms
    public const int TYPEWRITER_REFRESH_INTERVAL_MS = 35;
    public const int TYPEWRITER_SOUND_THROTTLE_MS = 80;
    public const int TYPEWRITER_TIMING_VARIATION_MS = 30;
    public const float TYPEWRITER_SPACE_SKIP_CHANCE = 0.7f;
    public const float TYPEWRITER_EMPHASIS_CHANCE = 0.15f;
    public const float TYPEWRITER_EMPHASIS_MULTIPLIER = 1.5f;
    public const int TIMER_DISPLAY_REFRESH_MS = 1000;

    // ──────────────────────────────────────────────────────── Notebook ────────────────────────────────────────────────────────

    public const int MAX_NOTEBOOK_CHARS = 10000;
    public const int MAX_NOTEBOOK_ENTRIES = 1000;
    public const int NOTEBOOK_CHAPTERS_PER_ACT = 3;
    public const int NOTEBOOK_MAX_WORDS_PER_CHAPTER = 200;
    public const int NOTEBOOK_MAX_ACTS = 10;

    // ───────────────────────────────────────────────────────── Save System ─────────────────────────────────────────────────────────────

    public const int MIN_SAVE_SLOT = 1;
    public const int MAX_SAVE_SLOT = 9;
    public const int MAX_SAVE_FILE_SIZE = 10_000_000;
    public const int MAX_QUESTS_PER_SAVE = 500;
    public const int MAX_TEAM_SIZE = 4;
    public const int MAX_NOTEBOOK_ENTRIES_SAVE = 1000;
    public const string SAVE_FOLDER_PATH = "Saves";
    public const string AUDIO_FOLDER_PATH = "Assets/Audio";
    public const int MAX_PLAYER_NOTE_LENGTH = 10000;
    public const int MAX_PLAYER_NAME_LENGTH = 100;
    public const int MAX_STORY_PROGRESS = 10000;
    public const int MAX_QUEST_TITLE_LENGTH = 200;
    public const int MAX_QUEST_DESCRIPTION_LENGTH = 2000;
    public const int MAX_TEAM_MEMBER_NAME_LENGTH = 100;
    public const int MAX_TEAM_MEMBER_AGE = 1000;

    // ────────────────────────────────────────────────────────── UI Layout ──────────────────────────────────────────────────────────────

    public const int MIN_CONSOLE_WIDTH = 80;
    public const int MIN_CONSOLE_HEIGHT = 24;
    public const int PROMPT_REGION_HEIGHT = 5;
    public const int RIGHT_PANEL_WIDTH_PERCENT = 30;
    public const int BOTTOM_PANEL_HEIGHT_PERCENT = 25;

    // ──────────────────────────────────────────────────────── Screen Effects ───────────────────────────────────────────────────────────

    public const int DEFAULT_SHAKE_INTENSITY = 15;
    public const int DEFAULT_SHAKE_DURATION_MS = 500;
    public const int DRAMATIC_SHAKE_INTENSITY = 30;
    public const int DRAMATIC_SHAKE_DURATION_MS = 1000;
    public const int MAX_SHAKE_INTENSITY = 100;
    public const int MAX_SHAKE_DURATION_MS = 5000;
    public const int SHAKE_UPDATE_INTERVAL_MS = 20;

    // ───────────────────────────────────────────────────────── Title Screen ────────────────────────────────────────────────────────────

    public const int SPLASH_DURATION_MS = 3000;
    public const int MENU_PANEL_WIDTH = 30;
    public const int CURSOR_ANIMATION_DELAY_MS = 180;

    // ─────────────────────────────────────────────────────── Progression ────────────────────────────────────────────────────────

    public const int BASE_XP = 100;
    public const float XP_GROWTH_EXPONENT = 1.5f;
    public const int MAX_CHARACTER_LEVEL = 50;
    public const double INJURED_THRESHOLD = 0.5;

    // ──────────────────────────────────────────────────────── Combat ────────────────────────────────────────────────────────────

    public const int MIN_DAMAGE = 1;
    public const float DEFENSE_REDUCTION_MULTIPLIER = 0.5f;
    public const float CRITICAL_DAMAGE_MULTIPLIER = 1.5f;
    public const float BASE_CRITICAL_CHANCE = 0.05f;

    // d20 system
    public const int D20_MIN = 1;
    public const int D20_MAX = 20;
    public const int D20_CRITICAL_MISS = 1;
    public const int D20_CRITICAL_HIT = 20;
    public const int KNOWLEDGE_BONUS_PER_LEVEL = 2;
    public const int MAX_KNOWLEDGE_LEVEL = 5;
    public const int ADVANTAGE_BONUS = 5;
    public const int DISADVANTAGE_PENALTY = 5;
    public const int BASE_ATTACK_DC = 10;

    // ───────────────────────────────────────────────────────── Misc ────────────────────────────────────────────────────────

    public const int NARRATIVE_WRAP_PADDING = 4;
    public const int NOTEBOOK_PREVIEW_LENGTH = 100;

    // ────────────────────────────────────────────────────────── Debug ─────────────────────────────────────────────────────────

#if DEBUG
    // Set to a scene ID to skip straight there, or null for normal start
    public const string? DEBUG_START_SCENE = null;
#else
    public const string? DEBUG_START_SCENE = null;
#endif
}
