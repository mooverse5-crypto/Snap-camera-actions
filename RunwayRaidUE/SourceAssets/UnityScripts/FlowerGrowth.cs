using UnityEngine;

// Each new round unlocks the next stretch of vine and flowers.
public class FlowerGrowth : MonoBehaviour
{
    public GameObject[] levels;
    RunwayRound round;
    RunwayRound.Phase last = RunwayRound.Phase.Mess;
    int level;

    void Start()
    {
        round = FindFirstObjectByType<RunwayRound>();
        foreach (var g in levels) { g.transform.localScale = Vector3.one * .01f; g.SetActive(false); }
    }

    void Update()
    {
        if (round.Current != last)
        {
            last = round.Current;
            if (last == RunwayRound.Phase.Show && level < levels.Length) levels[level++].SetActive(true);
        }
        if (level == 0) return;
        var t = levels[level - 1].transform;
        t.localScale = Vector3.MoveTowards(t.localScale, Vector3.one, Time.deltaTime * .3f);
    }
}
