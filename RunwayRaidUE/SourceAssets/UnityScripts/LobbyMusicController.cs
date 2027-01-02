using UnityEngine;

// Plays the supplied lobby track with a subtle echo, then stops at the end of the round.
public class LobbyMusicController : MonoBehaviour
{
    public RunwayRound round;
    public AudioClip lobbyTrack;
    public float volume = 0.55f;
    AudioSource source;
    RunwayRound.Phase lastPhase;
    bool started;

    void Awake()
    {
        source = gameObject.AddComponent<AudioSource>();
        source.clip = lobbyTrack;
        source.playOnAwake = false;
        source.loop = false;
        source.volume = volume;
        source.spatialBlend = 1f;
        source.minDistance = 5f;
        source.maxDistance = 24f;
        source.rolloffMode = AudioRolloffMode.Logarithmic;
        var echo = gameObject.AddComponent<AudioEchoFilter>();
        echo.delay = 230f;
        echo.decayRatio = 0.28f;
        echo.wetMix = 0.22f;
        echo.dryMix = 0.9f;
        var reverb = gameObject.AddComponent<AudioReverbFilter>();
        reverb.reverbPreset = AudioReverbPreset.Hallway;
        reverb.dryLevel = 0f;
        reverb.room = -900f;
    }

    void Start()
    {
        if (!round || !lobbyTrack) return;
        lastPhase = round.Current;
        source.Play();
        started = true;
    }

    void Update()
    {
        if (!round || !lobbyTrack) return;
        if (started && lastPhase == RunwayRound.Phase.Mess && round.Current == RunwayRound.Phase.Show)
        {
            source.Stop();
            source.Play();
        }
        lastPhase = round.Current;
    }
}
