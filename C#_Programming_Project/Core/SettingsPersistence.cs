using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace C__Programming_Project;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                                      SETTINGS PERSISTENCE                                                                                                  ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

internal static class SettingsPersistence
{
    private const string SettingsFileName = "settings.yaml";
    private static readonly string SettingsPath = Path.Combine(AppContext.BaseDirectory, SettingsFileName);

    private static readonly ISerializer Serializer = new SerializerBuilder()
        .WithNamingConvention(CamelCaseNamingConvention.Instance)
        .Build();

    private static readonly IDeserializer Deserializer = new DeserializerBuilder()
        .WithNamingConvention(CamelCaseNamingConvention.Instance)
        .IgnoreUnmatchedProperties()
        .Build();

    private class SettingsData
    {
        public int TextSpeedIndex { get; set; } = 2;
        public bool SkipTypewriterEnabled { get; set; } = true;
        public float MusicVolume { get; set; } = 0.5f;
        public float TypewriterVolume { get; set; } = 0.25f;
        public bool TypewriterSoundEnabled { get; set; } = true;
        public string Language { get; set; } = "English";
    }

    public static void Load()
    {
        if (!File.Exists(SettingsPath)) return;

        try
        {
            string yaml = File.ReadAllText(SettingsPath);
            var data = Deserializer.Deserialize<SettingsData>(yaml);
            if (data == null) return;

            Settings.TextSpeedIndex = data.TextSpeedIndex;
            Settings.SkipTypewriterEnabled = data.SkipTypewriterEnabled;
            Settings.MusicVolume = data.MusicVolume;
            Settings.TypewriterVolume = data.TypewriterVolume;
            Settings.TypewriterSoundEnabled = data.TypewriterSoundEnabled;

            if (Enum.TryParse<GameLanguage>(data.Language, true, out var lang))
            {
                Settings.Language = lang;
                Loc.Reload();
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"[SettingsPersistence] Failed to load settings: {ex.Message}");
        }
    }

    public static void Save()
    {
        try
        {
            var data = new SettingsData
            {
                TextSpeedIndex = Settings.TextSpeedIndex,
                SkipTypewriterEnabled = Settings.SkipTypewriterEnabled,
                MusicVolume = Settings.MusicVolume,
                TypewriterVolume = Settings.TypewriterVolume,
                TypewriterSoundEnabled = Settings.TypewriterSoundEnabled,
                Language = Settings.Language.ToString()
            };

            string yaml = $"# Naivia New Dawn - User Settings\n# Last saved: {DateTime.Now:yyyy-MM-dd HH:mm:ss}\n\n{Serializer.Serialize(data)}";

            string tempPath = SettingsPath + ".tmp";
            File.WriteAllText(tempPath, yaml);
            File.Move(tempPath, SettingsPath, overwrite: true);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"[SettingsPersistence] Failed to save settings: {ex.Message}");
        }
    }
}
