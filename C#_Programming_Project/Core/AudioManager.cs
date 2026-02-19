using NAudio.Wave;

namespace C__Programming_Project;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                                                    AUDIO MANAGER                                                                                           ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

internal static class AudioManager
{
    // ──────────────────────────────────────────────────────────── Fields ────────────────────────────────────────────────────────────

    private static IWavePlayer? _musicPlayer;
    private static AudioFileReader? _musicReader;
    private static EventHandler<StoppedEventArgs>? _playbackStoppedHandler;
    private static float _musicVolume = GameConfiguration.DEFAULT_MUSIC_VOLUME;
    private static float _sfxVolume = GameConfiguration.DEFAULT_SFX_VOLUME;
    private static bool _isMuted;
    private static bool _initialized;

    private static readonly Random Rng = new();
    private static string[] _playlist = [];
    private static int _lastSongIndex = -1;

    private static readonly SemaphoreSlim SfxSemaphore = new(GameConfiguration.MAX_CONCURRENT_SFX, GameConfiguration.MAX_CONCURRENT_SFX);

    // ─────────────────────────────────────────────────────────── Properties ─────────────────────────────────────────────────────────

    public static float MusicVolume
    {
        get => _musicVolume;
        set
        {
            _musicVolume = Math.Clamp(value, 0f, 1f);
            if (_musicReader != null && !_isMuted) _musicReader.Volume = _musicVolume;
        }
    }

    public static float SfxVolume
    {
        get => _sfxVolume;
        set => _sfxVolume = Math.Clamp(value, 0f, 1f);
    }

    public static bool IsMuted
    {
        get => _isMuted;
        set
        {
            _isMuted = value;
            if (_musicReader != null) _musicReader.Volume = _isMuted ? 0f : _musicVolume;
        }
    }

    // ────────────────────────────────────────────────────────── Init ──────────────────────────────────────────────────────

    public static void Initialize()
    {
        if (_initialized) return;
        try
        {
            using var tempPlayer = new WaveOutEvent();
            _initialized = true;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"[AudioManager] Init failed: {ex.Message}");
            _initialized = false;
        }
    }

    // ────────────────────────────────────────────────────────── Path Resolution ─────────────────────────────────────────────────────────

    private static string ResolvePath(string path)
    {
        if (string.IsNullOrWhiteSpace(path)) return path;
        if (Path.IsPathRooted(path)) return path;

        string baseDir = AppContext.BaseDirectory;
        string normalized = path.Replace('/', Path.DirectorySeparatorChar);

        string candidate = Path.GetFullPath(Path.Combine(baseDir, normalized));
        if (File.Exists(candidate) || Directory.Exists(candidate)) return candidate;

        // Fallback: "Assets/Audio/foo.wav" -> try "Audio/foo.wav" next to exe
        var parts = normalized.Split(new[] { Path.DirectorySeparatorChar }, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length >= 2 && parts[0].Equals("Assets", StringComparison.OrdinalIgnoreCase) &&
            parts[1].Equals("Audio", StringComparison.OrdinalIgnoreCase))
        {
            string trimmed = Path.Combine(parts.Skip(2).ToArray());
            string fallback = Path.GetFullPath(Path.Combine(baseDir, "Audio", trimmed));
            if (File.Exists(fallback) || Directory.Exists(fallback)) return fallback;
        }

        return candidate;
    }

    // ──────────────────────────────────────────────────────────── Playlist ────────────────────────────────────────────────────────────

    public static void StartPlaylist(string folderPath)
    {
        folderPath = ResolvePath(folderPath);
        if (!Directory.Exists(folderPath)) return;

        _playlist = Directory.GetFiles(folderPath, "*.*")
            .Where(f => f.EndsWith(".mp3", StringComparison.OrdinalIgnoreCase) ||
                        f.EndsWith(".wav", StringComparison.OrdinalIgnoreCase))
            .ToArray();

        if (_playlist.Length > 0)
        {
            _lastSongIndex = -1;
            PlayNextSong();
        }
    }

    private static void PlayNextSong()
    {
        if (_playlist.Length == 0) return;

        int nextIndex = _playlist.Length == 1 ? 0 : PickDifferentIndex();
        _lastSongIndex = nextIndex;

        PlaySongInternal(_playlist[nextIndex]);
    }

    private static int PickDifferentIndex()
    {
        int index;
        do { index = Rng.Next(_playlist.Length); }
        while (index == _lastSongIndex);
        return index;
    }

    private static void PlaySongInternal(string filePath)
    {
        filePath = ResolvePath(filePath);
        if (!File.Exists(filePath))
        {
            Console.Error.WriteLine($"[AudioManager] Missing: {filePath}");
            return;
        }

        try
        {
            StopMusic();

            _musicReader = new AudioFileReader(filePath) { Volume = _isMuted ? 0f : _musicVolume };
            _musicPlayer = new WaveOutEvent();
            _musicPlayer.Init(_musicReader);

            _playbackStoppedHandler = (_, _) => Task.Run(() =>
            {
                Thread.Sleep(GameConfiguration.SONG_TRANSITION_DELAY_MS);
                PlayNextSong();
            });
            _musicPlayer.PlaybackStopped += _playbackStoppedHandler;
            _musicPlayer.Play();
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"[AudioManager] Failed to play '{filePath}': {ex.Message}");
            StopMusic();
        }
    }

    // ─────────────────────────────────────────────────────── Music Controls ─────────────────────────────────────────────────────────

    public static void StopMusic()
    {
        try
        {
            if (_musicPlayer != null)
            {
                if (_playbackStoppedHandler != null)
                {
                    _musicPlayer.PlaybackStopped -= _playbackStoppedHandler;
                    _playbackStoppedHandler = null;
                }
                _musicPlayer.Stop();
                _musicPlayer.Dispose();
            }
            _musicReader?.Dispose();
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"[AudioManager] Error during music stop: {ex.Message}");
        }
        finally
        {
            _musicPlayer = null;
            _musicReader = null;
        }
    }

    public static void PauseMusic() => _musicPlayer?.Pause();
    public static void ResumeMusic() => _musicPlayer?.Play();

    // ─────────────────────────────────────────────────────── SFX ──────────────────────────────────────────────────────────

    public static void PlaySfx(String filePath)
    {
        filePath = ResolvePath(filePath);
        if (_isMuted || !File.Exists(filePath)) return;

        _ = PlaySfxInternal(filePath, _sfxVolume);
    }

    public static void PlaySfxWithSpeed(string filePath, float speedMultiplier = 1.0f)
    {
        filePath = ResolvePath(filePath);
        if (_isMuted || !File.Exists(filePath)) return;

        float clampedSpeed = Math.Clamp(speedMultiplier, 0.05f, 4.0f);

        Task.Run(async () =>
        {
            if (!await SfxSemaphore.WaitAsync(0)) return;

            EventHandler<StoppedEventArgs>? stoppedHandler = null;
            try
            {
                using var reader = new AudioFileReader(filePath) { Volume = _sfxVolume };
                int targetSampleRate = Math.Clamp(
                    (int)(reader.WaveFormat.SampleRate * clampedSpeed), 4000, 192000);

                var resampler = new NAudio.Wave.SampleProviders.WdlResamplingSampleProvider(reader, targetSampleRate);

                using var player = new WaveOutEvent();
                player.Init(resampler);
                player.Play();

                var tcs = new TaskCompletionSource<bool>();
                stoppedHandler = (_, _) => tcs.TrySetResult(true);
                player.PlaybackStopped += stoppedHandler;

                int timeout = Math.Clamp((int)(GameConfiguration.SFX_PLAYBACK_TIMEOUT_SECONDS / clampedSpeed), 1, 60);
                await tcs.Task.WaitAsync(TimeSpan.FromSeconds(timeout));

                if (stoppedHandler != null)
                    player.PlaybackStopped -= stoppedHandler;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[AudioManager] SFX error (speed={speedMultiplier:F2}): {ex.Message}");
                if (ex.InnerException != null)
                    Console.Error.WriteLine($"[AudioManager] Inner: {ex.InnerException.Message}");
            }
            finally
            {
                SfxSemaphore.Release();
            }
        });
    }

    /// <summary>Play SFX with pitch shifted down by semitones.</summary>
    public static void PlaySfxWithPitchShift(string filePath, int semitonesDown = 0, float volumeMultiplier = 1.0f)
    {
        filePath = ResolvePath(filePath);
        if (_isMuted || !File.Exists(filePath) || semitonesDown < 0) return;

        Task.Run(async () =>
        {
            if (!await SfxSemaphore.WaitAsync(0)) return;

            EventHandler<StoppedEventArgs>? stoppedHandler = null;
            try
            {
                double pitchRatio = Math.Pow(2.0, -semitonesDown / 12.0);
                float finalVolume = Math.Clamp(_sfxVolume * volumeMultiplier, 0f, 1f);

                using var reader = new AudioFileReader(filePath) { Volume = finalVolume };

                int fakeSampleRate = Math.Clamp(
                    (int)(reader.WaveFormat.SampleRate / pitchRatio), 4000, 192000);
                var pitchShifted = new PitchShiftingSampleProvider(reader, fakeSampleRate);

                using var player = new WaveOutEvent();
                player.Init(pitchShifted);
                player.Play();

                var tcs = new TaskCompletionSource<bool>();
                stoppedHandler = (_, _) => tcs.TrySetResult(true);
                player.PlaybackStopped += stoppedHandler;

                int timeout = Math.Clamp((int)(GameConfiguration.SFX_PLAYBACK_TIMEOUT_SECONDS / pitchRatio), 1, 120);
                await tcs.Task.WaitAsync(TimeSpan.FromSeconds(timeout));

                if (stoppedHandler != null)
                    player.PlaybackStopped -= stoppedHandler;
            }
            catch { }
            finally
            {
                SfxSemaphore.Release();
            }
        });
    }

    // Common SFX playback with semaphore gating
    private static Task PlaySfxInternal(string filePath, float volume)
    {
        return Task.Run(async () =>
        {
            if (!await SfxSemaphore.WaitAsync(0)) return;

            EventHandler<StoppedEventArgs>? stoppedHandler = null;
            try
            {
                using var reader = new AudioFileReader(filePath) { Volume = volume };
                using var player = new WaveOutEvent();
                player.Init(reader);
                player.Play();

                var tcs = new TaskCompletionSource<bool>();
                stoppedHandler = (_, _) => tcs.TrySetResult(true);
                player.PlaybackStopped += stoppedHandler;

                await tcs.Task.WaitAsync(TimeSpan.FromSeconds(GameConfiguration.SFX_PLAYBACK_TIMEOUT_SECONDS));

                if (stoppedHandler != null)
                    player.PlaybackStopped -= stoppedHandler;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[AudioManager] SFX error: {ex.Message}");
            }
            finally
            {
                SfxSemaphore.Release();
            }
        });
    }

    // ─────────────────────────────────────────────────── Pitch Shift Provider ────────────────────────────────────────────────────

    // Lies about sample rate to trick NAudio into playing at a different speed
    private class PitchShiftingSampleProvider : NAudio.Wave.ISampleProvider
    {
        private readonly NAudio.Wave.ISampleProvider _source;
        private readonly NAudio.Wave.WaveFormat _waveFormat;

        public PitchShiftingSampleProvider(NAudio.Wave.ISampleProvider source, int fakeSampleRate)
        {
            _source = source;
            _waveFormat = NAudio.Wave.WaveFormat.CreateIeeeFloatWaveFormat(
                fakeSampleRate, source.WaveFormat.Channels);
        }

        public NAudio.Wave.WaveFormat WaveFormat => _waveFormat;
        public int Read(float[] buffer, int offset, int count) => _source.Read(buffer, offset, count);
    }

    // ────────────────────────────────────────────────────────── Shutdown ────────────────────────────────────────────────────────────

    public static void Shutdown()
    {
        _playlist = [];
        _lastSongIndex = -1;
        StopMusic();

        try { SfxSemaphore.Dispose(); }
        catch (Exception ex) { Console.Error.WriteLine($"[AudioManager] Shutdown error: {ex.Message}"); }
    }
}
