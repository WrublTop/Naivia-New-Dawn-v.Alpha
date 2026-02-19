using C__Programming_Project;

namespace C__Programming_Project.GameSystems.Stats;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                          CHARACTER STATS                                                                                                                   ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

/// <summary>
/// Core character statistics system for Narrative RPG (Vigor/Insight/Resolve).
/// Implements IStatsProvider for polymorphism.
/// </summary>
public sealed class CharacterStats : IStatsProvider
{
    // ──────────────────────────────────────────────────────── Base Constants ───────────────────────────────────────────────────────────

    public const int BASE_VIGOR = 1;
    public const int BASE_INSIGHT = 1;
    public const int BASE_RESOLVE = 1;
    public const int BASE_HP_FLAT = 40;
    public const int HP_PER_VIGOR = 12;

    // ──────────────────────────────────────────────────────── Backing Fields ──────────────────────────────────────────────────────────

    private int _level = 1;
    private int _experience = 0;
    private int _currentHP;
    private int _cachedMaxHP; 
    
    private int _vigor;
    private int _insight;
    private int _resolve;

    // ─────────────────────────────────────────────────────── Public Properties ────────────────────────────────────────────────────────

    /// <summary>Character level. Clamped between 1 and MAX_CHARACTER_LEVEL.</summary>
    public int Level
    {
        get => _level;
        set => _level = Math.Clamp(value, 1, GameConfiguration.MAX_CHARACTER_LEVEL);
    }

    /// <summary>Current experience points. Cannot be negative.</summary>
    public int Experience
    {
        get => _experience;
        set => _experience = Math.Max(0, value);
    }

    /// <summary>Maximum HP calculated from Vigor: 40 + (Vigor * 12).</summary>
    public int MaxHP
    {
        get => _cachedMaxHP;
        private set => _cachedMaxHP = value;
    }

    /// <summary>Current HP. Clamped between 0 and MaxHP.</summary>
    public int CurrentHP
    {
        get => _currentHP;
        set => _currentHP = Math.Clamp(value, 0, MaxHP);
    }

    /// <summary>Physical health, strength, endurance, reflexes.</summary>
    public int Vigor
    {
        get => _vigor;
        set 
        {
            _vigor = Math.Max(1, value); // Minimum 1
            RecalculateMaxHP();
        }
    }

    /// <summary>Knowledge, analysis, perception, pattern recognition.</summary>
    public int Insight
    {
        get => _insight;
        set => _insight = Math.Max(1, value);
    }

    /// <summary>Mental resistance, willpower, composure.</summary>
    public int Resolve
    {
        get => _resolve;
        set => _resolve = Math.Max(1, value);
    }

    /// <summary>Calculated XP required to reach next level.</summary>
    public int XPToNextLevel => CalculateXPRequired(Level);

    /// <summary>Returns true if character is alive (CurrentHP > 0).</summary>
    public bool IsAlive => CurrentHP > 0;

    /// <summary>Returns true if character is injured (CurrentHP &lt;= 50% of MaxHP).</summary>
    public bool IsInjured => CurrentHP <= MaxHP * 0.5f;

    // ────────────────────────────────────────────────────────── Constructors ──────────────────────────────────────────────────────────

    /// <summary>
    /// Parameterless constructor for YAML deserialization.
    /// </summary>
    public CharacterStats()
    {
        _level = 1;
        _experience = 0;
        _vigor = 1;
        _insight = 1;
        _resolve = 1;
        RecalculateMaxHP();
        _currentHP = _cachedMaxHP;
    }

    /// <summary>
    /// Standard constructor with validation.
    /// </summary>
    public CharacterStats(int level, int experience, int vigor, int insight, int resolve)
    {
        Level = level;
        Experience = experience;
        Vigor = vigor;
        Insight = insight;
        Resolve = resolve;
        RecalculateMaxHP();
        CurrentHP = MaxHP;
    }

    // ────────────────────────────────────────────────────── XP Progression ────────────────────────────────────────────────────────

    public static int CalculateXPRequired(int level)
    {
        if (level < 1) level = 1;
        if (level > GameConfiguration.MAX_CHARACTER_LEVEL) level = GameConfiguration.MAX_CHARACTER_LEVEL;

        return (int)(GameConfiguration.BASE_XP * Math.Pow(level, GameConfiguration.XP_GROWTH_EXPONENT));
    }

    // ─────────────────────────────────────────────────────── Stat Recalculation ───────────────────────────────────────────────────────

    private void RecalculateMaxHP()
    {
        int oldMax = _cachedMaxHP;
        _cachedMaxHP = BASE_HP_FLAT + (Vigor * HP_PER_VIGOR);
        
        if (oldMax > 0 && _cachedMaxHP != oldMax)
        {
            double ratio = (double)CurrentHP / oldMax;
            CurrentHP = (int)(_cachedMaxHP * ratio);
        }
        else if (oldMax == 0)
        {
            CurrentHP = _cachedMaxHP;
        }
    }

    /// <summary>
    /// Recalculates stats based on base values and equipment.
    /// </summary>
    public void RecalculateStats(List<Equipment.Equipment>? equippedItems = null)
    {
        int effectiveVigor = Vigor;
        
        if (equippedItems != null)
        {
            foreach (var item in equippedItems)
            {
                effectiveVigor += item.VigorBonus;
            }
        }
        
        int oldMax = _cachedMaxHP;
        _cachedMaxHP = BASE_HP_FLAT + (effectiveVigor * HP_PER_VIGOR);
        
        if (equippedItems != null)
        {
             foreach (var item in equippedItems)
            {
                _cachedMaxHP += item.HPBonus;
            }
        }

        if (oldMax > 0 && _cachedMaxHP != oldMax)
        {
            double ratio = (double)CurrentHP / oldMax;
            CurrentHP = (int)(_cachedMaxHP * ratio);
        }
        else if (oldMax == 0)
        {
            CurrentHP = _cachedMaxHP;
        }
    }

    /// <summary>
    /// Calculates the d20 modifier for a given stat value.
    /// </summary>
    public int GetModifier(int statValue)
    {
        if (statValue <= 2) return -2;
        if (statValue <= 4) return -1;
        if (statValue <= 6) return 0;
        if (statValue <= 8) return 1;
        if (statValue <= 10) return 2;
        if (statValue <= 12) return 3;
        return 4; // 13-14+
    }

    /// <summary>
    /// Gets the current narrative health state based on HP percentage.
    /// </summary>
    public HealthState GetHealthState()
    {
        if (CurrentHP <= 0) return HealthState.Dead;
        
        double percent = (double)CurrentHP / MaxHP;
        
        if (percent >= 0.85) return HealthState.Intact;
        if (percent >= 0.65) return HealthState.Scratched;
        if (percent >= 0.45) return HealthState.Injured;
        if (percent >= 0.25) return HealthState.Wounded;
        if (percent >= 0.10) return HealthState.Critical;
        
        return HealthState.Dying;
    }

    // ──────────────────────────────────────────────────────── Helper Methods ──────────────────────────────────────────────────────────

    public bool AddExperience(int amount)
    {
        if (amount < 0) return false;
        if (Level >= GameConfiguration.MAX_CHARACTER_LEVEL) return false;

        Experience += amount;
        bool leveledUp = false;

        while (Experience >= XPToNextLevel && Level < GameConfiguration.MAX_CHARACTER_LEVEL)
        {
            Experience -= XPToNextLevel;
            Level++;
            leveledUp = true;
        }

        return leveledUp;
    }

    public void Heal(int amount)
    {
        if (amount < 0) return;
        CurrentHP = Math.Min(CurrentHP + amount, MaxHP);
    }

    public void TakeDamage(int amount)
    {
        if (amount < 0) return;
        CurrentHP = Math.Max(CurrentHP - amount, 0);
    }

    public void FullHeal()
    {
        CurrentHP = MaxHP;
    }
}