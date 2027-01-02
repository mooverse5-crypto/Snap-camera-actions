using UnityEngine;

public class RunwayRound : MonoBehaviour
{
    public enum Phase { Show, Raid, Mess }

    public GameObject barrier;
    public ParticleSystem confetti;
    public float showTime = 45, raidTime = 60, messTime = 25;

    // For multiplayer, point this at your network's shared clock.
    public System.Func<double> Clock;

    public Phase Current { get; private set; }
    public float TimeLeft { get; private set; }

    public void FreezeTime()
    {
        if (timeFrozen) return;
        timeFrozen = true;
        frozenAt = Time.timeAsDouble;
    }

    public void ResumeTime()
    {
        if (!timeFrozen) return;
        frozenTotal += Time.timeAsDouble - frozenAt;
        timeFrozen = false;
    }

    double RoundClock()
    {
        double now = timeFrozen ? frozenAt : Time.timeAsDouble;
        return now - frozenTotal;
    }
    bool fullRaid;
    bool timeFrozen;
    double frozenAt;
    double frozenTotal;


    // First knockout: the whole venue gets trashed.
    public void StartFullRaid()
    {
        if (fullRaid) return;
        fullRaid = true;
        foreach (var prop in FindObjectsByType<Trashable>(FindObjectsSortMode.None))
            prop.Trash();
    }

    public void Burst(Vector3 worldPos)
    {
        var p = new ParticleSystem.EmitParams();
        p.position = confetti.transform.InverseTransformPoint(worldPos);
        for (int i = 0; i < 40; i++)
        {
            p.velocity = Random.insideUnitSphere * 2f;
            confetti.Emit(p, 1);
        }
    }

    void Start() { Enter(Phase.Show); }

    void Update()
    {
        double t = (Clock == null ? RoundClock() : Clock()) % (showTime + raidTime + messTime);
        var next = t < showTime ? Phase.Show
                 : t < showTime + raidTime ? Phase.Raid : Phase.Mess;
        float end = t < showTime ? showTime : t < showTime + raidTime ? showTime + raidTime : showTime + raidTime + messTime;
        TimeLeft = end - (float)t;
        if (next != Current) Enter(next);
    }

    void Enter(Phase phase)
    {
        Current = phase;
        barrier.SetActive(phase == Phase.Show);
        if (phase == Phase.Raid) confetti.Play();
        if (phase == Phase.Mess) confetti.Stop();
        if (phase != Phase.Show) return;

        confetti.Clear();
        fullRaid = false;
        foreach (var prop in FindObjectsByType<Trashable>(FindObjectsSortMode.None))
            prop.Restore();
        foreach (var shamer in FindObjectsByType<Shamer>(FindObjectsSortMode.None))
            shamer.GoHome();
        RunwayModel.ClearMess();
        foreach (var model in FindObjectsByType<RunwayModel>(FindObjectsSortMode.None))
            model.ResetModel();
    }
}
