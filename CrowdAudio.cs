using System.Numerics;
using Raylib_cs;

namespace KachiKoshi;

enum CrowdCue { Strike, Win, Loss, Draw }

sealed class CrowdAudio : IDisposable
{
    readonly Music ambience;
    readonly Sound strike;
    readonly Sound win;
    readonly Sound loss;
    readonly Sound draw;
    readonly bool ready;
    bool resultPlayed;
    float strikeCooldown;

    public CrowdAudio()
    {
        Raylib.InitAudioDevice();
        ready = Raylib.IsAudioDeviceReady();
        if (!ready) return;

        string assets = Path.Combine(AppContext.BaseDirectory, "Assets");
        ambience = Raylib.LoadMusicStream(Path.Combine(assets, "tournament-crowd.wav"));
        ambience.Looping = true;
        strike = Raylib.LoadSound(Path.Combine(assets, "crowd-strike.wav"));
        win = Raylib.LoadSound(Path.Combine(assets, "crowd-win.wav"));
        loss = Raylib.LoadSound(Path.Combine(assets, "crowd-loss.wav"));
        draw = Raylib.LoadSound(Path.Combine(assets, "crowd-draw.wav"));
        Raylib.SetMusicVolume(ambience, .18f);
        Raylib.PlayMusicStream(ambience);
    }

    public void Update(PracticeScene scene, float deltaTime, bool strikeLanded)
    {
        if (!ready) return;

        Raylib.UpdateMusicStream(ambience);
        strikeCooldown = Math.Max(0, strikeCooldown - deltaTime);

        if (scene.Result is { } result)
        {
            if (!resultPlayed)
            {
                resultPlayed = true;
                StopReactions();
                var cue = DecisionCue(result);
                Sound response = cue switch
                {
                    CrowdCue.Win => win,
                    CrowdCue.Loss => loss,
                    CrowdCue.Draw => draw,
                    _ => throw new InvalidOperationException("A strike is not a bout decision.")
                };
                Raylib.SetSoundVolume(response, cue == CrowdCue.Loss ? .58f : .78f);
                Raylib.PlaySound(response);
            }
            return;
        }

        if (strikeLanded && strikeCooldown <= 0)
        {
            Raylib.StopSound(strike);
            Raylib.SetSoundVolume(strike, .48f);
            Raylib.PlaySound(strike);
            strikeCooldown = 1.6f;
        }
    }

    public void ResetBout()
    {
        if (!ready) return;

        StopReactions();
        Raylib.StopMusicStream(ambience);
        Raylib.PlayMusicStream(ambience);
        resultPlayed = false;
        strikeCooldown = 0;
    }

    public static CrowdCue DecisionCue(BoutResult result)
    {
        if (result.Player.HasValue && result.Opponent.HasValue) return CrowdCue.Draw;
        if (result.Player.HasValue) return CrowdCue.Loss;
        if (result.Opponent.HasValue) return CrowdCue.Win;
        throw new ArgumentException("A bout decision must contain at least one foul.", nameof(result));
    }

    void StopReactions()
    {
        Raylib.StopSound(strike);
        Raylib.StopSound(win);
        Raylib.StopSound(loss);
        Raylib.StopSound(draw);
    }

    public void Dispose()
    {
        if (!ready) return;
        StopReactions();
        Raylib.StopMusicStream(ambience);
        Raylib.UnloadMusicStream(ambience);
        Raylib.UnloadSound(strike);
        Raylib.UnloadSound(win);
        Raylib.UnloadSound(loss);
        Raylib.UnloadSound(draw);
        Raylib.CloseAudioDevice();
    }
}

static class CrowdAudioCheck
{
    public static int Run()
    {
        var playerFoul = new Foul(LossReason.FootOutside, Vector3.Zero);
        var opponentFoul = new Foul(LossReason.HandDown, Vector3.Zero);
        bool routing =
            CrowdAudio.DecisionCue(new(null, opponentFoul)) == CrowdCue.Win &&
            CrowdAudio.DecisionCue(new(playerFoul, null)) == CrowdCue.Loss &&
            CrowdAudio.DecisionCue(new(playerFoul, opponentFoul)) == CrowdCue.Draw;

        string assets = Path.Combine(AppContext.BaseDirectory, "Assets");
        string[] files = ["tournament-crowd.wav", "crowd-strike.wav", "crowd-win.wav", "crowd-loss.wav", "crowd-draw.wav"];
        bool valid = files.All(file => IsPlayableWave(Path.Combine(assets, file)));
        bool pass = routing && valid;
        Console.WriteLine($"{(pass ? "PASS" : "FAIL")} crowd audio: decision routing {routing}, WAV assets {valid}.");
        return pass ? 0 : 1;
    }

    static bool IsPlayableWave(string path)
    {
        if (!File.Exists(path)) return false;
        using var stream = File.OpenRead(path);
        Span<byte> header = stackalloc byte[44];
        if (stream.Read(header) != header.Length) return false;
        if (!header[..4].SequenceEqual("RIFF"u8) || !header.Slice(8, 4).SequenceEqual("WAVE"u8) ||
            !header.Slice(12, 4).SequenceEqual("fmt "u8) || !header.Slice(36, 4).SequenceEqual("data"u8))
            return false;

        int sampleRate = BitConverter.ToInt32(header.Slice(24, 4));
        int byteRate = BitConverter.ToInt32(header.Slice(28, 4));
        int dataBytes = BitConverter.ToInt32(header.Slice(40, 4));
        return sampleRate >= 16000 && byteRate > 0 && dataBytes > 0 &&
            stream.Length >= 44L + dataBytes && dataBytes / (double)byteRate >= .5;
    }
}
