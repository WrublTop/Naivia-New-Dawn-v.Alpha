using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace C__Programming_Project;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                                           LOCALIZATION                                                                                                     ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

/// <summary>
/// Loads UI strings from YAML files in Assets/Lang/.
/// Narrative scene text is handled separately via per-language scene classes.
/// </summary>
public static class Loc
{
    // ────────────────────────────────────────────────────────── State ──────────────────────────────────────────────────────────────

    private static readonly IDeserializer Deserializer = new DeserializerBuilder()
        .WithNamingConvention(UnderscoredNamingConvention.Instance)
        .Build();

    private static Dictionary<string, string> _strings = new(StringComparer.OrdinalIgnoreCase);
    private static GameLanguage _loadedLanguage = GameLanguage.English;
    private static bool _loaded;

    // ────────────────────────────────────────────────────────── Public API ─────────────────────────────────────────────────────────

    /// <summary>Returns localized string by dot-notation key, or the key itself as fallback.</summary>
    public static string Get(string key)
    {
        EnsureLoaded();
        return _strings.TryGetValue(key, out var value) ? value : key;
    }

    /// <summary>Localized string with format args.</summary>
    public static string Format(string key, params object[] args)
    {
        string template = Get(key);
        try { return string.Format(template, args); }
        catch { return template; }
    }

    /// <summary>Force reload after changing Settings.Language.</summary>
    public static void Reload()
    {
        _loaded = false;
        _strings.Clear();
        EnsureLoaded();
    }

    public static GameLanguage CurrentLanguage => _loadedLanguage;

    // ────────────────────────────────────────────────────────── Loading ────────────────────────────────────────────────────────────

    private static void EnsureLoaded()
    {
        if (_loaded && _loadedLanguage == Settings.Language) return;

        _loadedLanguage = Settings.Language;
        _loaded = true;
        _strings.Clear();

        string langCode = _loadedLanguage switch
        {
            GameLanguage.Polish => "pl",
            _ => "en"
        };

        string path = Path.Combine("Assets", "Lang", $"{langCode}.yaml");

        // English is always loaded first as fallback
        string enPath = Path.Combine("Assets", "Lang", "en.yaml");
        LoadFile(enPath);

        if (langCode != "en")
            LoadFile(path);
    }

    private static void LoadFile(string path)
    {
        try
        {
            if (!File.Exists(path))
            {
                System.Diagnostics.Debug.WriteLine($"[Loc] Language file not found: {path}");
                return;
            }

            string yaml = File.ReadAllText(path);
            var root = Deserializer.Deserialize<Dictionary<string, object>>(yaml);
            if (root == null) return;

            FlattenDictionary(root, "", _strings);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[Loc] Error loading {path}: {ex.Message}");
        }
    }

    /// <summary>Flattens nested YAML into dot-notation keys.</summary>
    private static void FlattenDictionary(Dictionary<string, object> dict, string prefix, Dictionary<string, string> result)
    {
        foreach (var kvp in dict)
        {
            string key = string.IsNullOrEmpty(prefix) ? kvp.Key : $"{prefix}.{kvp.Key}";

            if (kvp.Value is Dictionary<object, object> nested)
            {
                var converted = new Dictionary<string, object>();
                foreach (var inner in nested)
                    converted[inner.Key?.ToString() ?? ""] = inner.Value;
                FlattenDictionary(converted, key, result);
            }
            else if (kvp.Value is string strValue)
            {
                result[key] = strValue;
            }
            else if (kvp.Value != null)
            {
                result[key] = kvp.Value.ToString() ?? "";
            }
        }
    }
}
