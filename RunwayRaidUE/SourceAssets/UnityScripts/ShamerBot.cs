using UnityEngine;

// Computer raider: arrives in waves and chases the nearest standing model.
[RequireComponent(typeof(Shamer))]
public class ShamerBot : MonoBehaviour
{
    public float delay, speed = 1.5f;
    public Transform legL, legR;
    RunwayRound round;
    Shamer shamer;
    RunwayModel[] models;
    float raidStart = -1;

    void Start()
    {
        round = FindFirstObjectByType<RunwayRound>();
        shamer = GetComponent<Shamer>();
        models = FindObjectsByType<RunwayModel>(FindObjectsSortMode.None);
    }

    void Update()
    {
        if (round.Current != RunwayRound.Phase.Raid) { raidStart = -1; return; }
        if (raidStart < 0) raidStart = Time.time;
        if (shamer.Busy || Time.time < raidStart + delay) return;

        RunwayModel target = null;
        float best = float.MaxValue;
        foreach (var m in models)
        {
            float d = (m.transform.position - transform.position).sqrMagnitude;
            if (m.hearts > 0 && d < best) { best = d; target = m; }
        }
        if (!target) return;

        var to = target.transform.position - transform.position;
        var flat = new Vector3(to.x, 0, to.z);
        bool walking = flat.magnitude > .7f;
        if (walking)
            transform.position = Vector3.MoveTowards(transform.position, target.transform.position, speed * Time.deltaTime);
        float swing = walking ? 0 : Mathf.Sin(Time.time * 8) * 70;
        if (flat != Vector3.zero) transform.rotation = Quaternion.LookRotation(flat) * Quaternion.Euler(0, swing, 0);
        float step = walking ? Mathf.Sin(Time.time * 9) * 30 : 0;
        legL.localRotation = Quaternion.Euler(step, 0, 0);
        legR.localRotation = Quaternion.Euler(-step, 0, 0);
    }
}
