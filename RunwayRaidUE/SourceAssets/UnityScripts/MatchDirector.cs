using UnityEngine;

// Scoreboard, win tally and a safety net if the player falls off the map.
public class MatchDirector : MonoBehaviour
{
    public TextMesh board;
    public Transform player;
    RunwayRound round;
    RunwayModel[] models;
    RunwayRound.Phase last;
    int modelWins, staticWins;
    string result = "";

    void Start()
    {
        round = FindFirstObjectByType<RunwayRound>();
        models = FindObjectsByType<RunwayModel>(FindObjectsSortMode.None);
    }

    void Update()
    {
        int standing = 0;
        foreach (var m in models) if (m.hearts > 0) standing++;

        if (round.Current != last)
        {
            last = round.Current;
            if (last == RunwayRound.Phase.Mess)
            {
                if (standing > 0) { modelWins++; result = "MODELS WIN!"; }
                else { staticWins++; result = "GOLDEN STATIC WINS!"; }
            }
            else result = "";
        }

        string title = last == RunwayRound.Phase.Show ? "THE SHOW"
                     : last == RunwayRound.Phase.Raid ? "RUNWAY RAID!" : result;
        board.text = title + "  " + Mathf.CeilToInt(round.TimeLeft)
            + "\nModels standing " + standing + "/" + models.Length
            + "\nModels " + modelWins + "  -  " + staticWins + " Static";

        if (player.position.y < -3)
        {
            var body = player.GetComponent<CharacterController>();
            body.enabled = false;
            player.position = new Vector3(-1.9f, .1f, 2);
            body.enabled = true;
        }
    }
}
