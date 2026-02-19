using System.Diagnostics;

namespace C__Programming_Project;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                                                  UI STATE                                                                                                  ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

internal static class UIState
{
    // ──────────────────────────────────────────────────────── Game Session Timer ────────────────────────────────────────────────────────

    private static readonly Stopwatch GameTimer = new();
    private static Task? _timerUpdateTask;
    private static CancellationTokenSource? _timerCts;
    private static string _lastFormattedTime = "00:00:00";
    private static readonly object _timerLock = new();
    private static long _restoredOffsetTicks = 0;

    public static string FormattedElapsedTime
    {
        get
        {
            var elapsed = GameTimer.Elapsed + TimeSpan.FromTicks(_restoredOffsetTicks);
            return $"{(int)elapsed.TotalHours:D2}:{elapsed.Minutes:D2}:{elapsed.Seconds:D2}";
        }
    }

    public static long ElapsedSeconds => (long)(GameTimer.Elapsed + TimeSpan.FromTicks(_restoredOffsetTicks)).TotalSeconds;
    public static bool IsTimerRunning => GameTimer.IsRunning;
    public static event Action? OnTimerTick;

    public static void StartTimer()
    {
        lock (_timerLock)
        {
            if (!GameTimer.IsRunning)
            {
                GameTimer.Start();
                StartTimerUpdateTask();
            }
        }
    }

    public static void PauseTimer()
    {
        lock (_timerLock)
        {
            if (GameTimer.IsRunning)
            {
                GameTimer.Stop();
                StopTimerUpdateTask();
            }
        }
    }

    public static void ResumeTimer()
    {
        lock (_timerLock)
        {
            if (!GameTimer.IsRunning)
            {
                GameTimer.Start();
                StartTimerUpdateTask();
            }
        }
    }

    public static void StopTimer()
    {
        lock (_timerLock)
        {
            GameTimer.Stop();
            StopTimerUpdateTask();
        }
    }

    public static void ResetTimer()
    {
        lock (_timerLock)
        {
            GameTimer.Reset();
            _restoredOffsetTicks = 0;
            _lastFormattedTime = "00:00:00";
        }
    }

    public static void RestoreTimer(long elapsedSeconds)
    {
        lock (_timerLock)
        {
            bool wasRunning = GameTimer.IsRunning;
            if (wasRunning) { GameTimer.Stop(); StopTimerUpdateTask(); }

            GameTimer.Reset();
            _restoredOffsetTicks = TimeSpan.FromSeconds(elapsedSeconds).Ticks;

            if (wasRunning)
            {
                GameTimer.Start();
                StartTimerUpdateTask();
            }

            _lastFormattedTime = FormatTimeSpan(TimeSpan.FromSeconds(elapsedSeconds));
        }
    }

    private static string FormatTimeSpan(TimeSpan ts) =>
        $"{(int)ts.TotalHours:D2}:{ts.Minutes:D2}:{ts.Seconds:D2}";

    private static void StartTimerUpdateTask()
    {
        StopTimerUpdateTask();
        _timerCts = new CancellationTokenSource();

        _timerUpdateTask = Task.Run(async () =>
        {
            try
            {
                await Task.Delay(100, _timerCts.Token);
                while (!_timerCts.Token.IsCancellationRequested)
                {
                    await Task.Delay(1000, _timerCts.Token);
                    string currentTime = FormattedElapsedTime;

                    bool shouldTick;
                    lock (_timerLock)
                    {
                        shouldTick = currentTime != _lastFormattedTime;
                        if (shouldTick)
                            _lastFormattedTime = currentTime;
                    }

                    // Invoke outside lock - render ops can be slow
                    if (shouldTick)
                    {
                        try { OnTimerTick?.Invoke(); }
                        catch (Exception ex) { Console.Error.WriteLine($"[UIState] Timer tick error: {ex.Message}"); }
                    }
                }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex) { Console.Error.WriteLine($"[UIState] Timer task error: {ex.Message}"); }
        }, _timerCts.Token);
    }

    private static void StopTimerUpdateTask()
    {
        if (_timerCts != null)
        {
            _timerCts.Cancel();
            try { _timerCts.Dispose(); } catch { }
            _timerCts = null;
        }

        if (_timerUpdateTask != null)
        {
            try { _timerUpdateTask.Wait(TimeSpan.FromMilliseconds(200)); }
            catch { }
            _timerUpdateTask = null;
        }
    }

    // ──────────────────────────────────────────────────────── Notifications ────────────────────────────────────────────────────────

    private static readonly Queue<LevelUpNotification> PendingLevelUps = new();
    private static readonly Queue<string> PendingMessages = new();

    public sealed class LevelUpNotification(string characterName, int oldLevel, int newLevel)
    {
        public string CharacterName { get; } = characterName;
        public int OldLevel { get; } = oldLevel;
        public int NewLevel { get; } = newLevel;
        public DateTime CreatedAt { get; } = DateTime.Now;
        public string GetDisplayText() => $"LEVEL UP! {CharacterName}: {OldLevel} -> {NewLevel}";
    }

    public static bool HasPendingLevelUps => PendingLevelUps.Count > 0;
    public static int PendingLevelUpCount => PendingLevelUps.Count;

    public static void QueueLevelUp(string name, int oldLvl, int newLvl) =>
        PendingLevelUps.Enqueue(new LevelUpNotification(name, oldLvl, newLvl));

    public static void QueueLevelUps(IEnumerable<(string name, int oldLevel, int newLevel)> levelUps)
    {
        foreach (var (name, old, @new) in levelUps)
            QueueLevelUp(name, old, @new);
    }

    public static LevelUpNotification? DequeueLevelUp() =>
        PendingLevelUps.Count > 0 ? PendingLevelUps.Dequeue() : null;

    public static LevelUpNotification? PeekLevelUp() =>
        PendingLevelUps.Count > 0 ? PendingLevelUps.Peek() : null;

    public static void ClearLevelUps() => PendingLevelUps.Clear();

    public static bool HasPendingMessages => PendingMessages.Count > 0;

    public static void QueueMessage(string message)
    {
        if (!string.IsNullOrWhiteSpace(message))
            PendingMessages.Enqueue(message);
    }

    public static string? DequeueMessage() =>
        PendingMessages.Count > 0 ? PendingMessages.Dequeue() : null;

    public static void ClearMessages() => PendingMessages.Clear();

    // ──────────────────────────────────────────────────────── Reset ─────────────────────────────────────────────────────────────

    public static void Reset()
    {
        ClearLevelUps();
        ClearMessages();
        ResetTimer();
        StartTimer();
    }
}
