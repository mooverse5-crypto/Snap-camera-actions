using System.Collections.Generic;
using UnityEngine;

public class RunwayModel : MonoBehaviour
{
    public GameObject wig;
    public GameObject wigScrapPrefab;
    public int hearts = 3;
    float safeUntil;

    static readonly List<GameObject> mess = new List<GameObject>();

    [ContextMenu("Test Smack")]
    public void Smack()
    {
        var round = FindFirstObjectByType<RunwayRound>();
        if (hearts <= 0 || round.Current != RunwayRound.Phase.Raid) return;

        if (Time.time < safeUntil) return;
        safeUntil = Time.time + 6;
        hearts--;
        if (hearts == 0)
        {
            round.Burst(transform.position);
            round.StartFullRaid();
        }
        if (hearts != 1) return;

        if (wig) wig.SetActive(false);
        for (int i = 0; i < 12 && wigScrapPrefab && mess.Count < 50; i++)
        {
            var pos = transform.position + Vector3.up + Random.insideUnitSphere * .3f;
            mess.Add(Instantiate(wigScrapPrefab, pos, Random.rotation));
        }
    }

    public void ResetModel()
    {
        hearts = 3;
        if (wig) wig.SetActive(true);
    }

    public static void ClearMess()
    {
        foreach (var piece in mess) Destroy(piece);
        mess.Clear();
    }
}
