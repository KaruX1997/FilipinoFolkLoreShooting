using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Every sound in the game (2026-12-13), from the user's packs in Assets/sound/:
//   - FantasyRPG SFX Lite: 23 sounds x 2 variants   -> GameAudio.Play(Sfx.X)
//   - Cozy nature ambience: 12 loops                 -> one ambience loop per room
//   - Boss Battle Music Vol. 2: 8 tracks             -> fight rooms (quiet loop), Elite (phase 1), Boss (phase 1, phase 2 at half HP)
// Lives on the RoomManager object; the clips are wired in the scene. Call from anywhere:
//   GameAudio.Play(Sfx.Hit);              GameAudio.Play(Sfx.Coin, 0.6f);
// RoomManager calls ForRoom after each room is built, EnemyHealth calls BossHalf, PlayerHealth calls Died.
public enum Sfx
{
    SwordSwing, Hit, Arrow, BowDraw, ShieldBlock, MonsterGrowl, Explosion, SwordClash, Levelup, ChestOpen, Pickup,
    Footstep, Coin, Potion, Door, Lightning, Teleport, Poison, FireSpell, IceSpell, Heal, MagicCast, Sparkle
}

public class GameAudio : MonoBehaviour
{
    [System.Serializable]
    public class Track
    {
        public string name;
        public AudioClip loop;          // the whole track as a loop (fight rooms)
        public AudioClip phase1;        // boss / elite phase 1 loop
        public AudioClip phase2Intro;   // plays once when the boss drops to half HP...
        public AudioClip phase2;        // ...then this loops
    }

    public AudioClip[] sfxClips;        // file names like sword_swing_01 -> Sfx.SwordSwing
    public AudioClip[] ambience;        // looked up by file name (forest-day, cave-drips, ...)
    public Track[] tracks;              // 1 Abyssal Tyrant ... 8 Bloodbound Fight (pack order)

    [Range(0f, 1f)] public float musicVolume = 0.55f;
    [Range(0f, 1f)] public float ambienceVolume = 0.45f;
    [Range(0f, 1f)] public float sfxVolume = 0.8f;

    public static GameAudio Instance { get; private set; }
    public static bool MusicOn { get => PlayerPrefs.GetInt("audio_music", 1) == 1; set => PlayerPrefs.SetInt("audio_music", value ? 1 : 0); }
    public static bool SoundOn { get => PlayerPrefs.GetInt("audio_sfx", 1) == 1; set => PlayerPrefs.SetInt("audio_sfx", value ? 1 : 0); }

    // Which track each stage uses (index into tracks, 0 = "1. Abyssal Tyrant").
    static readonly int[] StageTrack = { 6, 2, 3, 4, 0, 7, 5, 1, 2, 4, 7, 0 };
    // Ambience loop per stage, for its fight rooms, and for its camp.
    static readonly string[] StageAmbience = { "forest-day", "night-crickets", "meadow-wind", "cave-drips", "campfire", "campfire",
                                               "rain-light", "cave-drips", "winter-wind", "winter-wind", "rain-storm", "rain-storm" };
    static readonly string[] CampAmbience = { "campfire", "campfire", "campfire", "campfire", "campfire", "campfire",
                                              "campfire", "campfire", "winter-wind", "winter-wind", "fireplace-room", "fireplace-room" };

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOnPlay() { Instance = null; }

    private readonly Dictionary<Sfx, List<AudioClip>> bank = new Dictionary<Sfx, List<AudioClip>>();
    private readonly Dictionary<Sfx, float> lastPlayed = new Dictionary<Sfx, float>();
    private AudioSource[] voices;
    private int nextVoice;
    private AudioSource musicA, musicB, amb;
    private AudioSource activeMusic;
    private bool bossRoom, phase2Done;
    private int stage = 1;
    private Coroutine phase2Routine;
    private readonly Dictionary<AudioSource, Coroutine> fades = new Dictionary<AudioSource, Coroutine>();

    void Awake()
    {
        Instance = this;
        foreach (AudioClip clip in sfxClips)
        {
            if (clip == null) continue;
            if (!TryKind(clip.name, out Sfx kind)) continue;
            if (!bank.TryGetValue(kind, out List<AudioClip> list)) bank[kind] = list = new List<AudioClip>();
            list.Add(clip);
        }
        voices = new AudioSource[16];
        for (int i = 0; i < voices.Length; i++) voices[i] = NewSource("Sfx" + i, false);
        musicA = NewSource("MusicA", true);
        musicB = NewSource("MusicB", true);
        amb = NewSource("Ambience", true);
        activeMusic = musicA;
    }

    void OnDestroy() { if (Instance == this) Instance = null; }

    private AudioSource NewSource(string sourceName, bool loop)
    {
        GameObject obj = new GameObject("Audio_" + sourceName);
        obj.transform.SetParent(transform, false);
        AudioSource src = obj.AddComponent<AudioSource>();
        src.playOnAwake = false;
        src.loop = loop;
        src.spatialBlend = 0f;   // 2D: top-down game, everything is close to the camera
        src.ignoreListenerPause = true;
        return src;
    }

    // "sword_swing_01" -> SwordSwing
    private static bool TryKind(string fileName, out Sfx kind)
    {
        string bare = fileName;
        int cut = bare.LastIndexOf('_');
        if (cut > 0 && int.TryParse(bare.Substring(cut + 1), out _)) bare = bare.Substring(0, cut);
        return System.Enum.TryParse(bare.Replace("_", ""), true, out kind);
    }

    // ------------------------------------------------------------------ sound effects

    // minGap: the same sound won't play again sooner than this (hits on 6 enemies at once = one sound).
    public static void Play(Sfx kind, float volume = 1f, float pitch = 1f, float minGap = 0.04f)
    {
        GameAudio a = Instance;
        if (a == null || !SoundOn) return;
        if (!a.bank.TryGetValue(kind, out List<AudioClip> list) || list.Count == 0) return;
        float now = Time.unscaledTime;
        if (a.lastPlayed.TryGetValue(kind, out float last) && now - last < minGap) return;
        a.lastPlayed[kind] = now;

        AudioSource v = a.voices[a.nextVoice];
        a.nextVoice = (a.nextVoice + 1) % a.voices.Length;
        v.clip = list[Random.Range(0, list.Count)];
        v.volume = Mathf.Clamp01(volume * a.sfxVolume);
        v.pitch = pitch * Random.Range(0.94f, 1.06f);
        v.Play();
    }

    // The sound of an element landing (skills, bursts, monster spells).
    public static void PlayElement(Element element, float volume = 0.7f)
    {
        switch (element)
        {
            case Element.Fire: case Element.Blood: Play(Sfx.FireSpell, volume); break;
            case Element.Ice: case Element.Water: Play(Sfx.IceSpell, volume); break;
            case Element.Lightning: Play(Sfx.Lightning, volume); break;
            case Element.Poison: case Element.Dark: case Element.Death: Play(Sfx.Poison, volume); break;
            case Element.Light: case Element.Spirit: Play(Sfx.Sparkle, volume); break;
            case Element.Earth: Play(Sfx.Explosion, volume * 0.7f, 0.8f); break;
            default: Play(Sfx.MagicCast, volume); break;
        }
    }

    // ------------------------------------------------------------------ music + ambience

    // After every room is built (behind the loading screen).
    public static void ForRoom(RoomType type, int stageNumber)
    {
        GameAudio a = Instance;
        if (a == null) return;
        a.stage = Mathf.Clamp(stageNumber, 1, 12);
        a.bossRoom = type == RoomType.Boss;
        a.phase2Done = false;
        if (a.phase2Routine != null) { a.StopCoroutine(a.phase2Routine); a.phase2Routine = null; }

        Track stageTrack = a.TrackFor(a.stage, 0);
        switch (type)
        {
            case RoomType.Start:
                a.SetMusic(null, 0f);
                a.SetAmbience(CampAmbience[a.stage - 1], 0.9f);
                break;
            case RoomType.Shop:
            case RoomType.Shrine:
                a.SetMusic(null, 0f);
                a.SetAmbience("town-fountain", 0.8f);
                break;
            case RoomType.Boss:
                a.SetMusic(stageTrack != null ? (stageTrack.phase1 != null ? stageTrack.phase1 : stageTrack.loop) : null, 1f);
                a.SetAmbience(null, 0f);
                break;
            case RoomType.Elite:
                Track elite = a.TrackFor(a.stage, 3);   // a different track from the stage's own
                a.SetMusic(elite != null ? (elite.phase1 != null ? elite.phase1 : elite.loop) : null, 0.85f);
                a.SetAmbience(StageAmbience[a.stage - 1], 0.5f);
                break;
            case RoomType.Treasure:
                a.SetMusic(stageTrack != null ? stageTrack.loop : null, 0.45f);
                a.SetAmbience("cave-drips", 0.8f);
                break;
            default:   // Combat
                a.SetMusic(stageTrack != null ? stageTrack.loop : null, 0.5f);
                a.SetAmbience(StageAmbience[a.stage - 1], 0.8f);
                break;
        }
    }

    // Title screen: a dark castle track (Veil of the Forsaken) quietly + a crackling fireplace.
    public static void ForTitle()
    {
        GameAudio a = Instance;
        if (a == null) return;
        Track t = a.tracks != null && a.tracks.Length > 2 ? a.tracks[2] : null;
        a.SetMusic(t != null ? t.loop : null, 0.7f);
        a.SetAmbience("fireplace-room", 0.4f);
    }

    // The stage boss dropped to half HP: the music goes into its second phase.
    public static void BossHalf()
    {
        GameAudio a = Instance;
        if (a == null || !a.bossRoom || a.phase2Done) return;
        a.phase2Done = true;
        Track t = a.TrackFor(a.stage, 0);
        if (t == null || t.phase2 == null) return;
        a.phase2Routine = a.StartCoroutine(a.Phase2(t));
    }

    private IEnumerator Phase2(Track t)
    {
        if (t.phase2Intro != null)
        {
            SetMusic(t.phase2Intro, 1f, false);
            yield return new WaitForSecondsRealtime(Mathf.Max(0.1f, t.phase2Intro.length - 0.6f));
        }
        SetMusic(t.phase2, 1f);
        phase2Routine = null;
    }

    // The stage boss is dead: battle music fades, the stage's ambience comes back.
    public static void BossDefeated()
    {
        GameAudio a = Instance;
        if (a == null) return;
        a.bossRoom = false;
        if (a.phase2Routine != null) { a.StopCoroutine(a.phase2Routine); a.phase2Routine = null; }
        a.SetMusic(null, 0f, true, 2.5f);
        a.SetAmbience(StageAmbience[a.stage - 1], 0.7f);
        Play(Sfx.Levelup, 1f, 1f, 0.5f);
    }

    public static void Died()
    {
        GameAudio a = Instance;
        if (a == null) return;
        if (a.phase2Routine != null) { a.StopCoroutine(a.phase2Routine); a.phase2Routine = null; }
        a.SetMusic(null, 0f, true, 1.5f);
        a.SetAmbience(null, 0f);
        Play(Sfx.MonsterGrowl, 0.9f, 0.7f, 0.5f);
    }

    // Pause menu toggles.
    public static void ApplySettings()
    {
        GameAudio a = Instance;
        if (a == null) return;
        a.musicA.mute = a.musicB.mute = !MusicOn;
        a.amb.mute = !MusicOn;
    }

    private Track TrackFor(int stageNumber, int shift)
    {
        if (tracks == null || tracks.Length == 0) return null;
        int i = (StageTrack[(stageNumber - 1) % StageTrack.Length] + shift) % tracks.Length;
        return tracks[i];
    }

    // Cross-fades to a new music clip (null = silence). Same clip already playing = only the volume changes.
    private void SetMusic(AudioClip clip, float volume, bool loop = true, float seconds = 1.2f)
    {
        ApplySettings();
        if (clip != null && activeMusic.clip == clip && activeMusic.isPlaying)
        {
            activeMusic.loop = loop;
            Fade(activeMusic, volume * musicVolume, seconds, false);
            return;
        }
        AudioSource old = activeMusic;
        AudioSource next = activeMusic == musicA ? musicB : musicA;
        if (old.isPlaying) Fade(old, 0f, seconds, true);
        activeMusic = next;
        if (clip == null) return;
        next.clip = clip;
        next.loop = loop;
        next.volume = 0f;
        next.Play();
        Fade(next, volume * musicVolume, seconds, false);
    }

    private void SetAmbience(string clipName, float volume)
    {
        ApplySettings();
        AudioClip clip = null;
        if (clipName != null && ambience != null)
            foreach (AudioClip c in ambience) if (c != null && c.name == clipName) { clip = c; break; }
        if (clip == null) { Fade(amb, 0f, 1f, true); return; }
        if (amb.clip != clip || !amb.isPlaying)
        {
            amb.clip = clip;
            amb.volume = 0f;
            amb.Play();
        }
        Fade(amb, volume * ambienceVolume, 1.5f, false);
    }

    // One fade per source at a time (a new one replaces the old).
    private void Fade(AudioSource src, float target, float seconds, bool stopAtEnd)
    {
        if (fades.TryGetValue(src, out Coroutine running) && running != null) StopCoroutine(running);
        fades[src] = StartCoroutine(FadeTo(src, target, seconds, stopAtEnd));
    }

    // Real-time fades: loading screens and pop-ups set timeScale to 0.
    private static IEnumerator FadeTo(AudioSource src, float target, float seconds, bool stopAtEnd)
    {
        float start = src.volume;
        for (float t = 0f; t < seconds; t += Time.unscaledDeltaTime)
        {
            src.volume = Mathf.Lerp(start, target, t / seconds);
            yield return null;
        }
        src.volume = target;
        if (stopAtEnd && target <= 0.001f) src.Stop();
    }
}
